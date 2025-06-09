interface ITerminationRule {
    id: number;
    plans: LookupValue[];
    qualifications: Qualification[];
    terminationReason: LookupValue;
    awardTypes: string[];
    action: ITerminationRuleAction;
}

interface ITerminationRuleAction {
    terminationAction: ComplexTerminationAction;
    gracePeriod?: number;
    gracePeriodUnit?: CommonDateType;
    optionExpiration?: number;
    optionExpirationUnit?: CommonDateType;
    prorationSettings?: ProrationSettings;
    $$useExpiryDate?: boolean;
}

interface ITerminationListItem {
    id: string;
    plans: LookupValue[];
    awardTypes: string[];
    terminationReason: string;
    terminationAction: string;
    qualificationNumber?: number;
    conditions: { [key: string]: string[] };
}

interface ITerminationRuleOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
    countries: LookupValue[];
    equityHolderAttributes: any[];
    grantAttributes: any[];
    criteriaMetadata: CriteriaMetadata[];
}

interface IStaticTerminationRuleOptions {
    awardTypes: string[];
    terminationActions: { id: ComplexTerminationAction; value: string; }[];
    periodicUnits: { id: CommonDateType; value: string; }[];
}

type ComplexTerminationAction = 'A' | 'F' | 'C' | 'V' | '7';
type DateBeginWithType = 'JanFirstOfGrantYear' | 'GrantDate' | 'LastVestDate' | 'VestStartDate';
type DateEndWithType = 'IndividualVest' | 'LastVestDate' | 'LastDayOfYearPrior';
type FractionRoundingType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F' | 'G' | 'H';
type ProrationFractionDateType = 'Exact' | 'FirstDate' | 'LastDate';
type ProrationRatio = 'Constant' | 'Linear';
type TranchesToProrateType = 'Current' | 'FutureUnvested' | 'GrantLevelAll';
type VestingOnProratedSharesType = 'A' | 'V';

type CommonDateType = 'days' | 'months' | 'years'; // 'quarters' not supported by term rules.
type LogicalOperator = 'AND' | 'OR';
type ComparisonOperator = '<' | '<=' | '>' | '>=' | '=' | '<>' | 'BETWEEN';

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
    roundingRule: settings.plans.RoundingRule;
    roundingBase: number;
    creditForPartialMonths: boolean;
    creditForMonthOfServiceDay?: number;
    constantProrationOf?: number;
    denominator: ProrationDenominator;
    includeEndDateInProrationPeriod: boolean;
    monthsConstant?: number;
    numerator: ProrationNumerator;
    ratio: ProrationRatio;
    terminationDatePlusMonthsFlag: boolean;
    terminationDatePlusMonths?: number;
    tranchesToProrate: TranchesToProrateType;
    usePerformancePeriodFlag: boolean;
    vestingOnProratedShares: VestingOnProratedSharesType;
}

interface Qualification {
    conditions: QualificationCondition[];
    action: ITerminationRuleAction;
}

interface QualificationCondition {
    logic?: LogicalOperator;
    criteria?: CriteriaMetadata;
    operator?: ComparisonOperator;
    dateAValue?: Date;
    dateBValue?: Date;
    numberValue?: number;
    numberValueUnit?: CommonDateType;
    textValue?: string;
    equityHolderAttributeId?: number;
    grantAttributeId?: number;
    funcArguments?: CriteriaMetadata[];
}

interface CriteriaMetadata {
    criteriaKey: string;
    displayValue?: string;
    dataType?: 'number' | 'dateDiff' | 'dateRange' | 'participant' | 'grant' | 'country';
}

interface IFilterComparisonOperator {
    /**
     * Renders comparison operator symbols (<, <=, >=, >) as user-friendly text for display.
     * Unmatched inputs are returned as is.
     * @param input The operator symbol.
     */
    (input: string): string;
}
