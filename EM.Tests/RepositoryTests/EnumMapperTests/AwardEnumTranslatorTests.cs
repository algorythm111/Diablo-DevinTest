using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class AwardEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePerformanceAwardTypeToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = 0;
            var result = translator.TranslatePerformanceAwardType(code);
            Assert.Equal(PerformanceAwardType.None, result);

            code = 1;
            result = translator.TranslatePerformanceAwardType(code);
            Assert.Equal(PerformanceAwardType.Multiplier, result);

            code = 2;
            result = translator.TranslatePerformanceAwardType(code);
            Assert.Equal(PerformanceAwardType.Banking, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePerformanceAwardTypeFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = PerformanceAwardType.None;
            var result = translator.TranslatePerformanceAwardType(code);
            Assert.Equal(0, result);

            code = PerformanceAwardType.Multiplier;
            result = translator.TranslatePerformanceAwardType(code);
            Assert.Equal(1, result);

            code = PerformanceAwardType.Banking;
            result = translator.TranslatePerformanceAwardType(code);
            Assert.Equal(2, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantActionStatusToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = 0;
            var result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(GrantActionStatus.Pending, result);

            code = 1;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(GrantActionStatus.Acknowledged, result);

            code = 2;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(GrantActionStatus.Accepted, result);

            code = 3;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(GrantActionStatus.Declined, result);

            code = 4;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(GrantActionStatus.None, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantActionStatusFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = GrantActionStatus.Pending;
            var result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(0, result);

            code = GrantActionStatus.Acknowledged;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(1, result);

            code = GrantActionStatus.Accepted;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(2, result);

            code = GrantActionStatus.Declined;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(3, result);

            code = GrantActionStatus.None;
            result = translator.TranslateGrantActionStatus(code);
            Assert.Equal(4, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateAwardSuspensionTypeToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = 0;
            var result = translator.TranslateAwardSuspensionType(code);
            Assert.Equal(AwardSuspensionType.None, result);

            code = 1;
            result = translator.TranslateAwardSuspensionType(code);
            Assert.Equal(AwardSuspensionType.Termination, result);

            code = 2;
            result = translator.TranslateAwardSuspensionType(code);
            Assert.Equal(AwardSuspensionType.Other, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateAwardSuspensionTypeFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = AwardSuspensionType.None;
            var result = translator.TranslateAwardSuspensionType(code);
            Assert.Equal(0, result);

            code = AwardSuspensionType.Termination;
            result = translator.TranslateAwardSuspensionType(code);
            Assert.Equal(1, result);

            code = AwardSuspensionType.Other;
            result = translator.TranslateAwardSuspensionType(code);
            Assert.Equal(2, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateSpecialInstructionsToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = 0;
            var result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(SpecialInstructions.None, result);

            code = 1;
            result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(SpecialInstructions.Bypass, result);

            code = 2;
            result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(SpecialInstructions.NoReporting, result);

            code = 3;
            result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(SpecialInstructions.SpecialProcess, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateSpecialInstructionsFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = SpecialInstructions.None;
            var result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(0, result);

            code = SpecialInstructions.Bypass;
            result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(1, result);

            code = SpecialInstructions.NoReporting;
            result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(2, result);

            code = SpecialInstructions.SpecialProcess;
            result = translator.TranslateSpecialInstructions(code);
            Assert.Equal(3, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateAwardStatusToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "A";
            var result = translator.TranslateAwardStatus(code);
            Assert.Equal(GrantStatus.Active, result);

            code = "R";
            result = translator.TranslateAwardStatus(code);
            Assert.Equal(GrantStatus.Repriced, result);

            code = "P";
            result = translator.TranslateAwardStatus(code);
            Assert.Equal(GrantStatus.Pending, result);

            code = "C";
            result = translator.TranslateAwardStatus(code);
            Assert.Equal(GrantStatus.Cancelled, result);

            code = "I";
            result = translator.TranslateAwardStatus(code);
            Assert.Equal(GrantStatus.Inactive, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateAwardStatusFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = GrantStatus.Active;
            var result = translator.TranslateAwardStatus(code);
            Assert.Equal("A", result);

            code = GrantStatus.Repriced;
            result = translator.TranslateAwardStatus(code);
            Assert.Equal("R", result);

            code = GrantStatus.Pending;
            result = translator.TranslateAwardStatus(code);
            Assert.Equal("P", result);

            code = GrantStatus.Cancelled;
            result = translator.TranslateAwardStatus(code);
            Assert.Equal("C", result);

            // Inactive is a UI only display item, not something we want to persist to the DB.
            // This test makes sure we throw an exception when trying to translate a GrantStatus.Inactive back to an "I"
            code = GrantStatus.Inactive;
            Assert.Throws<ArgumentException>(() => translator.TranslateAwardStatus(code));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateAccountingMethodWhenEmployeeToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "F";
            var result = translator.TranslateAccountingMethodWhenEmployee(code);
            Assert.Equal(EmployeeAwardAccountingMethod.Fixed, result);

            code = "V";
            result = translator.TranslateAccountingMethodWhenEmployee(code);
            Assert.Equal(EmployeeAwardAccountingMethod.Variable, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateAccountingMethodWhenEmployeeFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = EmployeeAwardAccountingMethod.Fixed;
            var result = translator.TranslateAccountingMethodWhenEmployee(code);
            Assert.Equal("F", result);

            code = EmployeeAwardAccountingMethod.Variable;
            result = translator.TranslateAccountingMethodWhenEmployee(code);
            Assert.Equal("V", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantStatusToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "V";
            var result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Replaced, result);

            code = "R";
            result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Repriced, result);

            code = "P";
            result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Pending, result);

            code = "C";
            result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Cancelled, result);

            code = "A";
            result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Active, result);

            code = "X";
            result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Terminated, result);

            code = "I";
            result = translator.TranslateGrantStatus(code);
            Assert.Equal(GrantStatus.Inactive, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantStatusFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = GrantStatus.Replaced;
            var result = translator.TranslateGrantStatus(code);
            Assert.Equal("V", result);

            code = GrantStatus.Repriced;
            result = translator.TranslateGrantStatus(code);
            Assert.Equal("R", result);

            code = GrantStatus.Pending;
            result = translator.TranslateGrantStatus(code);
            Assert.Equal("P", result);

            code = GrantStatus.Cancelled;
            result = translator.TranslateGrantStatus(code);
            Assert.Equal("C", result);

            code = GrantStatus.Active;
            result = translator.TranslateGrantStatus(code);
            Assert.Equal("A", result);

            code = GrantStatus.Terminated;
            result = translator.TranslateGrantStatus(code);
            Assert.Equal("X", result);

            // Inactive is a UI only display item, not something we want to persist to the DB.
            // This test makes sure we throw an exception when trying to translate a GrantStatus.Inactive back to an "I"
            code = GrantStatus.Inactive;
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantStatus(code));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateISODispositionSourceToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "At Exercise (SDS)";
            var result = translator.TranslateISODispositionSource(code);
            Assert.Equal(DispositionSource.AtExerciseSDS, result);

            code = "At Exercise (WHTC)";
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal(DispositionSource.AtExerciseWHTC, result);

            code = "At Exercise (SDS/WHTC)";
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal(DispositionSource.AtExerciseSDSWHTC, result);

            code = "Sale";
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal(DispositionSource.Sale, result);

            code = "Gift";
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal(DispositionSource.Gift, result);

            code = "Other";
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal(DispositionSource.Other, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateISODispositionSourceFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = DispositionSource.AtExerciseSDS;
            var result = translator.TranslateISODispositionSource(code);
            Assert.Equal("At Exercise (SDS)", result);

            code = DispositionSource.AtExerciseWHTC;
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal("At Exercise (WHTC)", result);

            code = DispositionSource.AtExerciseSDSWHTC;
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal("At Exercise (SDS/WHTC)", result);

            code = DispositionSource.Sale;
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal("Sale", result);

            code = DispositionSource.Gift;
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal("Gift", result);

            code = DispositionSource.Other;
            result = translator.TranslateISODispositionSource(code);
            Assert.Equal("Other", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateVestFrequencyToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "1";
            var result = translator.TranslateVestFrequency(code);
            Assert.Equal(VestFrequency.OnceAtEnd, result);

            code = "P";
            result = translator.TranslateVestFrequency(code);
            Assert.Equal(VestFrequency.Periodically, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateVestFrequencyFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = VestFrequency.OnceAtEnd;
            var result = translator.TranslateVestFrequency(code);
            Assert.Equal("1", result);

            code = VestFrequency.Periodically;
            result = translator.TranslateVestFrequency(code);
            Assert.Equal("P", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateCancellationReasonToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "CANT";
            var result = translator.TranslateCancellationReason(code);
            Assert.Equal(CancellationReason.Termination, result);

            code = "CANP";
            result = translator.TranslateCancellationReason(code);
            Assert.Equal(CancellationReason.Performance, result);

            
            code = "EXP";
            result = translator.TranslateCancellationReason(code);
            Assert.Equal(CancellationReason.Cancellation, result);

            code = "MOD";
            result = translator.TranslateCancellationReason(code);
            Assert.Equal(CancellationReason.Modification, result);

            code = "CANA";
            result = translator.TranslateCancellationReason(code);
            Assert.Equal(CancellationReason.Cancellation, result);

            code = "CANC";
            result = translator.TranslateCancellationReason(code);
            Assert.Equal(CancellationReason.Cancellation, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseTreatmentToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "CANT";
            var result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "CANP";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "EXP";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "MOD";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "CANA";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Equal(ExpenseTreatment.Acceleration, result);

            code = "CANC";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Equal(ExpenseTreatment.Reverse, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseTreatmentToEnumWithCommentsTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "CANT";
            var result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "CANP";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "EXP";
            var comment = "Manual Cancellation";
            result = translator.TranslateExpenseTreatment(code, comment);
            Assert.Null(result);

            code = "EXP";
            comment = "This is system generated expiration";
            result = translator.TranslateExpenseTreatment(code, comment);
            Assert.Equal(ExpenseTreatment.Expiration, result);

            code = "MOD";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Null(result);

            code = "CANA";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Equal(ExpenseTreatment.Acceleration, result);

            code = "CANC";
            result = translator.TranslateExpenseTreatment(code);
            Assert.Equal(ExpenseTreatment.Reverse, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateCancellationReasonFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = CancellationReason.Termination;
            var result = translator.TranslateCancellationReason(code);
            Assert.Equal("CANT", result);

            code = CancellationReason.Performance;
            result = translator.TranslateCancellationReason(code);
            Assert.Equal("CANP", result);

            code = CancellationReason.Expiration;
            result = translator.TranslateCancellationReason(code);
            Assert.Equal("EXP", result);

            code = CancellationReason.Modification;
            result = translator.TranslateCancellationReason(code);
            Assert.Equal("MOD", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateCancellationReasonFromEnumWithExpenseTreatmentTest()
        {
            var translator = new AwardEnumTranslator();

            var code = CancellationReason.Termination;
            ExpenseTreatment? expenseTreatment = null;
            var result = translator.TranslateCancellationReason(code, expenseTreatment);
            Assert.Equal("CANT", result);

            code = CancellationReason.Performance;
            expenseTreatment = null;
            result = translator.TranslateCancellationReason(code, expenseTreatment);
            Assert.Equal("CANP", result);

            code = CancellationReason.Expiration;
            expenseTreatment = null;
            result = translator.TranslateCancellationReason(code, expenseTreatment);
            Assert.Equal("EXP", result);

            code = CancellationReason.Modification;
            expenseTreatment = null;
            result = translator.TranslateCancellationReason(code, expenseTreatment);
            Assert.Equal("MOD", result);

            code = CancellationReason.Cancellation;
            expenseTreatment = ExpenseTreatment.Acceleration;
            result = translator.TranslateCancellationReason(code, expenseTreatment);
            Assert.Equal("CANA", result);

            code = CancellationReason.Cancellation;
            expenseTreatment = ExpenseTreatment.Reverse;
            result = translator.TranslateCancellationReason(code, expenseTreatment);
            Assert.Equal("CANC", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateElectionMethodFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = ElectionMethod.WithholdToCover;
            var result = translator.TranslateElectionMethod(code);
            Assert.Equal("WHTC", result);

            code = ElectionMethod.HoldAll;
            result = translator.TranslateElectionMethod(code);
            Assert.Equal("HA", result);

            code = ElectionMethod.SellAll;
            result = translator.TranslateElectionMethod(code);
            Assert.Equal("SA", result);

            code = ElectionMethod.SellToCover;
            result = translator.TranslateElectionMethod(code);
            Assert.Equal("STC", result);

            code = ElectionMethod.HoldRemaining;
            result = translator.TranslateElectionMethod(code);
            Assert.Equal("HR", result);

            code = ElectionMethod.SellRemaining;
            result = translator.TranslateElectionMethod(code);
            Assert.Equal("SR", result);

            code = ElectionMethod.Undefined;
            result = translator.TranslateElectionMethod(code);
            Assert.Equal("", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateElectionMethodToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = "";
            var result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.Undefined, result);

            code = "SA";
            result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.SellAll, result);

            code = "SR";
            result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.SellRemaining, result);

            code = "HA";
            result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.HoldAll, result);

            code = "HR";
            result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.HoldRemaining, result);

            code = "WHTC";
            result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.WithholdToCover, result);

            code = "STC";
            result = translator.TranslateElectionMethod(code);
            Assert.Equal(ElectionMethod.SellToCover, result);


        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePerfOverrideAcctEffectiveDateTypeToEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = 0;
            var result = translator.TranslatePerfOverrideAcctEffectiveDateType(code);
            Assert.Equal(PerformanceOverrideAcctEffectiveDateType.None, result);

            code = 1;
            result = translator.TranslatePerfOverrideAcctEffectiveDateType(code);
            Assert.Equal(PerformanceOverrideAcctEffectiveDateType.VestingDate, result);

            code = 2;
            result = translator.TranslatePerfOverrideAcctEffectiveDateType(code);
            Assert.Equal(PerformanceOverrideAcctEffectiveDateType.Other, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePerfOverrideAcctEffectiveDateTypeFromEnumTest()
        {
            var translator = new AwardEnumTranslator();

            var code = PerformanceOverrideAcctEffectiveDateType.None;
            var result = translator.TranslatePerfOverrideAcctEffectiveDateType(code);
            Assert.Equal(0, result);

            code = PerformanceOverrideAcctEffectiveDateType.VestingDate;
            result = translator.TranslatePerfOverrideAcctEffectiveDateType(code);
            Assert.Equal(1, result);

            code = PerformanceOverrideAcctEffectiveDateType.Other;
            result = translator.TranslatePerfOverrideAcctEffectiveDateType(code);
            Assert.Equal(2, result);
        }
    }
}
