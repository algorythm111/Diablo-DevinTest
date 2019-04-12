using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class LookupCategoryDTO
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public List<LookupValueDTO> LookupValues { get; set; }
        public bool IsValues { get; set; }
        public LookupCategoryDTO ParentLookupCategory { get; set; }
    }
}