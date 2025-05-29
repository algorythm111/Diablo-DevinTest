using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.CustomImport;
using EM.Entities.Connectors;
using EM.Entities.CustomImports;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CustomImportsRepository : SessionInfoRepository, ICustomImportsRepository
    {
        private readonly ILogger<CustomImportsRepository> _logger;
        private readonly IConnectorRepository _connectorRepository;
        private const string ActionTypeParamName = "ActionType";

        public CustomImportsRepository(IOracleContext databaseContext, ILogger<CustomImportsRepository> logger, IConnectorRepository connectorRepository) : base(databaseContext)
        {
            _logger = logger;
            _connectorRepository = connectorRepository;
        }

        public async Task<List<MappingField>> GetMappingFieldsAsync(int companyId, decimal fileTypeId)
        {
            try
            {
                var columns = context.EMS_CIMP_COLUMNS
                    .Where(x => x.CIMPFILETYPEID == fileTypeId && x.EMS_CIMP_FILE_TYPE.LAYOUTTYPE == LayoutType.CustomImport)
                    .Select(x => new MappingField
                    {
                        Id = (int)x.CIMPCOLUMNID,
                        FieldName = x.DISPLAYNAME,
                        Type = x.DATATYPE,
                        RequirementType = x.REQUIREMENTTYPE,
                        IsEquityHolderAttribute = x.CODE == CustomImportSpecificColumnTypeCode.EquityHolderAttribute,
                        IsEquityHolderAttributeAsOfDate = x.CODE == CustomImportSpecificColumnTypeCode.EquityHolderAttributeAsOfDate,
                        IsGrantAttribute = x.CODE == CustomImportSpecificColumnTypeCode.GrantAttribute
                    }).OrderBy(x => x.FieldName);
                var featureFlagColumns = context.EMS_CIMP_COLUMN_FEATURE_RELATIONS.Select(x => x.CIMPCOLUMNID);
                var featureFlagColumnsWithCompany = context.EMS_CIMP_COLUMN_FEATURE_RELATIONS.Join(context.EMS_FEATURE_COMPANIES, cfr => cfr.COMPANYFEATUREID, fc => fc.FEATUREID, (cfr, fc) => new { cfr, fc });
                var enabledColumns = featureFlagColumnsWithCompany.Where(x => x.fc.ENABLED == "Y" && x.fc.COMPANYID == companyId).Select(x => x.cfr.CIMPCOLUMNID);
                var excludedFeatureColumns = featureFlagColumnsWithCompany.Where(x => x.fc.ENABLED == "N" && x.fc.COMPANYID == companyId).Select(x => x.cfr.CIMPCOLUMNID);
                enabledColumns = enabledColumns.Where(x => !excludedFeatureColumns.Contains(x));
                var excludedColumns = featureFlagColumns.Except(enabledColumns).Select(x => (int)x);
                return await columns.Where(x => !excludedColumns.Contains(x.Id)).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetMappingFieldsAsync for {FileTypeId}", fileTypeId);
                throw;
            }
        }

        public async Task<List<FileType>> GetFileTypes()
        {
            try
            {
                var fileTypes = await context.EMS_CIMP_FILE_TYPES
                    .LeftJoin(context.EMS_CIMP_FILE_TYPE_CONFIGS,
                        fileType => fileType.CIMPFILETYPEID,
                        config => config.CIMPFILETYPEID,
                        (fileType, config) => new { fileType, config })
                    .LeftJoin(context.EMS_CIMP_FILE_TYPE_CATEGORIES,
                        combined => combined.fileType.CATEGORYID,
                        category => category.CATEGORYID,
                        (combined, category) => new { combined.fileType, combined.config, category })
                    .Where(x => x.fileType.LAYOUTTYPE == LayoutType.CustomImport)
                    .GroupBy(x => x.fileType)
                    .OrderBy(x => x.Key.DISPLAYNAME)
                    .Select(x => new FileType
                    {
                        Id = (int)x.Key.CIMPFILETYPEID,
                        Type = x.Key.CODE,
                        FileName = x.Key.DISPLAYNAME,
                        ConnectorFileDataTypeId = (int)x.Key.CONNECTORFILEDATATYPEID,
                        ConnectorFileId = (int)x.Key.CONNECTORFILEID,
                        Configs = x.Select(c => new FileTypeConfig
                        {
                            ConfigCode = c.config.CONFIGCODE,
                            Enabled = c.config.ENABLED == "Y",
                        }),
                        CategoryDisplayName = x.Key.EMS_CIMP_FILE_TYPE_CATEGORY != null
                                                ? x.Key.EMS_CIMP_FILE_TYPE_CATEGORY.DISPLAYNAME : null,
                        CategoryId = x.Key.CATEGORYID
                    }).ToListAsync();

                return fileTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetFileTypes");
                throw;
            }
        }

        public async Task<ISaveResult> SaveLayout(CustomImportLayout customImportLayout, int companyId, int userId, bool overwrite)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var existingLayout = await context.EMS_CIMP_LAYOUTS
                        .FirstOrDefaultAsync(x => x.CIMPFILETYPEID == customImportLayout.FileTypeId && x.COMPANYID == companyId && x.ISACTIVE.ToUpper() == "Y" && x.NAME == customImportLayout.LayoutName);
                    if (existingLayout != null)
                    {
                        if (!overwrite)
                        {
                            result.AddError("Layout with the same name already exists");
                            return result;
                        }
                        existingLayout.ISACTIVE = "N";
                    }

                     
                    var dublicatedFileNameTemplate = await IsFileNameDuplicate(customImportLayout.FileNameTemplate, customImportLayout.ConnectorCompanyFileId, companyId);
                    if (dublicatedFileNameTemplate)
                    {
                      return ResultErrorFactory.GetErrorResult("The same file name template is already assigned to a different file type");
                    }

                    var layout = new EMS_CIMP_LAYOUT
                    {
                        CIMPFILETYPEID = customImportLayout.FileTypeId,
                        CONNECTORCOMPANYFILEID = customImportLayout.ConnectorCompanyFileId ?? await CreateConnectorCompanyFile(customImportLayout, companyId, userId),
                        COMPANYID = companyId,
                        NAME = customImportLayout.LayoutName,
                        IGNOREDLINES = customImportLayout.IgnoredLines,
                        HEADERROWCOUNT = customImportLayout.LayoutColumns.Count,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId,
                        ACTIONTYPE = CustomImportEnumTranslator.TranslateActionType(customImportLayout.ActionType),
                        OPERATIONTYPE = customImportLayout.OperationType,
                        ISACTIVE = "Y",
                        EMS_CIMP_LAYOUT_COLUMNS = customImportLayout.LayoutColumns.Select(x => new EMS_CIMP_LAYOUT_COLUMN
                        {
                            CIMPFILETYPEID = customImportLayout.FileTypeId,
                            CIMPCOLUMNID = x.ColumnId,
                            COLUMNORDER = x.ColumnOrder,
                            TITLE = x.Title,
                            FORMAT = x.Format,
                            UPDATEWITHNULL = x.UpdateWithNull ? "Y" : "N",
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = userId,
                            EQUITYHOLDERATTRIBUTEID = x.EquityHolderAttributeId,
                            EQUITYHOLDERATTRIBUTEIDASOFDATE = x.EquityHolderAttributeIdAsOfDate,
                            GRANTATTRIBUTEID = x.GrantAttributeId

                        }).ToList()
                    };


                    context.EMS_CIMP_LAYOUTS.Add(layout);
                    result.RecordsChanged += await context.SaveChangesAsync();
                    trans.Commit();
                    result.CreatedIds.Add(layout.CIMPLAYOUTID.ToInt());
                    result.CreatedIds.Add(layout.CONNECTORCOMPANYFILEID.ToInt());
                }
                catch (Exception)
                {
                    trans.Rollback();
                    throw;
                }

                return result;
            }
        }

        private async Task<int> CreateConnectorCompanyFile(CustomImportLayout customImportLayout, int companyId, int userId)
        {
            try
            {
                var connectorFile = context.EMS_CONNECTOR_FILES
                    .FirstOrDefault(x => x.CONNECTORFILEID == customImportLayout.ConnectorFileId);

                var connectorCompanyFileId = context.Database.SqlQuery<decimal>("SELECT SEQ_CONNECTOR_COMPANY_FILE.NEXTVAL FROM DUAL").FirstOrDefault();

                var connectorSchedule = context.EMS_CONNECTOR_COMPANY
                    .Where(x => x.EMS_CONNECTOR.CONNECTORID == connectorFile.EMS_CONNECTOR_FILE_TYPE.CONNECTORID && x.COMPANYID == companyId)
                    .FirstOrDefault();

                var connectorCompanyFile = new EMS_CONNECTOR_COMPANY_FILE
                {
                    CONNECTORCOMPANYFILEID = connectorCompanyFileId,
                    CONNECTORFILEID = connectorFile.CONNECTORFILEID,
                    COMPANYID = companyId,
                    FILENAME = customImportLayout.FileNameTemplate,
                    SCHEDULEID = connectorSchedule.IMPORTSCHEDULEID,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    APPROVEFLAG = "Y",
                    INCLUDED = "Y",
                    ENABLED = "N"
                };

                context.EMS_CONNECTOR_COMPANY_FILES.Add(connectorCompanyFile);
                await context.SaveChangesAsync();

                return (int)connectorCompanyFile.CONNECTORCOMPANYFILEID;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during CreateConnectorCompanyFile for ConnectorFileId: {ConnectorFileId}", customImportLayout.ConnectorFileId);
                throw;
            }
        }

        public async Task<ISaveResult> Import(int companyId, int userId, ConnectorCompanyProfile connector, CustomImportFile customImportFile)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result = (SaveResult)_connectorRepository.ImportFile(companyId, userId, connector, customImportFile.ConnectorCompanyFileId, customImportFile.FileContent, customImportFile.FileName, customImportFile.LayoutId);

                    var runId = result.CreatedIds[0];
                    var transferQueueId = context.EMS_TRANSFER_QUEUE.Where(x => x.RUNID == runId).Select(x => x.TRANSFERQUEUEID).FirstOrDefault();
                    if (transferQueueId == 0)
                    {
                        return ResultErrorFactory.GetErrorResult("TransferQueueId not found");
                    }

                    if (customImportFile.ActionType != null)
                    {
                        var actionTypeParams = new[] {
                         new OracleParameter("in_transferqueueid", transferQueueId),
                         new OracleParameter("in_parmname", ActionTypeParamName),
                         new OracleParameter("in_parmvalue", CustomImportEnumTranslator.TranslateActionType(customImportFile.ActionType))
                        };

                        await context.Database.ExecuteSqlCommandAsync(
                            "BEGIN pkg_ems_connector_interface.create_transfer_queue_params(" +
                                "in_transferqueueid => :in_transferqueueid, " +
                                "in_parmname => :in_parmname, " +
                                "in_parmvalue => :in_parmvalue); " +
                            "END;", actionTypeParams);
                    }

                    trans.Commit();
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error importing file for CompanyId: {CompanyId}", companyId);
                    result.AddError("Error importing file");
                    trans.Rollback();
                }
            }

            return result;
        }

        public async Task<List<CustomImportLayoutDescriptor>> GetCustomImportLayoutsAsync(int companyId)
        {
            try
            {
                var configs = await context.EMS_CIMP_FILE_TYPE_CONFIGS.GroupBy(x => x.CIMPFILETYPEID).ToDictionaryAsync(k => k.Key, v => v.Select(c => new FileTypeConfig
                {
                    ConfigCode = c.CONFIGCODE,
                    Enabled = c.ENABLED == "Y"
                }));

                var files = await context.EMS_CONNECTOR_COMPANY_FILES
                    .Join(context.EMS_CIMP_FILE_TYPES,
                        ccf => ccf.EMS_CONNECTOR_FILE.CONNECTORFILEID,
                        cft => cft.CONNECTORFILEID,
                        (ccf, cft) => new { ccf, cft })
                    .Join(context.EMS_CONNECTOR_COMPANY,
                        combined => new { combined.ccf.COMPANYID, CONNECTORID = (decimal)combined.ccf.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID },
                        cc => new { cc.COMPANYID, cc.CONNECTORID },
                        (combined, cc) => new { combined.ccf, combined.cft, cc })
                    .Where(x => x.cc.COMPANYID == companyId)
                    .GroupJoin(context.EMS_CIMP_LAYOUTS.Where(x => x.ISACTIVE == "Y"),
                        combined => combined.ccf.CONNECTORCOMPANYFILEID,
                        cl => cl.CONNECTORCOMPANYFILEID,
                        (combined, clGroup) => new { combined.ccf, combined.cft, clGroup })
                    .SelectMany(
                        x => x.clGroup.DefaultIfEmpty(),
                        (x, cl) => new { x.ccf, x.cft, cl })
                    .Where(x => x.ccf.COMPANYID == companyId && (x.cft.LAYOUTTYPE == "F" || x.cl.ISACTIVE == "Y"))
                    .Select(x => new CustomImportLayoutDescriptor
                    {
                        CImpLayoutId = x.cl != null ? (int?)x.cl.CIMPLAYOUTID : null,
                        ConnectorCompanyFileId = (int)x.ccf.CONNECTORCOMPANYFILEID,
                        Name = x.cl == null ? x.ccf.EMS_CONNECTOR_FILE.DISPLAYNAME : x.cl.NAME,
                        FileTypeName = x.cft.DISPLAYNAME,
                        FileTypeId = (int)x.cft.CIMPFILETYPEID,
                        FileNameTemplate = x.ccf.FILENAME,
                        ImportType = x.cl != null ? x.cl.OPERATIONTYPE : (CustomImportOperationType?)null,
                        ActionType = x.cl != null ? x.cl.ACTIONTYPE : null,
                        LayoutType = x.cft.LAYOUTTYPE
                    })
                    .OrderBy(x => x.Name)
                    .ToListAsync();

                // TODO: Optimize, get all data at once and avoid looping through each file
                foreach (var file in files)
                {
                    file.Configs = configs.TryGetValue(file.FileTypeId, out var config) ? config : null;
                }

                return files;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetCustomImportLayoutsAsync");
                throw;
            }
        }

        public async Task<CustomImportLayout> GetCustomImportLayoutAsync(int cImpLayoutId)
        {
            try
            {
                var layout = await context.EMS_CIMP_LAYOUTS
                    .Include(o => o.EMS_CIMP_LAYOUT_COLUMNS)
                    .FirstOrDefaultAsync(x => x.CIMPLAYOUTID == cImpLayoutId && x.EMS_CIMP_FILE_TYPE.LAYOUTTYPE == LayoutType.CustomImport);
                if (layout != null)
                {
                    return new CustomImportLayout
                    {
                        FileTypeId = (int)layout.CIMPFILETYPEID,
                        LayoutName = layout.NAME,
                        IgnoredLines = layout.IGNOREDLINES,
                        ConnectorFileId = (int)layout.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.CONNECTORFILEID,
                        ConnectorFileDataTypeId = (int)layout.EMS_CONNECTOR_COMPANY_FILE.CONNECTORCOMPANYFILEID,
                        OperationType = layout.OPERATIONTYPE,
                        ActionType = CustomImportEnumTranslator.TranslateActionType(layout.ACTIONTYPE),
                        LayoutColumns = layout.EMS_CIMP_LAYOUT_COLUMNS.OrderBy(c => c.COLUMNORDER).Select(y => new CustomImportLayoutColumn
                        {
                            ColumnId = (int)y.CIMPCOLUMNID,
                            ColumnOrder = y.COLUMNORDER,
                            Title = y.TITLE,
                            Format = y.FORMAT,
                            UpdateWithNull = y.UPDATEWITHNULL == "Y",
                            EquityHolderAttributeId = y.EQUITYHOLDERATTRIBUTEID,
                            EquityHolderAttributeIdAsOfDate = y.EQUITYHOLDERATTRIBUTEIDASOFDATE,
                            GrantAttributeId = y.GRANTATTRIBUTEID
                        }).ToList()
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetCustomImportLayoutAsync for LayoutId: {cImpLayoutId}", cImpLayoutId);
                throw;
            }
        }

        public async Task<ISaveResult> DeleteCustomImportLayoutAsync(int cImpLayoutId, int companyId)
        {
            try
            {
                var result = new SaveResult();
                var layout = await context.EMS_CIMP_LAYOUTS.FirstOrDefaultAsync(x => x.CIMPLAYOUTID == cImpLayoutId && x.ISACTIVE == "Y" && x.COMPANYID == companyId);
                if (layout != null)
                {
                    layout.ISACTIVE = "N";
                    result.RecordsChanged = await context.SaveChangesAsync();
                    return result;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during DeleteCustomImportLayoutAsync for LayoutId: {cImpLayoutId}", cImpLayoutId);
                throw;
            }
        }

        public async Task<ValidateCustomImportLayoutResult> ValidateCustomImportLayoutAsync(CustomImportLayout customImportLayout)
        {
            var isValid = false;

            try
            {
                var columns = await context.EMS_CIMP_COLUMNS
                    .Where(x => x.CIMPFILETYPEID == customImportLayout.FileTypeId)
                    .Select(x => new MappingField
                    {
                        Id = (int)x.CIMPCOLUMNID,
                        FieldName = x.DISPLAYNAME,
                        Type = x.DATATYPE,
                        RequirementType = x.REQUIREMENTTYPE
                    })
                    .ToListAsync();

                var requiredColumns = columns
                    .Where(x => x.RequirementType == RequirementTypeConstants.Key || x.RequirementType == RequirementTypeConstants.NotNull || x.RequirementType == RequirementTypeConstants.OptionalOnInsertButNotNullOnUpdate);
                var dateColumns = columns.Where(x => x.Type == "D");

                var missingCustomImportLayoutColumns = new List<MappingField>();
                var invalidCustomImportLayoutColumnDateFormats = new List<string>();

                var keyMappingFields = requiredColumns.Where(x => x.RequirementType == RequirementTypeConstants.Key);
                var missingKeyMappingFields = keyMappingFields.Where(x => customImportLayout.LayoutColumns.All(column => column.ColumnId != x.Id));
                missingCustomImportLayoutColumns.AddRange(missingKeyMappingFields);
                var dateLayoutColumns = customImportLayout.LayoutColumns.Where(x => dateColumns.Any(column => column.Id == x.ColumnId));

                foreach (var item in dateLayoutColumns)
                {
                    if (!DateTime.TryParseExact(DateTime.Now.ToString(item.Format), item.Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                        invalidCustomImportLayoutColumnDateFormats.Add(item.Title);
                }

                if (customImportLayout.OperationType == CustomImportOperationType.Insert)
                {
                    var notNullMappingFields = requiredColumns.Where(x => x.RequirementType == RequirementTypeConstants.NotNull);
                    var missingNotNullMappingFields = notNullMappingFields.Where(x => customImportLayout.LayoutColumns.All(column => column.ColumnId != x.Id));
                    missingCustomImportLayoutColumns.AddRange(missingNotNullMappingFields);
                }

                var isInvalidIgnoredLinesRegex = false;
                if (!string.IsNullOrEmpty(customImportLayout.IgnoredLines))
                {
                    string pattern = @"^\s*(\d+|\d+-\d+|last \d+)(,\s*(\d+|\d+-\d+|last \d+))*\s*$";
                    isInvalidIgnoredLinesRegex = !Regex.IsMatch(customImportLayout.IgnoredLines, pattern, RegexOptions.IgnoreCase);
                }

                var nonNullableInvalidColumns = requiredColumns.Where(x => customImportLayout.LayoutColumns.Any(column => column.ColumnId == x.Id && column.UpdateWithNull)).ToList();

                var configs = await context.EMS_CIMP_FILE_TYPE_CONFIGS.Include(x => x.EMS_CIMP_FILE_TYPE)
                    .Where(x => x.CIMPFILETYPEID == customImportLayout.FileTypeId).ToListAsync();
                var actionConfigCode = CustomImportEnumTranslator.GetActionConfigCode(customImportLayout.ActionType);
                var isActionTypeValid = configs.Any(x => x.CONFIGCODE == actionConfigCode && x.ENABLED == "Y");
                var operationTypeConfigCode = CustomImportEnumTranslator.GetOperationTypeConfigCode(customImportLayout.OperationType);
                var isOperationTypeValid = configs.Any(x => x.CONFIGCODE == operationTypeConfigCode && x.ENABLED == "Y");

                if (!missingCustomImportLayoutColumns.Any() &&
                    !invalidCustomImportLayoutColumnDateFormats.Any() &&
                    !nonNullableInvalidColumns.Any() &&
                    isActionTypeValid &&
                    isOperationTypeValid &&
                    !isInvalidIgnoredLinesRegex)
                {
                    isValid = true;
                }

                return new ValidateCustomImportLayoutResult(isValid, missingCustomImportLayoutColumns, invalidCustomImportLayoutColumnDateFormats, nonNullableInvalidColumns, isActionTypeValid, isInvalidIgnoredLinesRegex, isOperationTypeValid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during validating Custom Import Layout for file type id: {FileTypeId}", customImportLayout.FileTypeId);
                throw;
            }
        }

        public async Task<ISaveResult> UpdateConnectorCompanyFileNameAsync(int companyId, int userId, int connectorCompanyFileId, string fileNameTemplate)
        {
            try
            {
                var result = new SaveResult();
                var connectorCompanyFile = await context.EMS_CONNECTOR_COMPANY_FILES.FirstOrDefaultAsync(x => x.CONNECTORCOMPANYFILEID == connectorCompanyFileId && x.COMPANYID == companyId);

                if (connectorCompanyFile == null)
                {
                    return ResultErrorFactory.GetErrorResult("File type not found");
                }

                
                var hasDublicates = await IsFileNameDuplicate(fileNameTemplate, connectorCompanyFile.CONNECTORCOMPANYFILEID, companyId);
                if (hasDublicates)
                {
                    return ResultErrorFactory.GetErrorResult("The same file name template is already assigned to a different file type");
                }

                connectorCompanyFile.FILENAME = fileNameTemplate;
                result.RecordsChanged = await context.SaveChangesAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during updating ConnectorCompanyFileName for ConnectorCompanyFileId: {ConnectorCompanyFileId}", connectorCompanyFileId);
                throw;
            }
        }

        private async Task<bool> IsFileNameDuplicate(string fileNameTemplate, decimal? connectorCompanyFileId, decimal companyId)
        {
            if (!string.IsNullOrEmpty(fileNameTemplate))
            {
                return await context.EMS_CONNECTOR_COMPANY_FILES
                .Join(context.EMS_CIMP_FILE_TYPES,
                    ccf => ccf.EMS_CONNECTOR_FILE.CONNECTORFILEID,
                    cft => cft.CONNECTORFILEID,
                    (ccf, cft) => new { ccf, cft })
                .AnyAsync(combined => combined.ccf.COMPANYID == companyId && combined.ccf.FILENAME == fileNameTemplate &&
                                      (connectorCompanyFileId == null ||
                                       combined.ccf.CONNECTORCOMPANYFILEID != connectorCompanyFileId) &&
                                      (combined.cft.LAYOUTTYPE == "F" ||
                                       combined.ccf.EMS_CIMP_LAYOUTS.Any(ecl => ecl.ISACTIVE == "Y")));
            }
            return false;
        }

        public async Task<List<CustomImportLayoutHistoryDTO>> GetCustomImportLayoutHistory(int connectorCompanyFileId, int companyId)
        => await context.EMS_CIMP_LAYOUTS
            .Include(u => u.BS__EMS_USER.LOGINID)
            .Where(x => x.CONNECTORCOMPANYFILEID == connectorCompanyFileId && x.COMPANYID == companyId)
            .Select(cimp => new CustomImportLayoutHistoryDTO
            {
                LastModDateTime = cimp.LASTMODDATETIME,
                LastModUser = cimp.BS__EMS_USER != null ? cimp.BS__EMS_USER.LOGINID : "User not found"
            })
            .OrderByDescending(x => x.LastModDateTime)
            .ToListAsync();

        public async Task<decimal?> GetConnectorId(int connectorCompanyFileId)
        {
            var result = await context.EMS_CONNECTOR_COMPANY_FILES
                .Join(context.EMS_CONNECTOR_FILES,
                    ccf => ccf.CONNECTORFILEID,
                    cf => cf.CONNECTORFILEID,
                    (ccf, cf) => new { ccf, cf })
                .Join(context.EMS_CONNECTOR_FILE_TYPES,
                    combined => combined.cf.CONNECTORFILETYPEID,
                    cft => cft.CONNECTORFILETYPEID,
                    (combined, cft) => new { ConnectorId = cft.CONNECTORID, ConnectorCompanyFileId = combined.ccf.CONNECTORCOMPANYFILEID })
                .Where(x => x.ConnectorCompanyFileId == connectorCompanyFileId)
                .Select(x => x.ConnectorId)
                .FirstOrDefaultAsync();

            return result; 
        }
    }
}