using System;
using EM.Entities.Equityholders;

namespace EM.Entities.Securities
{
    /// <summary>
    /// Entity type that represents a single cash and/or interest payment made on a Seed Capital Issuance.
    /// </summary>
    public class EMS_SEEDCAPITAL_PAYMENT
    {
        /// <summary>
        /// The amount of the total payment that was made to interest.
        /// </summary>
        public decimal AmountAppliedToInterest { get; set; }

        /// <summary>
        /// The amount of the total payment that was made to principal.
        /// </summary>
        public decimal AmountAppliedToPrincipal { get; set; }

        /// <summary>
        /// The unique ID of the company entity associated with the payment.
        /// </summary>
        public int CompanyId { get; set; }

        /// <summary>
        /// The date and time that the payment entity was initially saved to the underlying data store.
        /// </summary>
        public DateTime CreatedDateTime { get; internal set; }

        /// <summary>
        /// The <see cref="EMS_EQUITYHOLDER"/> entity associated with the payment entity.
        /// </summary>
        public virtual EMS_EQUITYHOLDER EquityHolder { get; set; }

        /// <summary>
        /// The unique ID of the participant associated with the payment entity.
        /// </summary>
        public decimal EquityHolderId { get; set; }

        /// <summary>
        /// The payment record's unique ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity representing the Seed Capital
        /// Issuance associated with this payment.
        /// </summary>
        public virtual EMS_SEEDCAPITAL_SECURITY_ISSUE Issuance { get; set; }

        /// <summary>
        /// The unique ID of the associated <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity.
        /// </summary>
        public decimal IssuanceId { get; set; }

        /// <summary>
        /// The date that the payment was or will be made.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// The unique ID of the associated role that created the payment entity.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// The unique ID of the associated user account that created the payment entity.
        /// </summary>
        public int UserId { get; set; }
    }
}