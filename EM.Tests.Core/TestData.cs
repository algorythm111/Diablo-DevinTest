using System;

namespace EM.Tests.Core
{
    /// <summary>
    /// Entities that exist after Database deploy
    /// </summary>
    public static class TestData
    {
        public static class EquityHolderName
        {
            public const string McLego = "Mclego";
            public const string Calresien = "Calresien";
            public const string Chewbaca = "Chewbaca";
        }

        public static class EquityHolderCode
        {
            /// <summary>
            /// Participant Id = 3737026
            /// </summary>
            public const string Aveers = "Aveers";

            /// <summary>
            /// Participant Id = 3737027
            /// </summary>
            public const string Bmann = "Bmann";

            /// <summary>
            /// Participant Id = 3737031
            /// </summary>
            public const string Cchewbaca = "Cchewbaca";

            /// <summary>
            /// Participant Id = 3737030
            /// </summary>
            public const string Lorgana = "Lorgana";

            /// <summary>
            /// Participant Id = 3737035
            /// </summary>
            public const string Lcalresien = "Lcalresien";

            /// <summary>
            /// Participant Id = 3737029
            /// </summary>
            public const string Lskywalker = "Lskywalker";

            /// <summary>
            /// Participant Id = 3737271
            /// </summary>
            public const string Imashithead = "Imashithead";
        }

        public static class EquityHolderId
        {
            public const int Aveers = 3737026;
            public const int Bmann = 3737027;
            public const int Cchewbaca = 3737031;
            public const int Lorgana = 3737030;
            public const int Lcalresien = 3737035;
            public const int Lskywalker = 3737029;
            public const int Imashithead = 3737271;
            public const int Solo = 3737025;
            public const int Mann = 3737027;
            public const int Mclego = 3737028;
        }

        public static class SecurityName
        {
            public const string AwardShares = "Award Shares";
            public const string OptionShares = "Option Shares";
            public const string ShareTesting = "Share Testing";
        }

        public static class SecurityId
        {
            public const int OptionShares = 67503;
            public const int AwardShares = 67504;
        }

        public static class PlanName
        {
            /// <summary>
            /// Award Plan
            /// </summary>
            public const string AwardPlan = "Award Plan";

            /// <summary>
            /// Option Plan
            /// </summary>
            public const string OptionPlan = "Option Plan";
        }

        public static class PlanId
        {
            /// <summary>
            /// Option Plan ID
            /// </summary>
            public const int OptionPlan = 74993;
        }

        public static class VestingTemplateName
        {
            /// <summary>
            /// Cliff: 1 segment, 1 Day, Periodically (1 tranche)
            /// TODO rename to "1 Day"
            /// </summary>
            public const string Cliff = "Cliff";

            /// <summary>
            /// 50/50 Grant and Add : 1 segment, 2 Days, Periodically (2 tranches)
            /// TODO rename to "Two Day 50%"
            /// </summary>
            public const string And50 = "50/50 Grant and Add";

            /// <summary>
            /// 1 Month : 1 segment, 1 Month, Once at End (1 tranche)
            /// </summary>
            public const string OneMonth = "1 Month";

            /// <summary>
            /// Two Month 50% : 1 segment, 2 Month, Periodically (2 tranches)
            /// </summary>
            public const string TwoMonth50 = "Two Month 50%";

            /// <summary>
            /// 1 Year : 1 segment, 1 Year, Once at end  (1 tranche)
            /// </summary>
            public const string OneYear = "1 Year";

            /// <summary>
            /// Cliff Vesting After 5 : 1 segment, 1 Years, Once At End (1 tranche)
            /// </summary>
            public const string Cliff5Years = "Cliff Vesting After 5";

            /// <summary>
            /// Two Year 50% : 1 segment, 2 Years, Periodically (2 tranches)
            /// </summary>
            public const string TwoYear50 = "Two Year 50%";

            /// <summary>
            /// Four Year 25% : 1 segment, 4 Years, Periodically (4 tranches)
            /// </summary>
            public const string FourYear25 = "Four Year 25%";
        }

        public static class VestingTemplateId
        {
            /// <summary>
            /// Cliff : 1 segment, 1 Day, Periodically (1 tranche)
            /// </summary>
            public const int Cliff = 119613;

            /// <summary>
            /// 50/50 Grant and Add : 1 segment, 2 Days, Periodically (2 tranches)
            /// TODO rename to "Two Day 50%"
            /// </summary>
            public const int TwoDay50 = 119612;

            /// <summary>
            /// 1 Month : 1 segment, 1 Month, Once at End (1 tranche)
            /// </summary>
            public const int OneMonth = 121429;

            /// <summary>
            /// Two Month 50% : 1 segment, 2 Month, Periodically (2 tranches)
            /// </summary>
            public const int TwoMonth50 = 126964;

            /// <summary>
            /// 1 Year : 1 segment, 1 Year, Once at end (1 tranche)
            /// </summary>
            public const int OneYear = 125553;

            /// <summary>
            /// Two Year 50% : 1 segment, 2 Years, Periodically (2 tranches)
            /// </summary>
            public const int TwoYear50 = 126962;

            /// <summary>
            /// Four Year 25% : 1 segment, 4 Years, Periodically (4 tranches)
            /// </summary>
            public const int FourYear25 = 119616;
        }

        public static class PerformanceCycleName
        {
            /// <summary>
            /// Automation Goal : 1 Month Performance Cycle for 1 metric from 10 to 9999
            /// </summary>
            public const string OneMonthCycle = "Automation Goal";

            /// <summary>
            /// One Year Cycle : 1 Year Performance Cycle for 1 metric from 10 to 500
            /// </summary>
            public const string OneYearCycle = "One Year Cycle";

            /// <summary>
            /// Diablo Project : 3 segments 4 Month Performance Cycle for 1 metric from 25 to 150
            /// </summary>
            public const string DiabloProject = "Diablo Project";

            /// <summary>
            /// Performance Vest II : 8 segments (4 per 2 metrics): 25% per segment, A(50): 10 - 9999; B(50):10- 200
            /// </summary>
            public const string PerformanceVest2 = "Performance Vest II";

            /// <summary>
            /// Quarterly Corporal Punishments : 
            /// </summary>
            public const string Quarterly = "Quarterly Corporal Punishments";
        }

        public static class PerformanceCycleMetric
        {
            /// <summary>
            /// Automation Goal : 1 Month Performance Cycle for 1 metric from 10 to 9999
            /// </summary>
            public const string OneMonthCycle = "Automation";

            /// <summary>
            /// Diablo Project : 3 segments 4 Month Performance Cycle for 1 metric from 25 to 150
            /// </summary>
            public const string DiabloProject = "Diablo";

            /// <summary>
            /// Performance Vest II : 8 segments (4 per 2 metrics): Metric A
            /// </summary>
            public const string PerformanceVest2A = "Metric A";
            /// <summary>
            /// Performance Vest II : 8 segments (4 per 2 metrics): Metric B
            /// </summary>
            public const string PerformanceVest2B = "Metric B";

            /// <summary>
            /// Quarterly Corporal Punishments: Whippings metric
            /// </summary>
            public const string QuarterlyWhippings = "Whippings";
            /// <summary>
            /// Quarterly Corporal Punishments: Beatings metric
            /// </summary>
            public const string QuarterlyBeatings = "Beatings";
        }

        public static class PerformanceCycleId
        {
            /// <summary>
            /// 1 Month Performance Cycle for 1 metric from 10 to 9999
            /// </summary>
            public const int OneMonthCycle = 111536;
            public const int OneYearCycle = 329496;
        }

        public static class GrantPackageCode
        {
            public const string Officers = "Officers";
        }

        public static class ExerciseTaxTreatment
        {
            public const string Form1099 = "Form 1099";
        }

        public static class GrantLabel
        {
            /// <summary>
            /// Highly Compensated Employee
            /// </summary>
            public const string HceLabel = "HCE";
            public const string RankAndFileLabel = "Rank and File";
        }

        public static class Country
        {
            public const string Angola = "Angola";
            public const string Albania = "Albania";
            public const string UnitedStates = "United States";
            public const string Germany = "Germany";
        }

        public static class CountryCode
        {
            public const string Angola = "AGO";
            public const string Albania = "ALB";
            public const string UnitedStates = "USA";
            public const string Germany = "DEU";
        }

        public static class State
        {
            public const string Alabama = "Alabama";
            public const string California = "California";
            public const string Colorado = "Colorado";
            public const string Maine = "Maine";
            public const string NorthDakota = "North Dakota";
            public const string Utah = "Utah";
            public const string Wyoming = "Wyoming";
        }

        public static class StateCode
        {
            public const string Alabama = "AL";
            public const string California = "CA";
            public const string Colorado = "CO";
            public const string Maine = "ME";
            public const string NorthDakota = "ND";
            public const string Utah = "UT";
            public const string Wyoming = "WY";
        }

        public static class Broker
        {
            public const string BofAMerrillLynchTheEnsignGroup = "B of A Merrill Lynch - The Ensign Group";
            public const string MerrillLynchTheFeldWeinsteinGroup = "Merrill Lynch - The Feld Weinstein Group";
            public const string Baml = "BAML";
            public const string SanFranciscoAdvisors = "San Francisco Advisors";
        }

        public static class TaxItem
        {
            public const string Federal = "Federal";
            public const string Medicare = "Medicare";
        }

        public static class ExperienceGroup
        {
            public const string Good = "Good";
        }

        public static class CorporateTaxEntity
        {
            public const string NorthEast = "NorthEast";
        }

        public static class Feature
        {
            public const string OnBoarding = "OnBoarding";
            public const string LongShares = "LongShares";
        }

        // ==============================================================================================================================

        [Obsolete]
        public const string MarketBased = "Market based";                       // PERFORMANCE TREATMENT TYPE

        [Obsolete]
        public const string PerformanceBased = "Performance based";             // PERFORMANCE TREATMENT TYPE
    }
}
