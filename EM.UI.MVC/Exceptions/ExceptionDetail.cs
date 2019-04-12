using System;

namespace EM.UI.MVC.Exceptions
{
    public class ExceptionDetail
    {
        public string Controller { get; set; }
        public string Action { get; set; }
        public Exception Exception { get; set; }
    }
}