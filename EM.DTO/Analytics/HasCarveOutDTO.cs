using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Analytics
{
    public class HasCarveOutDTO
    {
        public bool HasCarveOut { get; set; }

        public HasCarveOutDTO(bool hasCarveOut)
        {
            HasCarveOut = hasCarveOut;
        }
    }
}
