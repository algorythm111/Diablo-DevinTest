interface ITerminationRule {
    id: number;
    plans: LookupValue[];
    qualifications: Qualification[];
    terminationReason: LookupValue;
    awardTypes: string[];
    action: ITerminationRuleAction;
}

interface ITerminationRuleAction {
    terminationAction: TerminationActionCode;
    gracePeriod?: number;
    gracePeriodUnit?: 'D' | 'M' | 'Y';
    optionExpiration?: number;
    optionExpirationUnit?: 'D' | 'M' | 'Y';
    prorationSettings?: ProrationSettings;
}

interface ITerminationListItem extends Omit<ITerminationRule, 'id' | 'qualifications'> {
    id: number | string;
    qualification?: Qualification;
    terminationReasonText?: string;
    terminationActionText?: string;
}

interface ITerminationRuleDetailsOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
    userCodes: LookupValue[];
    countries: LookupValue[];
    grantCodes: LookupValue[];
}

interface ITerminationRuleOptions extends ITerminationRuleDetailsOptions {
    awardTypes: string[];
    terminationActions: {
        id: string;
        value: string;
    }[];
    criterias: CriteriaSettings[];
}

type TerminationActionCode = 'A' | 'F' | 'C' | 'V' | '7';
type DateBeginWithType = 'JanFirstOfGrantYear' | 'GrantDate' | 'LastVestDate' | 'VestStartDate';
type DateEndWithType = 'IndividualVest' | 'LastVestDate' | 'LastDayOfYearPrior';
type FractionRoundingType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F' | 'G' | 'H';
type MinimumRequiredServicePeriodUnit = 'Days' | 'Months' | 'Years';
type ProrationFractionDateType = 'Exact' | 'FirstDate' | 'LastDate';
type ProrationRatio = 'Constant' | 'Linear';
type TranchesToProrateType = 'Current' | 'FutureUnvested' | 'GrantLevelAll';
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
    terminationDatePlusMonths?: number;
    tranchesToProrate: TranchesToProrateType;
    useEstimatedPerformanceRule: boolean;
    useHistoricalPeriods: boolean;
    usePerformancePeriodFlag: boolean;
    useMinimumRequiredServicePeriod: boolean;
    minimumActiveTimeUnit?: string;
    vestingOnProratedShares: VestingOnProratedSharesType;
}

interface Qualification {
    id?: number;
    criteriaColumns?: CriteriaColumns;
    criterias?: Criteria[];
    action: ITerminationRuleAction;
    expression?: string;
    sortOrder?: number;
}

interface CriteriaSettings {
    id: number;
    key: string;
    value: string;
    type: string;
    qttOptions?: {
        id: string;
        value: string;
    }[];
}

interface Criteria {
    criteria?: CriteriaSettings;
    operator?: string;
    valueNumber?: number;
    valueText?: string;
    typeRange?: string;
    fromDate?: Date | string;
    toDate?: Date | string;
    selectedItem?: {
        id: number | string;
        value: string;
        description: string;
    }
    logic?: string;
}

interface CriteriaColumns {
    participantsAge?: string[];
    timeOfService?: string[];
    quantityOutstandingVested?: string[];
    grantDate?: string[];
    lastVestDate?: string[];
    terminationDate?: string[];
    hireDate?: string[];
    birthDate?: string[];
    performanceStartDate?: string[];
    performanceEndDate?: string[];
    customParticipantField?: string[];
    customGrantField?: string[];
    countryOfResidence?: string[];
    awardsGranted?: string[];
}
