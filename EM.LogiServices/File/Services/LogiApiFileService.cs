
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Interfaces;
using System;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Services
{
    public class LogiApiFileService : ILogiApiFileService
    {
        private const string LOGI_QUERY_ROUTE = "File/Query/";
        private const string LOGI_FILE_CHECKOUT_ROUTE = "File/CheckOut";
        private const string LOGI_FILE_CHECKIN_ROUTE = "File/CheckIn";
        private readonly ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiFileService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }
        /// <summary>
        /// Gets all the dashboard files from Logi Managed Dashboard
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiFileDataDto[]>> QueryFilesFromManagedDashboard(LogiFileSystemEntriesOptionsDto data, string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);

            return await _logiAPICallHelper.PostAsync<LogiFileSystemEntriesOptionsDto, LogiFileDataDto[]>(data, LOGI_QUERY_ROUTE, headers);
        }

        /// <summary>
        /// Check out File
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiCheckOutResultDataDTO>> CheckOutFile(Guid id)
        {
            var adminToken = await _logiAPICallHelper.GetAdminLoginToken();
            var adminHeaders = _logiAPICallHelper.GetAuthHeader(adminToken);
            var response = await _logiAPICallHelper.PutAsync<Guid[], LogiCheckOutResultDataDTO>(new Guid[] {id },LOGI_FILE_CHECKOUT_ROUTE + "/" + id, adminHeaders);
            return response;
        }

        /// <summary>
        /// Check in File
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiCheckOutResultDataDTO>> CheckInFile(Guid id)
        {
            var adminToken = await _logiAPICallHelper.GetAdminLoginToken();
            var adminHeaders = _logiAPICallHelper.GetAuthHeader(adminToken);
            var response = await _logiAPICallHelper.PostAsync<LogiCheckInOptionsDTO, LogiCheckOutResultDataDTO>(new LogiCheckInOptionsDTO() {Comments="Refresh Cube Automatically" }, LOGI_FILE_CHECKIN_ROUTE + "/" + id, adminHeaders);
            return response;
        }
    }
}
