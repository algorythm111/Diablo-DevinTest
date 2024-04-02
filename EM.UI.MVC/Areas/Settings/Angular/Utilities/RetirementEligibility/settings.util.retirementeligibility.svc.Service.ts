namespace settings.utilities {
    export class RetirementEligibilityService {
        public static readonly $inject = [
            "retirementEligibilityGatewaySvc"
        ];
        categories: string[];
        participantAttributes: IParticipantAttributes[];

        constructor(private retirementEligibilityGatewaySvc: RetirementEligibilityGatewayService) {
            //TODO: Employee Group - Dummy Data only to test GUI will replace once API ready
            this.categories = ['Department', 'Alternate Email'];
            this.participantAttributes = [{ category: 'Department', values: ['USA', 'UK'] },
            { category: 'Alternate Email', values: ['abc@test.com'] }];
        }

        //TODO: Employee Group -  Dummy Data only to test GUI will replace once API ready
        public getCategoryValues(category) {
            if (category === "Department")
                return ['USA', 'UK', "INDIA"];
            else
                return ['xyz@test.com', 'abc@test.com', 'test@test.com']
        }
        public getGrantTypes() {
            let getGrantTypesPromise = this.retirementEligibilityGatewaySvc.getGrantTypes();
            return getGrantTypesPromise;
        }

        public getRules() {
            let getRulesPromise = this.retirementEligibilityGatewaySvc.getRules();
            return getRulesPromise;
        }
        public getRuleDetails(ruleId) {
            let getRuleDetailsPromise = this.retirementEligibilityGatewaySvc.getRule(ruleId);
            return getRuleDetailsPromise;
        }

        public createRule(rule) {
            let createRuleGatewaySvcPromise = this.retirementEligibilityGatewaySvc.createRule(rule);
            return createRuleGatewaySvcPromise;
        }

        public recalculateRules(rules) {
            let recalculateRuleGatewaySvcPromise = this.retirementEligibilityGatewaySvc.recalculateRules(rules);
            return recalculateRuleGatewaySvcPromise;
        }

        public updateRule(rule) {
            let updateRulePromise = this.retirementEligibilityGatewaySvc.updateRule(rule);
            return updateRulePromise;
        }

        public deleteRule(ruleId) {
            let deleteRulePromise = this.retirementEligibilityGatewaySvc.deleteRule(ruleId);
            return deleteRulePromise;
        }
    }

    angular.module('settings.util').service('retirementEligibilitySvc', RetirementEligibilityService);
}