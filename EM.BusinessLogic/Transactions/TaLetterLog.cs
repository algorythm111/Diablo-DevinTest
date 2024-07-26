using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Transactions
{
    public class TaLetterLog : BaseEntity
    {
        public string LetterName { get; set; }
        public string ControlNumber { get; set; }
        public string StatusCode { get; set; }
        public string RunType { get; set; }
        public DateTimeOffset SentDate { get; set; }
    }
}
