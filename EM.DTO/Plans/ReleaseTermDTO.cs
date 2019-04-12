using System;

namespace EM.DTO.Plans
{
    public class ReleaseTermDTO
    {
        public string ReleaseTermType { get; set; } // enum
        public DateTime ReleaseDate { get; set; }
        public int ReleaseYears { get; set; }
    }
}
