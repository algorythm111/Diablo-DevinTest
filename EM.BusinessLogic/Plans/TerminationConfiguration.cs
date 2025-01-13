using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    public class TerminationConfiguration
    {
        public TerminationType TerminationType { get; set; }
        public int TerminationTypeId { get; set; }

        public string TerminationReason
        {
            get => IsCustomTermReason && !string.IsNullOrWhiteSpace(TerminationDescription)
                ? $"{TerminationValue} - {TerminationDescription}"
                : TerminationValue;
        }

        public TerminationAction TerminationAction { get; set; }
        public TerminationExercisePeriod TerminationExercisePeriod { get; set; }
        public int TerminationExercisePeriodUnits { get; set; }

        /// <summary>
        /// Gets a boolean value that determines if this termination configuration
        /// represents a custom termination reason specific to a company.
        /// </summary>
        /// <remarks>This property is not designed to be mapped to a DTO.</remarks>
        public bool IsCustomTermReason { get; set; }
        /// <summary>
        /// The DESCRIPTION field of the termination type lookup table. 
        /// </summary>
        /// <remarks>This property is not designed to be mapped to a DTO.</remarks>
        public string TerminationDescription { get; set; }
        /// <summary>
        /// The VALUE field of the termination type lookup table.
        /// </summary>
        /// <remarks>This property is not designed to be mapped to a DTO.</remarks>
        public string TerminationValue { get; set; }
    }
}