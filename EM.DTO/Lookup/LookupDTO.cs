using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class LookupDTO
    {
        public int Id { get; set; }
        public List<LookupCategoryDTO> LookupCategories { get; set; }
    }
}