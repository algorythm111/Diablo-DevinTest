using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Transactions
{
    public class TaLetterControlNumberDTO
    {
        public long Id { get; set; }
        public string Prefix { get; set; }
        public long NextNumber { get; set; }
    }
}
