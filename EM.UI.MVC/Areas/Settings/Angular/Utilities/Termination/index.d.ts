interface ITerminationRule {
    id: number;
    terminationRuleName: string;
    plans: LookupValue[];
    terminationReasons: LookupValue[];
    awardTypes: string[];
}

interface ITerminationRuleOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
}