namespace settings.bulkAccountingUpdate {
    export class BulkAccountingGateway {
        private readonly bulkAccountingUrl: string = '/em/api/BulkAccountingUpdate';

        static readonly $inject = [
            "gatewaySvc",
            "$q"
        ];

        constructor(
            private readonly gatewaySvc: GatewayService,
            private readonly $q: IQService
        ) {
        }

        public getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll) {
            const grantListResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + "/GrantList", {
                pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
                asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
            });
            return grantListResource.query().$promise;

        }

        getExperienceGroup() {
            const experienceGroupResource = this.gatewaySvc.createResource(this.bulkAccountingUrl + '/ExperienceGroupList');
            return experienceGroupResource.query().$promise;
        }

        public getExpenseOverrides(grantIds) {
            const data = {
                awardIds: grantIds.awardIds,
                optionIds: grantIds.optionIds
            };
            const expenseOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/ExpenseOverridesList');
            return expenseOverrideResource.save(data).$promise;
        }

        public getCancellationExpenseTreatmentPromise(grantIds) {
            const data = {
                awardIds: grantIds.awardIds,
                optionIds: grantIds.optionIds
            };
            const cancellationExpenseTreatmentPromiseResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/CancellationExpenseTreatmentList');
            return cancellationExpenseTreatmentPromiseResource.save(data).$promise;
        }

        public getForfeitureRateOverridePromise(grantIds) {
            const data = {
                awardIds: grantIds.awardIds,
                optionIds: grantIds.optionIds
            };
            const forfeitureRateOverridePromiseResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/forfeitureRateOverrideList');
            return forfeitureRateOverridePromiseResource.save(data).$promise;
        }

        public getServicePeriodOverrides(grantIds) {
            const data = {
                awardIds: grantIds.awardIds,
                optionIds: grantIds.optionIds
            };
            const servicePeriodOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/ServicePeriodOverridesList');
            return servicePeriodOverrideResource.save(data).$promise;
        }

        public getFairValueOverrides(grantIds) {
            const data = {
                awardIds: grantIds.awardIds,
                optionIds: grantIds.optionIds
            };
            const fairValueOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/FairValueOverrideList');
            return fairValueOverrideResource.save(data).$promise;
        }

        public addFairValueOverrides(fairValueOverrides) {
            const fairValueOverrideResource = this.gatewaySvc.createResource(this.bulkAccountingUrl + '/FairValueOverrideAdd');
            return fairValueOverrideResource.set(fairValueOverrides).$promise;
        }

        public updateFairValueOverrides(fairValueOverrides) {
            const fairValueOverrideUpdateResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/FairValueOverrideUpdate');
            return fairValueOverrideUpdateResource.update(fairValueOverrides).$promise;
        }

        public createServicePeriodOverrides(servicePeriodOverrides) {
            const servicePeriodOverrideResource = this.gatewaySvc.createResource(this.bulkAccountingUrl + '/ServicePeriodOverrides');
            return servicePeriodOverrideResource.set(servicePeriodOverrides).$promise;
        }
        public updateServicePeriodOverrides(servicePeriodOverrides) {
            const updateServicePeriodOverridesResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/UpdateServicePeriodOverrides');
            return updateServicePeriodOverridesResource.update(servicePeriodOverrides).$promise;
        }

        public createForfeitureRateOverrides(forfeitureRateOverrides) {
            const forfeitureRateOverrideResource = this.gatewaySvc.createResource(this.bulkAccountingUrl + '/ForfeitureRateOverrides');
            return forfeitureRateOverrideResource.set(forfeitureRateOverrides).$promise;
        }

        public updateForfeitureRateOverrides(forfeitureRateOverrides) {
            const forfeitureRateOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/UpdateForfeitureRateOverrides');
            return forfeitureRateOverrideResource.update(forfeitureRateOverrides).$promise;
        }

        public deleteServicePeriodOverridesPromise(servicePeriodOverridesToDelete) {
            const deleteServicePeriodOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/ServicePeriodOverridesDelete');
            return deleteServicePeriodOverrideResource.save(servicePeriodOverridesToDelete).$promise;
        }

        public deleteFairValueOverrides(fairValueOverridesToDelete) {
            const deleteFairValueOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/FairValueOverridesDelete');
            return deleteFairValueOverrideResource.save(fairValueOverridesToDelete).$promise;
        }

        public deleteForfeitureRateOverridesPromise(forfeitureRateOverridesToDelete) {
            const deleteForfeitureRateOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/ForfeitureRateOverridesDelete');
            return deleteForfeitureRateOverrideResource.save(forfeitureRateOverridesToDelete).$promise;
        }

        public loadParticipantAttributes() {
            const loadParticipantAttributesPromise = this.gatewaySvc.createResource(this.bulkAccountingUrl + '/LoadParticipantAttribute');
            return loadParticipantAttributesPromise.query().$promise;
        }
        public getCategoryNames() {
            const getCategoryNamePromise = this.gatewaySvc.createResource('/EM/api/EquityHolderAttribute/names');
            return getCategoryNamePromise.query().$promise;
        }
        public getGrantAttributeCategoryNames() {
            const getGrantAttributeCategoryNamePromise = this.gatewaySvc.createResource('/EM/api/GrantAttribute/grantattributenames');
            return getGrantAttributeCategoryNamePromise.query().$promise;
        }
        public getSelectedCategoryValues(categoryid) {
            const getSelectedCategorValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/EquityHolderAttributeMapping/:id/participantValues', { id: categoryid }, true);
            return getSelectedCategorValuesPromise.query({ id: categoryid }).$promise;
        }
        public getSelectedGrantAttributeCategoryValues(categoryid) {
            const getSelectedGrantAttributeCategorValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/GrantAttribute/:id/grantAttributeValues', { id: categoryid }, true);
            return getSelectedGrantAttributeCategorValuesPromise.query({ id: categoryid }).$promise;
        }

        public getGrantInfo(grantIds) {
            const data = {
                awardIds: grantIds.awardIds,
                optionIds: grantIds.optionIds
            };
            const grantInfoResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/GrantInfoList');
            return grantInfoResource.save(data).$promise;
        }
        public createExpensePeriodOverrides(expensePeriodOverrides) {
            const createExpenseOverrideResource = this.gatewaySvc.createResource(this.bulkAccountingUrl + '/ExpenseOverrides');
            return createExpenseOverrideResource.set(expensePeriodOverrides).$promise;
        }
        public updateExpensePeriodOverrides(updateexpensePeriodOverrides) {
            const updateExpenseOverrideResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/ExpenseOverrides');
            return updateExpenseOverrideResource.update(updateexpensePeriodOverrides).$promise;
        }
        public deleteExpenseOverrides(expenseOrerridesToDelete) {
            const deleteExpenseOverridesResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/ExpenseOverridesDelete');
            return deleteExpenseOverridesResource.save(expenseOrerridesToDelete).$promise;
        }
        public UpdateGrantInfo(grantIds) {
            const updateBulkAccountingGrantInfoResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/GrantInfo');
            return updateBulkAccountingGrantInfoResource.update(grantIds).$promise;
        }
        public UpdateCancellationExpenseTreatment(grantIds) {
            const updateBulkAccountingCancellationExpenseTreatmentResource = this.gatewaySvc.createResourceWithParams(this.bulkAccountingUrl + '/CancellationExpenseTreatment');
            return updateBulkAccountingCancellationExpenseTreatmentResource.update(grantIds).$promise;
        }

        propToArray(data) {
            return this.gatewaySvc.propToArray(data);
        }
    }
    angular.module('settings.bulkAccountingUpdate')
        .service('bulkAccountingGateway', BulkAccountingGateway);
}
