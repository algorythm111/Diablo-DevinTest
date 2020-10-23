using System;
using System.Collections.Generic;

namespace EM.DTO.CapControls
{
    public class ExercisesDTO
    {
        public Dictionary<int, ExerciseDTO> BaseList { get; set; }
        public Dictionary<decimal, ExerciseDTO> ExerciseList { get; set; }
        public Dictionary<decimal, ExerciseDTO> OptionAggListWorking { get; set; }
        public Dictionary<int, ExerciseDTO> OptionAggListSeries { get; set; }
        public Dictionary<int, decimal> OptionAggListSeriesTotal { get; set; }
        public Dictionary<int, ExerciseDTO> WarAggListSeries { get; set; }
        public Dictionary<int, ExerciseDTO> SarAggListSeries { get; set; }
        public Dictionary<int, ExerciseDTO> ConAggListSeries { get; set; }
        public Dictionary<decimal, ExerciseDTO> WarrantAggListWorking { get; set; }
        public Dictionary<string, ExerciseDTO> WarrantPrefAggList { get; set; }
        public Dictionary<string, ExerciseDTO> DebtPrefAggList { get; set; }
        public Dictionary<string, ExerciseDTO> DebtPrefAggListFromTo { get; set; }
        public Dictionary<decimal, ExerciseDTO> SARSAggListWorking { get; set; }
        public Dictionary<decimal, ExerciseDTO> DebtAggListWorking { get; set; }
        public SortedList<decimal, decimal> DeltaList { get; set; }
        public Dictionary<string, Decimal> AggSeriesPrice;
        public Dictionary<string, Decimal> AggSeriesShares;

        public decimal TotalProceedsFromOptWar { get; set; }
        public decimal TotalProceedsFromOptInclude { get; set; }
        public decimal TotalProceedsFromWarInclude { get; set; }
        public decimal TotalProceedsFromWarPrefInclude { get; set; }
        public decimal TotalProceedsFromConInclude { get; set; }
        public decimal TotalSharesFromOpt { get; set; }
        public decimal TotalSharesFromWar { get; set; }
        public decimal TotalSharesFromWarPref { get; set; }
        public decimal TotalSharesFromCon { get; set; }
        public decimal TotalSharesFromConPref { get; set; }
        public decimal TotalProceedsFromSAR { get; set; }
        public decimal TotalAmountSars { get; set; }
        public decimal TotalProceedsFromConDebt { get; set; }
        public decimal TotalOptWarExercisedIntoCommon { get; set; }
        public decimal TotalConDebtIntoCommon { get; set; }
        public decimal TotalConDebtToPay { get; set; }
        public decimal FinalPrice { get; set; }
        public decimal TotalConDebtConverted { get; set; }
        public decimal TotalConDebtUnconverted { get; set; }
        public decimal TotalSarsPayoutInclude { get; set; }

        private int clientID;
        private DateTime closeDate;
        private AdjustmentsDTO Adjustments;
    }
}
