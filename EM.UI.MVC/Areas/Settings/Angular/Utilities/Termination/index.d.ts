interface ITerminationRule {
    id: number;
    plans: LookupValue[];
    terminationReason: { id: number, value: string };
    awardTypes: string[];
    action: { id: number, value: string };
}

interface ITerminationRuleOptions {
    plans: LookupValue[];
    terminationReasons: LookupValue[];
}