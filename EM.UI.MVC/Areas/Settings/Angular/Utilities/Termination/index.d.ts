interface ITerminationRule {
    id: number;
    plans: LookupValue[];
    qualifications: Qualification[];
    terminationReason: LookupValue;
    awardTypes: string[];
    terminationAction: string;
}

interface ITerminationRuleOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
}

type DateBeginWithType = 'JanFirstOfGrantYear' | 'GrantDate' | 'LastVestDate' | 'VestStartDate';
type DateEndWithType = 'IndividualVest' | 'LastVestDate' | 'LastDayOfYearPrior';
type FractionRoundingType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F' | 'G' | 'H';
type MinimumRequiredServicePeriodUnit = 'Days' | 'Months' | 'Years';
type ProrationFractionDateType = 'Exact' | 'FirstDate' | 'LastDate';
type ProrationRatio = 'Constant' | 'Linear';
type ProrationRoundingMethod = 'Down' | 'Standard 5/4' | 'Up';
type TranchesToProrateType = 'CurrentUnvested' | 'Grant' | 'Unvested';
type VestingOnProratedSharesType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F';

interface ProrationNumerator {
    endDateType: ProrationFractionDateType;
    rounding: FractionRoundingType;
    startDate: DateBeginWithType;
    startDateType: ProrationFractionDateType;
}

interface ProrationDenominator extends ProrationNumerator {
    endDate: DateEndWithType;
}

interface ProrationSettings {
    id?: number;
    creditForPartialMonths: boolean;
    creditForMonthOfServiceDay?: number;
    constantProrationOf?: number;
    denominator: ProrationDenominator;
    includeEndDateInProrationPeriod: boolean;
    minimumRequiredServicePeriod?: number;
    minimumRequiredServicePeriodType?: MinimumRequiredServicePeriodUnit;
    monthsConstant?: number;
    numerator: ProrationNumerator;
    ratio: ProrationRatio;
    roundingMethod: ProrationRoundingMethod;
    roundingPrecision: number;
    terminationDatePlusMonths?: number;
    tranchesToProrate: TranchesToProrateType;
    useEstimatedPerformanceRule: boolean;
    useHistoricalPeriods: boolean;
    useMinimumRequiredServicePeriod: boolean;
    usePerformancePeriod: boolean;
    vestingOnProratedShares: VestingOnProratedSharesType;
}

interface Qualification {
    criterias?: Criteria[];
    terminationAction: string;
    expression?: string;
}

interface Criteria {
    operator?: string;
    valueNumber?: number;
    valueText?: string;
    typeRange?: string;
    fromDate?: Date | string;
    toDate?: Date | string;
    selectedItem?: string | number;
    logic?: string;
}
