using EM.BusinessLogic.Connectors.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Connectors
{
    public class Connector
    {
        public int CompanyId { get; set; }
        public int ConnectorId { get; set; }
        public ConnectorInterfaceType ConnectorInterfaceType { get; set; }
        public ConnectorRelationshipType ConnectorRelationship { get; set; }
        public ConnectorType ConnectorType { get; set; }
        public int ExportScheduleId { get; set; }
        public int ImportScheduleId { get; set; }
        public bool SupportsImplementation { get; set; }
    }
}
