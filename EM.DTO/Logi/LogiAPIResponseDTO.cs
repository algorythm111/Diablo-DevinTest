namespace EM.DTO.Logi
{
    public class LogiAPIResponseDTO : LogiAPIResponseBase
    {
       
    }

    public class LogiAPIResponseDTO<TResult> : LogiAPIResponseBase
    {
        public TResult Result { get; set; }

    }
}
