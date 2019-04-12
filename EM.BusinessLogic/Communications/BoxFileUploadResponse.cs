using System;

namespace EM.BusinessLogic.Communications
{
    public class BoxFileUploadResponse
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
        public DateTime Created_At { get; set; }
    }
}
