using System;
using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class ConnectorDataFilterDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FilterType { get; set; } // enum
        public string FilterCategory { get; set; } // enum
        public bool IsEnabled { get; set; }
        public List<string> SelectedValues { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ConnectorDataFilterDTO()
        {
            SelectedValues = new List<string>();
        }
    }
}
