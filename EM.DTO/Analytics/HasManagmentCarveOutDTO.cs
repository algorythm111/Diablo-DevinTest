using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Analytics
{
    public class HasManagmentCarveOutDTO
    {
        public bool HasCarveOutManagement { get; set; }

        public HasManagmentCarveOutDTO(bool hasCarveOutManagement)
        {
            HasCarveOutManagement = hasCarveOutManagement;
        }
    }
}
