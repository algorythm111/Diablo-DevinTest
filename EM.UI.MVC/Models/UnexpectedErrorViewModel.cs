namespace EM.UI.MVC.Models
{
    public class UnexpectedErrorViewModel
    {
        public bool DebugEnabled { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
    }
}