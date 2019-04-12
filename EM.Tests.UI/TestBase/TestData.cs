using System;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// Entities that exist after Database deploy
    /// </summary>
    internal static class TestData
    {
        internal static class EquityHolderName
        {
            internal const string McLego = "Mclego";
            internal const string Calresien = "Calresien";
            internal const string Chewbaca = "Chewbaca";
        }

        internal static class EquityHolderCode
        {
            /// <summary>
            /// Participant Id = 3737026
            /// </summary>
            internal const string Aveers = "Aveers";

            /// <summary>
            /// Participant Id = 3737027
            /// </summary>
            internal const string Bmann = "Bmann";

            /// <summary>
            /// Participant Id = 3737031
            /// </summary>
            internal const string Cchewbaca = "Cchewbaca";

            /// <summary>
            /// Participant Id = 3737030
            /// </summary>
            internal const string Lorgana = "Lorgana";

            /// <summary>
            /// Participant Id = 3737035
            /// </summary>
            internal const string Lcalresien = "Lcalresien";

            /// <summary>
            /// Participant Id = 3737029
            /// </summary>
            internal const string Lskywalker = "Lskywalker";

            /// <summary>
            /// Participant Id = 3737271
            /// </summary>
            internal const string Imashithead = "Imashithead";
        }

        internal static class EquityHolderId
        {
            internal const int Aveers = 3737026;
            internal const int Bmann = 3737027;
            internal const int Cchewbaca = 3737031;
            internal const int Lorgana = 3737030;
            internal const int Lcalresien = 3737035;
            internal const int Lskywalker = 3737029;
            internal const int Imashithead = 3737271;
        }

        internal static class SecurityName
        {
            internal const string AwardShares = "Award Shares";
            internal const string OptionShares = "Option Shares";
            internal const string ShareTesting = "Share Testing";
        }

        internal static class SecurityId
        {
            internal const int OptionShares = 67503;
            internal const int AwardShares = 67504;
        }

        internal static class PlanName
        {
            /// <summary>
            /// Award Plan
            /// </summary>
            internal const string AwardPlan = "Award Plan";

            /// <summary>
            /// Option Plan
            /// </summary>
            internal const string OptionPlan = "Option Plan";
        }

        internal static class PlanId
        {
            /// <summary>
            /// Option Plan ID
            /// </summary>
            internal const int OptionPlan = 74993;
        }

        internal static class VestingTemplateName
        {
            /// <summary>
            /// Cliff: 1 segment, 1 Day, Periodically (1 tranche)
            /// TODO rename to "1 Day"
            /// </summary>
            internal const string Cliff = "Cliff";

            /// <summary>
            /// 50/50 Grant and Add : 1 segment, 2 Days, Periodically (2 tranches)
            /// TODO rename to "Two Day 50%"
            /// </summary>
            internal const string And50 = "50/50 Grant and Add";

            /// <summary>
            /// 1 Month : 1 segment, 1 Month, Once at End (1 tranche)
            /// </summary>
            internal const string OneMonth = "1 Month";

            /// <summary>
            /// Two Month 50% : 1 segment, 2 Month, Periodically (2 tranches)
            /// </summary>
            internal const string TwoMonth50 = "Two Month 50%";

            /// <summary>
            /// 1 Year : 1 segment, 1 Year, Once at end  (1 tranche)
            /// </summary>
            internal const string OneYear = "1 Year";

            /// <summary>
            /// Cliff Vesting After 5 : 1 segment, 1 Years, Once At End (1 tranche)
            /// </summary>
            internal const string Cliff5Years = "Cliff Vesting After 5";

            /// <summary>
            /// Two Year 50% : 1 segment, 2 Years, Periodically (2 tranches)
            /// </summary>
            internal const string TwoYear50 = "Two Year 50%";

            /// <summary>
            /// Four Year 25% : 1 segment, 4 Years, Periodically (4 tranches)
            /// </summary>
            internal const string FourYear25 = "Four Year 25%";
        }

        internal static class VestingTemplateId
        {
            /// <summary>
            /// Cliff : 1 segment, 1 Day, Periodically (1 tranche)
            /// </summary>
            internal const int Cliff = 119613;

            /// <summary>
            /// 50/50 Grant and Add : 1 segment, 2 Days, Periodically (2 tranches)
            /// TODO rename to "Two Day 50%"
            /// </summary>
            internal const int TwoDay50 = 119612;

            /// <summary>
            /// 1 Month : 1 segment, 1 Month, Once at End (1 tranche)
            /// </summary>
            internal const int OneMonth = 121429;

            /// <summary>
            /// Two Month 50% : 1 segment, 2 Month, Periodically (2 tranches)
            /// </summary>
            internal const int TwoMonth50 = 126964;

            /// <summary>
            /// 1 Year : 1 segment, 1 Year, Once at end (1 tranche)
            /// </summary>
            internal const int OneYear = 125553;

            /// <summary>
            /// Two Year 50% : 1 segment, 2 Years, Periodically (2 tranches)
            /// </summary>
            internal const int TwoYear50 = 126962;

            /// <summary>
            /// Four Year 25% : 1 segment, 4 Years, Periodically (4 tranches)
            /// </summary>
            internal const int FourYear25 = 119616;
        }

        internal static class PerformanceCycleName
        {
            /// <summary>
            /// Automation Goal : 1 Month Performance Cycle for 1 metric from 10 to 9999
            /// </summary>
            internal const string OneMonthCycle = "Automation Goal";

            /// <summary>
            /// One Year Cycle : 1 Year Performance Cycle for 1 metric from 10 to 500
            /// </summary>
            internal const string OneYearCycle = "One Year Cycle";

            /// <summary>
            /// Diablo Project : 3 segments 4 Month Performance Cycle for 1 metric from 25 to 150
            /// </summary>
            internal const string DiabloProject = "Diablo Project";

            /// <summary>
            /// Performance Vest II : 8 segments (4 per 2 metrics): 25% per segment, A(50): 10 - 9999; B(50):10- 200
            /// </summary>
            internal const string PerformanceVest2 = "Performance Vest II";

            /// <summary>
            /// Quarterly Corporal Punishments : 
            /// </summary>
            internal const string Quarterly = "Quarterly Corporal Punishments";
        }

        internal static class PerformanceCycleMetric
        {
            /// <summary>
            /// Automation Goal : 1 Month Performance Cycle for 1 metric from 10 to 9999
            /// </summary>
            internal const string OneMonthCycle = "Automation";

            /// <summary>
            /// Diablo Project : 3 segments 4 Month Performance Cycle for 1 metric from 25 to 150
            /// </summary>
            internal const string DiabloProject = "Diablo";

            /// <summary>
            /// Performance Vest II : 8 segments (4 per 2 metrics): Metric A
            /// </summary>
            internal const string PerformanceVest2A = "Metric A";
            /// <summary>
            /// Performance Vest II : 8 segments (4 per 2 metrics): Metric B
            /// </summary>
            internal const string PerformanceVest2B = "Metric B";

            /// <summary>
            /// Quarterly Corporal Punishments: Whippings metric
            /// </summary>
            internal const string QuarterlyWhippings = "Whippings";
            /// <summary>
            /// Quarterly Corporal Punishments: Beatings metric
            /// </summary>
            internal const string QuarterlyBeatings = "Beatings";
        }

        internal static class PerformanceCycleId
        {
            /// <summary>
            /// 1 Month Performance Cycle for 1 metric from 10 to 9999
            /// </summary>
            internal const int OneMonthCycle = 111536;
            internal const int OneYearCycle = 329496;
        }

        internal static class GrantPackageCode
        {
            internal const string Officers = "Officers";
        }

        internal static class ExerciseTaxTreatment
        {
            internal const string Form1099 = "Form 1099";
        }

        internal static class GrantLabel
        {
            /// <summary>
            /// Highly Compensated Employee
            /// </summary>
            internal const string HceLabel = "HCE";
            internal const string RankAndFileLabel = "Rank and File";
        }

        internal static class Country
        {
            internal const string Angola = "Angola";
            internal const string Albania = "Albania";
            internal const string UnitedStates = "United States";
            internal const string Germany = "Germany";
        }

        internal static class CountryCode
        {
            internal const string Angola = "AGO";
            internal const string Albania = "ALB";
            internal const string UnitedStates = "USA";
            internal const string Germany = "DEU";
        }

        internal static class State
        {
            internal const string Alabama = "Alabama";
            internal const string California = "California";
            internal const string Colorado = "Colorado";
            internal const string Maine = "Maine";
            internal const string NorthDakota = "North Dakota";
            internal const string Utah = "Utah";
            internal const string Wyoming = "Wyoming";
        }

        internal static class StateCode
        {
            internal const string Alabama = "AL";
            internal const string California = "CA";
            internal const string Colorado = "CO";
            internal const string Maine = "ME";
            internal const string NorthDakota = "ND";
            internal const string Utah = "UT";
            internal const string Wyoming = "WY";
        }

        internal static class Broker
        {
            internal const string BofAMerrillLynchTheEnsignGroup = "B of A Merrill Lynch - The Ensign Group";
            internal const string MerrillLynchTheFeldWeinsteinGroup = "Merrill Lynch - The Feld Weinstein Group";
            internal const string Baml = "BAML";
            internal const string SanFranciscoAdvisors = "San Francisco Advisors";
        }

        internal static class TaxItem
        {
            internal const string Federal = "Federal";
            internal const string Medicare = "Medicare";
        }

        internal static class ExperienceGroup
        {
            internal const string Good = "Good";
        }

        internal static class CorporateTaxEntity
        {
            internal const string NorthEast = "NorthEast";
        }

        // ==============================================================================================================================

        [Obsolete]
        internal const string MarketBased = "Market based";                       // PERFORMANCE TREATMENT TYPE

        [Obsolete]
        internal const string PerformanceBased = "Performance based";             // PERFORMANCE TREATMENT TYPE
    }
}
