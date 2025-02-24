using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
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
using System.Linq;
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

        public async Task<List<MappingField>> GetMappingFieldsAsync(decimal fileTypeId)
        {
            try
            {
                var columns = await context.EMS_CIMP_COLUMNS
                    .Where(x => x.CIMPFILETYPEID == fileTypeId && x.EMS_CIMP_FILE_TYPE.LAYOUTTYPE == LayoutType.CustomImport)
                    .Select(x => new MappingField
                    {
                        Id = (int)x.CIMPCOLUMNID,
                        FieldName = x.DISPLAYNAME,
                        Type = x.DATATYPE,
                        RequirementType = x.REQUIREMENTTYPE,
                        IsEquityHolderAttribute = x.CODE == CustomImportSpecificColumnTypeCode.EquityHolderAttribute
                    }).OrderBy(x => x.FieldName).ToListAsync();

                return columns;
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
                    .Where(x => x.fileType.LAYOUTTYPE == LayoutType.CustomImport)
                    .GroupBy(x => x.fileType)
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
                        })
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
                        existingLayout.LASTMODDATETIME = DateTime.Now;
                        existingLayout.LASTMODUSERID = userId;
                    }

                    var layout = new EMS_CIMP_LAYOUT
                    {
                        CIMPFILETYPEID = customImportLayout.FileTypeId,
                        CONNECTORCOMPANYFILEID = customImportLayout.ConnectorCompanyFileId ?? await CreateConnectorCompanyFile(customImportLayout, companyId, userId),
                        COMPANYID = companyId,
                        NAME = customImportLayout.LayoutName,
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
                            EQUITYHOLDERATTRIBUTEID = x.EquityHolderAttributeId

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

                var importSchedule = context.EMS_CONNECTOR_COMPANY
                    .Where(x => x.EMS_CONNECTOR.CONNECTORID == connectorFile.EMS_CONNECTOR_FILE_TYPE.CONNECTORID)
                    .FirstOrDefault();

                var connectorCompanyFile = new EMS_CONNECTOR_COMPANY_FILE
                {
                    CONNECTORCOMPANYFILEID = connectorCompanyFileId,
                    CONNECTORFILEID = connectorFile.CONNECTORFILEID,
                    COMPANYID = companyId,
                    FILENAME = "", // Allow user to enter template file name?
                    SCHEDULEID = importSchedule.IMPORTSCHEDULEID,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    APPROVEFLAG = "Y",
                    INCLUDED = "Y",
                    ENABLED = "Y"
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

        private async Task<int> GetOrCreateConnectorFileIdForCImp(CustomImportLayout customImportLayout, int companyId)
        {
            var createConnectorParameters = new[] {
                         new OracleParameter("in_CompanyId", companyId),
                         new OracleParameter("in_ConnectorTypeCode", ConnectorEnumTranslator.TranslateConnectorType(ConnectorType.Issuer)),
                         new OracleParameter("in_ConnectorInterfaceTypeCode", ConnectorEnumTranslator.TranslateConnectorInterfaceType(ConnectorInterfaceType.Boomi)),
                         new OracleParameter("in_ImportFolderTemplate", ""),
                         new OracleParameter("out_ConnectorId", OracleDbType.Int32, ParameterDirection.Output)
                    };

            await context.Database.ExecuteSqlCommandAsync(
                "BEGIN SP_GET_OR_CREATE_CONNECTOR(" +
                    "in_CompanyId => :in_CompanyId," +
                    " in_ConnectorTypeCode => :in_ConnectorTypeCode, " +
                    "in_ConnectorInterfaceTypeCode => :in_ConnectorInterfaceTypeCode, " +
                    "in_ImportFolderTemplate => :in_ImportFolderTemplate, " +
                    "out_ConnectorId => :out_ConnectorId); " +
                "END;", createConnectorParameters);

            int connectorId = createConnectorParameters[4].Value.ToInt();

            var createConnectorFileParameters = new[] {
                         new OracleParameter("in_ConnectorId", connectorId),
                         new OracleParameter("in_ConnectorFileDataTypeId", customImportLayout.ConnectorFileDataTypeId),
                         new OracleParameter("in_FileName", customImportLayout.LayoutName),
                         new OracleParameter("in_TemplateFileName", customImportLayout.LayoutName.Replace(" ", "_") + "%DATE:yyyyMMdd%.txt"),
                         new OracleParameter("in_TransferTypeCode", "G"),
                         new OracleParameter("out_ConnectorFileId", OracleDbType.Int32, ParameterDirection.Output)
                    };

            await context.Database.ExecuteSqlCommandAsync(
                "BEGIN SP_GET_OR_CREATE_CONNECTOR_FILE(" +
                    "in_ConnectorId => :in_ConnectorId, " +
                    "in_ConnectorFileDataTypeId => :in_ConnectorFileDataTypeId, " +
                    "in_FileName => :in_FileName, " +
                    "in_TemplateFileName => :in_TemplateFileName, " +
                    "in_TransferTypeCode => :in_TransferTypeCode, " +
                    "out_ConnectorFileId => :out_ConnectorFileId); " +
                "END;", createConnectorFileParameters);

            return createConnectorFileParameters[5].Value.ToInt();
        }

        public async Task<int> GetConnectorCompanyFileId(int layoutId)
        {
            try
            {
                var layout = await context.EMS_CIMP_LAYOUTS.FirstOrDefaultAsync(x => x.CIMPLAYOUTID == layoutId);

                return layout.EMS_CONNECTOR_COMPANY_FILE.CONNECTORFILEID.ToInt();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetConnectorCompanyFileId for LayoutId: {LayoutId}", layoutId);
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
                    .Join(context.EMS_CONNECTOR_FILES,
                        ccf => ccf.CONNECTORFILEID,
                        cf => cf.CONNECTORFILEID,
                        (ccf, cf) => new { ccf, cf })
                    .Join(context.EMS_CIMP_FILE_TYPES,
                        combined => combined.cf.CONNECTORFILEID,
                        cft => cft.CONNECTORFILEID,
                        (combined, cft) => new { combined.ccf, combined.cf, cft })
                    .GroupJoin(context.EMS_CIMP_LAYOUTS.Where(x => x.ISACTIVE == "Y"),
                        combined => combined.ccf.CONNECTORCOMPANYFILEID,
                        cl => cl.CONNECTORCOMPANYFILEID,
                        (combined, clGroup) => new { combined.ccf, combined.cf, combined.cft, clGroup })
                    .SelectMany(
                        x => x.clGroup.DefaultIfEmpty(),
                        (x, cl) => new { x.ccf, x.cf, x.cft, cl })
                    .Where(x => x.ccf.COMPANYID == companyId)
                    .Select(x => new CustomImportLayoutDescriptor
                    {
                        CImpLayoutId = x.cl != null ? (int?)x.cl.CIMPLAYOUTID : null,
                        ConnectorCompanyFileId = (int)x.ccf.CONNECTORCOMPANYFILEID,
                        Name = x.cl == null ? x.cf.DISPLAYNAME : x.cl.NAME,
                        FileTypeName = x.cft.CODE,
                        FileTypeId = (int)x.cft.CIMPFILETYPEID,
                        TemplateFileName = x.ccf.FILENAME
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
                            EquityHolderAttributeId = y.EQUITYHOLDERATTRIBUTEID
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
                var requiredColumns = await context.EMS_CIMP_COLUMNS
                    .Where(x => x.CIMPFILETYPEID == customImportLayout.FileTypeId && (x.REQUIREMENTTYPE == RequirementTypeConstants.Key || x.REQUIREMENTTYPE == RequirementTypeConstants.NotNull || x.REQUIREMENTTYPE == RequirementTypeConstants.OptionalOnInsertButNotNullOnUpdate))
                    .Select(x => new MappingField
                    {
                        Id = (int)x.CIMPCOLUMNID,
                        FieldName = x.DISPLAYNAME,
                        Type = x.DATATYPE,
                        RequirementType = x.REQUIREMENTTYPE
                    }).ToListAsync();

                var missingCustomImportLayoutColumns = new List<MappingField>();

                var keyMappingFields = requiredColumns.Where(x => x.RequirementType == RequirementTypeConstants.Key);
                var missingKeyMappingFields = keyMappingFields.Where(x => customImportLayout.LayoutColumns.All(column => column.ColumnId != x.Id));
                missingCustomImportLayoutColumns.AddRange(missingKeyMappingFields);

                if (customImportLayout.OperationType == CustomImportOperationType.Insert)
                {
                    var notNullMappingFields = requiredColumns.Where(x => x.RequirementType == RequirementTypeConstants.NotNull);
                    var missingNotNullMappingFields = notNullMappingFields.Where(x => customImportLayout.LayoutColumns.All(column => column.ColumnId != x.Id));
                    missingCustomImportLayoutColumns.AddRange(missingNotNullMappingFields);
                }

                var nonNullableInvalidColumns = requiredColumns.Where(x => customImportLayout.LayoutColumns.Any(column => column.ColumnId == x.Id && column.UpdateWithNull)).ToList();

                var configs = await context.EMS_CIMP_FILE_TYPE_CONFIGS.Include(x => x.EMS_CIMP_FILE_TYPE)
                    .Where(x => x.CIMPFILETYPEID == customImportLayout.FileTypeId).ToListAsync();
                var actionConfigCode = CustomImportEnumTranslator.GetActionConfigCode(customImportLayout.ActionType);
                var isActionTypeValid = configs.Any(x => x.CONFIGCODE == actionConfigCode && x.ENABLED == "Y");
                var operationTypeConfigCode = CustomImportEnumTranslator.GetOperationTypeConfigCode(customImportLayout.OperationType);
                var isOperationTypeValid = configs.Any(x => x.CONFIGCODE == operationTypeConfigCode && x.ENABLED == "Y");

                if (!missingCustomImportLayoutColumns.Any() &&
                    !nonNullableInvalidColumns.Any() &&
                    isActionTypeValid &&
                    isOperationTypeValid)
                {
                    isValid = true;
                }

                return new ValidateCustomImportLayoutResult(isValid, missingCustomImportLayoutColumns, nonNullableInvalidColumns, isActionTypeValid, isOperationTypeValid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during validating Custom Import Layout for file type id: {FileTypeId}", customImportLayout.FileTypeId);
                throw;
            }
        }

        public async Task<ISaveResult> UpdateConnectorCompanyFileNameAsync(int companyId, int userId, int connectorCompanyFileId, string templateFileName)
        {
            try
            {
                var result = new SaveResult();
                var connectorCompanyFile = await context.EMS_CONNECTOR_COMPANY_FILES.FirstOrDefaultAsync(x => x.CONNECTORCOMPANYFILEID == connectorCompanyFileId);

                if (connectorCompanyFile == null)
                {
                    return ResultErrorFactory.GetErrorResult("File not found");
                }

                var hasDublicates = await context.EMS_CONNECTOR_COMPANY_FILES
                    .AnyAsync(x => x.FILENAME == templateFileName && x.COMPANYID == companyId && x.CONNECTORCOMPANYFILEID == connectorCompanyFile.CONNECTORCOMPANYFILEID);

                if (hasDublicates)
                {
                    return ResultErrorFactory.GetErrorResult("The same file template is already assigned to a different file");
                }

                connectorCompanyFile.FILENAME = templateFileName;
                result.RecordsChanged = await context.SaveChangesAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during updating ConnectorCompanyFileName for ConnectorCompanyFileId: {ConnectorCompanyFileId}", connectorCompanyFileId);
                throw;
            }
        }
    }
}
