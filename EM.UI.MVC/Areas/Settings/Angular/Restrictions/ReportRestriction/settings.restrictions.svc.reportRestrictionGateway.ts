namespace settings.restrictions {
    export class ReportRestrictionGateway {
        static readonly $inject = [
            "$resource",
            "gatewaySvc",
            "$q"
        ];
        constructor(
            private $resource,
            private gatewaySvc: GatewayService,
            private $q: ng.IQService
        ) { }
        public getReportRestrictions() {
            var reportRestrictionsListResource = this.gatewaySvc.createResource('/EM/api/reportrestriction');
            var deferredValue = this.$q.defer();
            var actualPromise = reportRestrictionsListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public saveReportRestrictionMembers(restrictionMembers, restrictionId) {
            const updateReportRestrictionResource = this.gatewaySvc.createResourceWithParams(`/EM/api/reportrestriction/updatecategories`, { restrictionId });
            return updateReportRestrictionResource.update(restrictionMembers).$promise;
        }

        public saveReportRestriction(reportRestrictionName) {
            const createReportRestrictionResource = this.gatewaySvc.createResource(`/EM/api/reportrestriction`);
            return createReportRestrictionResource.set({ restrictionName: reportRestrictionName }).$promise;
        }

        public updateReportRestriction(restriction) {
            const updateReportRestrictionResource = this.gatewaySvc.createResourceWithParams(`/EM/api/reportrestriction`, {});
            return updateReportRestrictionResource.update({ restrictionId: restriction.id, restrictionName: restriction.name }).$promise;
        }

        public getRestrictionMembers(restrictionId) {
            var restrictionMemberListResource = this.gatewaySvc.createResourceWithParams('/EM/api/reportrestriction/getcategories', { restrictionId: restrictionId });
            var deferredValue = this.$q.defer();
            var actualPromise = restrictionMemberListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public deleteReportRestrictions(restrictionIds) {
            const deleteReportRestrictionResource = this.gatewaySvc.createResourceWithParams(`/EM/api/reportrestriction`, { restrictionIds: restrictionIds });
            return deleteReportRestrictionResource.delete().$promise;
        }
    }
    (function () {
        angular.module("settings.restrictions")
            .service("reportRestrictionGatewaySvc", ReportRestrictionGateway);

    })();
}