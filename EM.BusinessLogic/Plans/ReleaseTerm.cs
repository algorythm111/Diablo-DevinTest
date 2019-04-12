using System;
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    public class ReleaseTerm
    {
        public ReleaseTermType ReleaseTermType { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleaseYears { get; set; }
    }
}
