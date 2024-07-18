using System.Collections.Generic;

namespace EM.LogiServices.Common
{
    public class Response<TResult>
    {
        public bool isSuccess { get; set; }

        public IList<string> Errors { get; set; }

        public TResult Result { get; set; }
    }
}
