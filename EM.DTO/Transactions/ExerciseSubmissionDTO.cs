using System;

namespace EM.DTO.Transactions
{
    public class ExerciseSubmissionDTO
    {
        public int Id { get; set; } // exer Id
        public int CompanyId { get; set; }
        public int BrokerId { get; set; }
        public int AdvisorId { get; set; }

        public int EquityHolderId { get; set; }

        public bool IsSar { get; set; }
        public int AwardId { get; set; }

        public DateTime? ExerciseDate { get; set; }
        public decimal SharesToExercise { get; set; }
        public string ExerciseStatus { get; set; } // enum

        public string AwardPaymentMethod { get; set; } // enum
        public string TaxPaymentMethod { get; set; } // enum
        public string ShareElectionMethod { get; set; } // enum
        public decimal SalePrice { get; set; } 
        public decimal FMVforSharePayment { get; set; } 
        public decimal FMVforExerciseDate { get; set; } 
        public bool SellRemaining { get; set; } 

        public bool BypassAutomaticExecution { get; set; }
        public string OrderActionType { get; set; } // enum
        public decimal LimitPrice { get; set; }

        public string StockSwapMethod { get; set; } // enum
        public decimal SurrenderedShares { get; set; }
        public bool Take83bElection { get; set; }
        public DateTime? ElectionDateFor83b { get; set; }
        public bool Is10b51Trade { get; set; }
    }
}
