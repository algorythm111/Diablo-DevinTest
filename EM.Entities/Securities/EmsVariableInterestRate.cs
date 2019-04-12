using System;

namespace EM.Entities.Securities
{
    public class EmsVariableInterestRate
    {
        public DateTime From { get; set; }
        public decimal Id { get; set; }
        public decimal Rate { get; set; }
        public decimal SecurityId { get; set; }
        public virtual EmsSeedCapital SeedCapital { get; set; }
        public DateTime To { get; set; }
    }
}