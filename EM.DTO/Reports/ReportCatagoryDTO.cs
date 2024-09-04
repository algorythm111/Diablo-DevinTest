using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class ReportCatagoryDTO
    {
        public int CatagoryId { get; set; }
        public string CatagoryName { get; set; }
       
        public List<ReportSubcategoryDTO> reportSubcategories { get; set; }
    }   
}
