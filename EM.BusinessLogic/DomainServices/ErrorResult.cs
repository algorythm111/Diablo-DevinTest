using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.DomainServices
{
    public class ErrorResult : ISaveResult
    {
        public bool Successful { get; } = false;
        public IList<string> Errors { get; set; }
        public IList<string> Messages { get; set; }
        public IList<string> Warnings { get; set; }
        public int RecordsChanged { get; set; }
        public List<int> CreatedIds { get; set; }

        public DateTime StartTime
        {
            get;

            set;
        }

        public DateTime EndTime
        {
            get;

            set;
        }

        public ErrorResult()
        {
            Messages = new List<string>();
            Errors = new List<string>();
            CreatedIds = new List<int>();
        }
    }
}
