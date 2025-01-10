using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.CustomImport.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.CustomImports;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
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
                    .Where(x => x.CIMPFILETYPEID == fileTypeId)
                    .Select(x => new MappingField
                    {
                        Id = (int)x.CIMPCOLUMNID,
                        FieldName = x.DISPLAYNAME,
                        Type = x.DATATYPE,
                        RequirementType = x.REQUIREMENTTYPE ?? RequirementTypeConstants.Optional
                    }).ToListAsync();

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
                    .Select(x => new FileType
                    {
                        Id = (int)x.CIMPFILETYPEID,
                        Type = x.CODE,
                        FileName = x.DISPLAYNAME,
                        ConnectorFileDataTypeId = (int)x.CONNECTORFILEDATATYPEID
                    }).ToListAsync();

                return fileTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetFileTypes");
                throw;
            }
        }

        public async Task<ISaveResult> SaveLayout(CustomImportLayout customImportLayout, int companyId, int userId)
        {
            var result = new SaveResult();
            var connectorEnumTranslator = new ConnectorEnumTranslator();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var createConnectorParameters = new[] {
                         new OracleParameter("in_CompanyId", companyId),
                         new OracleParameter("in_ConnectorTypeCode", connectorEnumTranslator.TranslateConnectorType(ConnectorType.Issuer)),
                         new OracleParameter("in_ConnectorInterfaceTypeCode", connectorEnumTranslator.TranslateConnectorInterfaceType(ConnectorInterfaceType.Boomi)),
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

                    var connectorId = createConnectorParameters[4].Value.ToInt();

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

                    var connectorFileId = createConnectorFileParameters[5].Value.ToInt();

                    var layout = new EMS_CIMP_LAYOUT
                    {
                        CIMPFILETYPEID = customImportLayout.FileTypeId,
                        CONNECTORFILEID = connectorFileId,
                        COMPANYID = companyId,
                        NAME = customImportLayout.LayoutName,
                        HEADERROWCOUNT = customImportLayout.LayoutColumns.Count,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId,
                        ACTIONTYPE = CustomImportEnumTranslator.TranslateActionType(customImportLayout.ActionType),
                        OPERATIONTYPE = customImportLayout.OperationType,
                        EMS_CIMP_LAYOUT_COLUMNS = customImportLayout.LayoutColumns.Select(x => new EMS_CIMP_LAYOUT_COLUMN
                        {
                            CIMPFILETYPEID = customImportLayout.FileTypeId,
                            CIMPCOLUMNID = x.ColumnId,
                            COLUMNORDER = x.ColumnOrder,
                            TITLE = x.Title,
                            FORMAT = x.Format,
                            UPDATEWITHNULL = x.UpdateWithNull ? "Y" : "N",
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = userId
                        }).ToList()
                    };


                    context.EMS_CIMP_LAYOUTS.Add(layout);
                    result.RecordsChanged += await context.SaveChangesAsync();
                    trans.Commit();
                    result.CreatedIds.Add(layout.CIMPLAYOUTID.ToInt());
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw;
                }

                return result;
            }
        }

        public async Task<int> GetConnectorCompanyFileId(int layoutId)
        {
            try
            {
                var result = from ecl in context.EMS_CIMP_LAYOUTS
                             join eccf in context.EMS_CONNECTOR_COMPANY_FILES
                                 on ecl.CONNECTORFILEID equals eccf.CONNECTORFILEID into joined
                             from eccf in joined.DefaultIfEmpty()
                             where ecl.CIMPLAYOUTID == layoutId
                             select eccf.CONNECTORCOMPANYFILEID;

                var entityId = await result.FirstOrDefaultAsync();
                return entityId.ToInt();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetConnectorCompanyFileId for LayoutId: {LayoutId}", layoutId);
                throw;
            }
        }

        public async Task<ISaveResult> Import(int companyId, int userId, ConnectorCompanyProfile connector, int fileTypeId, byte[] file, ActionType actionType)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result = (SaveResult)_connectorRepository.ImportFile(companyId, userId, connector, fileTypeId, file);

                    var actionTypeParams = new[] {
                         new OracleParameter("in_transferqueueid", result.CreatedIds.First()),
                         new OracleParameter("in_parmname", ActionTypeParamName),
                         new OracleParameter("in_parmvalue", CustomImportEnumTranslator.TranslateActionType(actionType))
                    };

                    await context.Database.ExecuteSqlCommandAsync(
                        "BEGIN pkg_ems_connector_interface.create_transfer_queue_params(" +
                            "in_transferqueueid => :in_transferqueueid, " +
                            "in_parmname => :in_parmname, " +
                            "in_parmvalue => :in_parmvalue); " +
                        "END;", actionTypeParams);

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
                var files = await context.EMS_CIMP_LAYOUTS
                    .Select(x => new CustomImportLayoutDescriptor
                    {
                        CImpLayoutId = (int)x.CIMPLAYOUTID,
                        Name = x.NAME,
                        FileTypeName = x.EMS_CIMP_FILE_TYPE.DISPLAYNAME
                    }).ToListAsync();

                return files;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetCustomImportLayoutsAsync");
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
                        RequirementType = x.REQUIREMENTTYPE ?? RequirementTypeConstants.Optional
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

                if (!missingCustomImportLayoutColumns.Any())
                {
                    isValid = true;
                }

                return new ValidateCustomImportLayoutResult(isValid, missingCustomImportLayoutColumns, nonNullableInvalidColumns);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during validating Custom Import Layout for file type id: {FileTypeId}", customImportLayout.FileTypeId);
                throw;
            }
        }
    }
}
