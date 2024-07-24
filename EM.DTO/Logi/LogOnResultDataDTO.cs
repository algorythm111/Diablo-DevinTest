namespace EM.DTO.LOGI
{
    /// <summary>
    /// Log On Token DTO
    /// </summary>
    public class LogiErrorResponseDto
    {
        public string ExceptionMessage { get; set; }
        public string ExceptionType { get; set; }
        public string StackTrace { get; set; }
    }

}
