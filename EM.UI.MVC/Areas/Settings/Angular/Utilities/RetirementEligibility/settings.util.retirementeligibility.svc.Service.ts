namespace settings.utilities {
    export class RetirementEligibilityService {
        public static readonly $inject = [
            "retirementEligibilityGatewaySvc"
        ];
        categories: ICategoryDetails[];
        participantAttributes: IParticipantAttributes[];
        participantAttributesCopy: IParticipantAttributes[];
        participantAttrPopUpEditMode: boolean;
        isCreatingNew: boolean;
        partAttrJSONPayload: any =[];
        attributesText: string;

        constructor(private retirementEligibilityGatewaySvc: RetirementEligibilityGatewayService) {           
            let categoryNamesPromise = this.getCategoryNames();
            categoryNamesPromise.then(result => {
                this.categories = result.data;
            });
        }

        public formattAttributeToText(attributes: any): string {
            let result = "";
            attributes?.forEach(function (arrayItem) {

                result = `${result} ${arrayItem.participantAttributeName} - `;
                for (let i = 0; i < arrayItem.participantAttributeValues.length; i++) {
                    result = `${result} ${arrayItem.participantAttributeValues[i].participantAttributeValue}`;
                    if (i != arrayItem.participantAttributeValues.length - 1)
                        result = `${result}, `;
                }
                result = `${result} \r\n`;
            });

            return result;
        }
        public setParticipantAttrPopUpMode(data) {
            if (data == 'edit')
                this.participantAttrPopUpEditMode = true;
            else
                this.participantAttrPopUpEditMode = false;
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

        public getCategoryNames() {
            let getCategoryNamesPromise = this.retirementEligibilityGatewaySvc.getCategoryName();
            return getCategoryNamesPromise;
        }

        public getSelectedCategoryValues(categoryid) {
            let getSelectedCategorValuesPromise = this.retirementEligibilityGatewaySvc.getSelectedCategoryValues(categoryid);
            return getSelectedCategorValuesPromise;
        }
    }

    angular.module('settings.util').service('retirementEligibilitySvc', RetirementEligibilityService);
}