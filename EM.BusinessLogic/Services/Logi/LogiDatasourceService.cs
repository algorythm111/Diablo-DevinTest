using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Datasource.Interfaces;
using EM.LogiServices.Project.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi
{
    public class LogiDatasourceService : ILogiDatasourceService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiAccountService>();
        private readonly ILogiApiDatasourceService _logiAPIDatasourceService;
        private readonly ILogiApiFileService _logiAPIFileService;
        private readonly ILogiAccountService _logiAccountService;
        private const string DATACUBES_NOT_FOUND = "Data cubes not found.";
        private const string DATACUBE_NOT_FOUND = "Participant/Grant Attribute Cube not found.";
        private const string DATACUBE_ERROR_MESSAGE = "Error Fetching Grant/Participant Attribute Details";
        private const string DATACUBE_CHECKOUT_ERROR_MESSAGE = "Error Checking Out Grant/Participant Attribute Cube";
        private const string DATACUBE_CHECKIN_ERROR_MESSAGE = "Error Checking In Grant/Participant Attribute Cube";
        private const string DATACUBE_REFRESH_ERROR_MESSAGE = "Error Refreshing Grant/Participant Attribute Cube";
        private const string DATASOURCES_NOT_FOUND = "Data sources not found.";
        private const string DATASOURCE_NOT_FOUND = "Participant/Grant Attribute Datasource not found.";
        private const string DATASOURCE_ERROR_MESSAGE = "Error Fetching Grant/Participant Attribute Datasource Details";
        private const string DATASOURCE_UPDATE_ERROR_MESSAGE = "Error Updating Grant/Participant Attribute Datasource";
        private const string PARTICIPANT_ATTRIBUTE = "Participant Attribute";
        private const string GRANT_ATTRIBUTE = "Grant Attribute";
        private const string STORED_PROCEDURE = "Stored Procedure";

        public LogiDatasourceService(ILogiApiDatasourceService logiAPIDatasourceService, ILogiApiFileService logiAPIFileService, ILogiAccountService logiAccountService)
        {
            this._logiAPIDatasourceService = logiAPIDatasourceService;
            this._logiAPIFileService = logiAPIFileService;
            _logiAccountService = logiAccountService;
        }

        /// <summary>
        /// Get security ids
        /// </summary>
        /// <param name="sidType"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiSecurityIdsDto>> GetSecurityIds(DatasourceSecurityIdentityType sidType = DatasourceSecurityIdentityType.ALL)
        {
            return await _logiAPIDatasourceService.GetSecurityIds(sidType);
        }

        /// <summary>
        /// Get datasource field
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceField>> GetDatasourceField(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceField(sourceId);
        }

        /// <summary>
        /// Get Datasource filters
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceRowFilterDto>> GetDatasourceSecurityRowFilters(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceSecurityRowFilters(sourceId);
        }

        /// <summary>
        /// Save filters for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiRowFilterDto>> SaveDatasourceSecurityRowFilters(string sourceId, LogiRowFilterDto request)
        {
            return await _logiAPIDatasourceService.SaveDatasourceSecurityRowFilters(sourceId, request);
        }

        /// <summary>
        /// Get security field for column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceColumnFilterDto>> GetDatasourceSecurityColumnFilters(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceSecurityColumnFilters(sourceId);
        }

        /// <summary>
        /// Save filters for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiColumnFilterDto>> SaveDatasourceSecurityColumnFilters(string sourceId, LogiColumnFilterDto request)
        {
            return await _logiAPIDatasourceService.SaveDatasourceSecurityColumnFilters(sourceId, request);
        }

        /// <summary>
        /// Refresh Grant/Participant Attribute Data Cube / Data Source
        /// </summary>
        /// <param name="attributeName"></param>
        /// <param name="isAdded"></param>
        /// <param name="isParticipantAttribute"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> RefreshAttributeCubeAndSource(string attributeName, bool isAdded, bool isParticipantAttribute)
        {
            //For Managed 
            var managedResponse = await RefreshManagedCube(isParticipantAttribute);
            //For VDD
            var vddResponse = await RefreshVDDSource(attributeName, isAdded, isParticipantAttribute);
            return new LogiAPIResponseDTO<bool>
            {
                IsSuccess = managedResponse.IsSuccess && vddResponse.IsSuccess,
                Result = managedResponse.Result && vddResponse.Result
            };
        }

        private async Task<LogiAPIResponseDTO<bool>> RefreshVDDSource(string attributeName, bool isAdded, bool isParticipantAttribute)
        {
            // Get All Datasources
            var datasources = await _logiAPIDatasourceService.GetAllDataSources();
            if (!datasources.IsSuccess)
            {
                return CreateErrorMessage(DATASOURCES_NOT_FOUND);
            }
            var attributeNameWithSpaceRemove = attributeName.Replace(" ", "_");
            var attributeOriginalName = attributeName;

            // Find Participant Attributes and Grant Attributes Ids by Name
            var attributeDatasource = datasources.Result.Content.FirstOrDefault(x => x.Name == (isParticipantAttribute ? PARTICIPANT_ATTRIBUTE+"s" : GRANT_ATTRIBUTE+"s"));
            if (attributeDatasource == null)
            {
                return CreateErrorMessage(DATASOURCE_NOT_FOUND);
            }
            // Get Grant/Participant Attribute Source information
            var attributeDatasourceInfo = await _logiAPIDatasourceService.GetDataSource(attributeDatasource.InventoryItemId);
            if (!attributeDatasourceInfo.IsSuccess)
            {
                return CreateErrorMessage(DATASOURCE_ERROR_MESSAGE);
            }
            var nativeField = new LogiDatasourceResponseNativeFieldDTO
            {
                FieldName = attributeNameWithSpaceRemove.ToLower(),
                OriginalFieldName = attributeOriginalName
            };
            var isFieldExist = attributeDatasourceInfo.Result.Storage.DataEntities[0].NativeFields.Any(x => x.FieldName == nativeField.FieldName);
            if (!isFieldExist && isAdded)
            {
                attributeDatasourceInfo.Result.Storage.DataEntities[0].NativeFields.Add(nativeField);
                // Update to add added attribute
                var updateDatasourceResponse = await _logiAPIDatasourceService.UpdateDataSource(attributeDatasourceInfo.Result, attributeDatasource.InventoryItemId);
                if (!updateDatasourceResponse.IsSuccess)
                {
                    return CreateErrorMessage(DATASOURCE_UPDATE_ERROR_MESSAGE);
                }
            }
            else if (isFieldExist && !isAdded)
            {
                attributeDatasourceInfo.Result.Storage.DataEntities[0].NativeFields.RemoveAll(x => x.FieldName == nativeField.FieldName);
                var updateDatasourceResponse = await _logiAPIDatasourceService.UpdateDataSource(attributeDatasourceInfo.Result, attributeDatasource.InventoryItemId);
                if (!updateDatasourceResponse.IsSuccess)
                {
                    return CreateErrorMessage(DATASOURCE_UPDATE_ERROR_MESSAGE);
                }
            }
            return new LogiAPIResponseDTO<bool>
            {
                IsSuccess = true,
                Result = true
            };
        }

        private async Task<LogiAPIResponseDTO<bool>> RefreshManagedCube(bool isParticipantAttribute)
        {
            var getDefaultProject = await _logiAccountService.GetDefaultProject();
            var datacubes = await _logiAPIDatasourceService.GetAllDataCubes(getDefaultProject.Id);
            if (!datacubes.IsSuccess)
            {
                return CreateErrorMessage(DATACUBES_NOT_FOUND);
            }

            var attributeDataCube = datacubes.Result.Find(x => x.Name == (isParticipantAttribute ? PARTICIPANT_ATTRIBUTE : GRANT_ATTRIBUTE));
            if (attributeDataCube == null)
            {
                return CreateErrorMessage(DATACUBE_NOT_FOUND);
            }

            var datacube = await _logiAPIDatasourceService.GetDataCube(attributeDataCube.Id);
            if (!datacube.IsSuccess)
            {
                return CreateErrorMessage(DATACUBE_ERROR_MESSAGE);
            }

            var transform = datacube.Result.Process.Transforms.Find(x => x.ComponentName == STORED_PROCEDURE);

            var checkoutResponse = await _logiAPIFileService.CheckOutFile(attributeDataCube.Id);
            if (!checkoutResponse.IsSuccess)
            {
                return CreateErrorMessage(DATACUBE_CHECKOUT_ERROR_MESSAGE);
            }

            var refreshResponse = await _logiAPIDatasourceService.RefreshTransform(attributeDataCube.Id, transform.Id);
            if (!refreshResponse.IsSuccess)
            {
                return CreateErrorMessage(DATACUBE_REFRESH_ERROR_MESSAGE);
            }

            var checkinResponse = await _logiAPIFileService.CheckInFile(attributeDataCube.Id);
            if (!checkinResponse.IsSuccess)
            {
                return CreateErrorMessage(DATACUBE_CHECKIN_ERROR_MESSAGE);
            }

            return new LogiAPIResponseDTO<bool>
            {
                IsSuccess = true,
                Result = true
            };
        }

        private LogiAPIResponseDTO<bool> CreateErrorMessage(string errorMessage)
        {
            log.Error(errorMessage);
            return new LogiAPIResponseDTO<bool>
            {
                IsSuccess = false,
                Result = false,
                Errors = new List<LogiAPIErrorResponseDto> { new LogiAPIErrorResponseDto { Errors = new[] { errorMessage } } }
            };
        }
    }
}
