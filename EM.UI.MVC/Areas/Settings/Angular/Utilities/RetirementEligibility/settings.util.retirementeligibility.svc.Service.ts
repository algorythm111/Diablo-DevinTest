namespace settings.utilities {
    export class RetirementEligibilityService {
        public static readonly $inject = [
            "retirementEligibilityGatewaySvc"
        ];
        categories: string[];
        participantAttributes: IParticipantAttributes[];

        constructor(private retirementEligibilityGatewaySvc: RetirementEligibilityGatewayService) {
            //TODO: Dummy Data only to test GUI will replace once API ready
            this.categories = ['Department', 'Alternate Email'];
            this.participantAttributes = [{ category: 'Department', values: ['USA', 'UK'] },
            { category: 'Alternate Email', values: ['abc@test.com'] }];
        }

        //TODO: Dummy Data only to test GUI will replace once API ready
        public getCategoryValues(category) {
            if (category === "Department")
                return ['USA', 'UK', "INDIA"];
            else
                return ['xyz@test.com', 'abc@test.com', 'test@test.com']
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

        public updateRule(rule) {
            let updateRulePromise = this.retirementEligibilityGatewaySvc.updateRule(rule);
            return updateRulePromise;
        }

        public deleteRule(ruleId) {
            var deleteRulePromise = this.retirementEligibilityGatewaySvc.deleteRule(ruleId);
            return deleteRulePromise;
        }
    }

    angular.module('settings.util').service('retirementEligibilitySvc', RetirementEligibilityService);
}
//(function () {
//    'use strict';

//    angular.module('settings.util').service('retirementEligibilitySvc', retirementEligibilitySvcFunction);

//    retirementEligibilitySvcFunction.$inject = ["retirementEligibilityGatewaySvc"];
//    function retirementEligibilitySvcFunction(retirementEligibilityGatewaySvc) {
//        let me = this;
//        me.isInitialized = { intialized: false };

//        //TODO: Dummy Data only to test GUI will replace once API ready
//        me.categories = ['Department', 'Alternate Email'];
//        me.participantAttributes = [{ category: 'Department', values: ['USA', 'UK'] },
//        { category: 'Alternate Email', values: ['abc@test.com'] }];
//        me.getCategoryValues = function (category) {
//            if (category === "Department")
//                return ['USA', 'UK', "INDIA"];
//            else
//                return ['xyz@test.com', 'abc@test.com', 'test@test.com']
//        }

//        me.getRules = function () {
//            let getRulesPromise = retirementEligibilityGatewaySvc.getRules();
//            return getRulesPromise;
//        }
//        me.getRuleDetails = function (ruleId) {
//            let getRuleDetailsPromise = retirementEligibilityGatewaySvc.getRule(ruleId);
//            return getRuleDetailsPromise;
//        }

//        me.createRule = function (rule) {
//            let createRuleGatewaySvcPromise = retirementEligibilityGatewaySvc.createRule(rule);
//            return createRuleGatewaySvcPromise;
//        }

//        me.updateRule = function (rule) {
//            let updateRulePromise = retirementEligibilityGatewaySvc.updateRule(rule);
//            return updateRulePromise;
//        }

//    }

//})();