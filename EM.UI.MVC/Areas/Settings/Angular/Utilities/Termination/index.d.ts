interface ITerminationRule {
    id: number;
    terminationRuleName: string;
    plans: LookupValue[];
    terminationReasons: LookupValue[];
    awardTypes: string[];
    action: { id: number, value: string };
}

interface ITerminationRuleOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
}