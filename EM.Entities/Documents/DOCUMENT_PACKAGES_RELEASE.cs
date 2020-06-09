using EM.Entities.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DOCUMENT_PACKAGE_RELEASE
    {
        public decimal DOCUMENTPACKAGERELEASEID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal COUNTER { get; set; }

        public BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
