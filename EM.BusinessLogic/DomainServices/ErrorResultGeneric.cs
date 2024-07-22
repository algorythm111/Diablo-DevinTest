using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.DomainServices
{
    public class ErrorResultGeneric<T> : ISaveResult<T>
    {
        public bool Successful { get; } = false;
        public IList<string> Errors { get; set; }
        public IList<string> Messages { get; set; }
        public IList<string> Warnings { get; set; }
        public int RecordsChanged { get; set; }
        public List<T> CreatedIds { get; set; }

        public ErrorResultGeneric()
        {
            Messages = new List<string>();
            Errors = new List<string>();
            CreatedIds = new List<T>();
        }
    }
}
