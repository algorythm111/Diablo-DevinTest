using EM.BusinessLogic.ESPP.Enums;
using System;


namespace EM.BusinessLogic.ESPP
{
    public class Amount
    {
        public decimal? Dollar { get; set; }
        public decimal? ElectionAmount { get; set; }
        public ElectionContributionMethod Method { get; set; }
        public decimal? Percentage { get; set; }
        public bool SalaryDefined { get; set; }

        public Amount()
        {
            Dollar = null;
            ElectionAmount = null;
            Method = ElectionContributionMethod.None;
            Percentage = null;
            SalaryDefined = false;
        }

        public bool IsDuplicateOf(Amount otherAmount)
        {
            if (otherAmount == null)
            {
                throw new ArgumentNullException(nameof(otherAmount));
            }
            return (Method == otherAmount.Method) &&
                (
                    (!ElectionAmount.HasValue && !otherAmount.ElectionAmount.HasValue) ||
                    (ElectionAmount.HasValue && otherAmount.ElectionAmount.HasValue && (ElectionAmount.Value == otherAmount.ElectionAmount.Value))
                );
        }
    }
}
