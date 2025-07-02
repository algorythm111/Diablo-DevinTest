interface TerminationRule {
    readonly id: number;
    readonly plans: LookupValue[];
    qualifications: Qualification[];
    terminationReason: LookupValue;
    readonly awardTypes: string[];
    readonly action: TerminationRuleAction;
}

interface TerminationRuleAction {
    terminationAction: ComplexTerminationAction;
    gracePeriod?: number;
    gracePeriodUnit?: CommonDateType;
    optionExpiration?: number;
    optionExpirationUnit?: CommonDateType;
    prorationSettings?: ProrationSettings;
    $$useExpiryDate?: boolean; // UI only, not sent to the server.
    flipTerminationReason?: LookupValue;
}

interface ITerminationListItem {
    readonly id: string;
    readonly plans: LookupValue[];
    readonly awardTypes: string[];
    /** 1-based index, e.g. 1, 2, 3... */
    readonly qualificationNumber?: number;
    readonly terminationReason: LookupValue;
    readonly terminationAction: string;
    readonly flipTerminationReason?: LookupValue;
    readonly conditions: { [K in CriteriaMetadata['criteriaKey']]: string[] };
}

interface ITerminationRuleOptions {
    readonly plans: LookupValue[];
    readonly terminationReasons: LookupValue[];
    readonly countries: LookupValue[];
    readonly equityHolderAttributes: EquityHolderAttributeDefinition[];
    readonly grantAttributes: GrantAttributeDefinition[];
    readonly criteriaMetadata: CriteriaMetadata[];
}

interface AttributeDefinitionBase {
    readonly id: number;
    readonly name: string;
    readonly description: string;
    readonly disable: boolean;
    readonly securityMatrixEnabled: boolean; // not used in term rules
}

interface EquityHolderAttributeDefinition extends AttributeDefinitionBase {
    readonly isTracked: boolean;
}

interface GrantAttributeDefinition extends AttributeDefinitionBase {
    readonly dataTypeId: 1 /* Date */ | 2 /* Number */ | 3 /* Text */;
    readonly listValue: boolean;
    readonly listOfValues: { value: string; }[];
}

interface IStaticTerminationRuleOptions {
    readonly awardTypes: string[];
    readonly terminationActions: { id: ComplexTerminationAction; value: string; }[];
    readonly periodicUnits: { id: CommonDateType; value: string; }[];
}

type ComplexTerminationAction = 'A' | 'F' | 'C' | 'V' | '7';
type DateBeginWithType = 'JanFirstOfGrantYear' | 'GrantDate' | 'LastVestDate' | 'VestStartDate';
type DateEndWithType = 'IndividualVest' | 'LastVestDate' | 'LastDayOfYearPrior';
type FractionRoundingType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F' | 'G' | 'H';
type ProrationFractionDateType = 'Exact' | 'FirstDate' | 'LastDate';
type ProrationRatio = 'Constant' | 'Linear';
type TranchesToProrateType = 'Current' | 'FutureUnvested' | 'GrantLevelAll';
type VestingOnProratedSharesType = 'A' | 'V';

type CriteriaDataType = 'number' | 'dateDiff' | 'dateRange' | 'participant' | 'grant' | 'country';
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
    readonly conditions: QualificationCondition[];
    readonly action: TerminationRuleAction;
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
    $$grantAttribute?: GrantAttributeDefinition; // UI only, not sent to the server.
    funcArguments?: CriteriaMetadata[];
}

interface CriteriaMetadata {
    readonly criteriaKey: string;
    readonly displayValue?: string;
    readonly dataType?: CriteriaDataType;
}

interface IFilterComparisonOperator {
    /**
     * Renders comparison operator symbols (<, <=, >=, >) as user-friendly text for display.
     * Unmatched inputs are returned as is.
     * @param input The operator symbol.
     */
    (input: string): string;
}
