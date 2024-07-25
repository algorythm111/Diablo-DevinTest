namespace EM.DTO.LOGI
{
    /// <summary>
    /// Logi Error Response
    /// </summary>
    public class LogiErrorResponseDto
    {
        public string ExceptionMessage { get; set; }
        public string ExceptionType { get; set; }
        public string StackTrace { get; set; }
    }

}
