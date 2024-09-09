using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class ReportCategoryDTO
    {
        /// <summary>
        /// Cat
        /// </summary>
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<ReportSubcategoryDTO> ReportSubcategories { get; set; }
    }   
}
