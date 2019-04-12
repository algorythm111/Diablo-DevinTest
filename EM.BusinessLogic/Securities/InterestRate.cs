using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Securities
{
    /// <summary>
    /// Represents a variable interest rate associated with a security.
    /// </summary>
    /// <inheritdoc cref="BaseEntity"/>
    public class InterestRate : BaseEntity
    {
        public DateTime From { get; set; }
        public decimal Rate { get; set; }
        public int SecurityId { get; set; }
        public DateTime To { get; set; }
    }
}