namespace EM.DTO.LOGI
{
    public class LogiAPIResponseDTO : LogiAPIResponseBase
    {
       
    }

    public class LogiAPIResponseDTO<TResult> : LogiAPIResponseBase
    {
        public TResult Result { get; set; }

    }
}
