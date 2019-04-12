using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Helpers
{
    public class DateSearch
    {
        public DateTime? OnDate { get; set; }
        public DateTime? BeforeDate { get; set; }
        public DateTime? AfterDate { get; set; }
        public DateTime? BetweenStart { get; set; }
        public DateTime? BetweenEnd { get; set; }
    }
}
