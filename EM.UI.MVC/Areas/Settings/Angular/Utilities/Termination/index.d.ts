interface ITerminationRule {
    id: number;
    plans: LookupValue[];
    terminationReason: LookupValue;
    awardTypes: string[];
    action: { id: number, value: string };
}

interface ITerminationRuleOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
}