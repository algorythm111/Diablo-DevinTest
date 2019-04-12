using System;
using System.Collections.Generic;
using EM.BusinessLogic.Connectors.Enums;

namespace EM.BusinessLogic.Connectors
{
    public class ConnectorDataFilter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ConnectorFilterType FilterType { get; set; }
        public ConnectorFilterCategory FilterCategory { get; set; }
        public bool IsEnabled { get; set; }
        public List<string> SelectedValues { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ConnectorDataFilter()
        {
            SelectedValues = new List<string>();
        }
    }
}
