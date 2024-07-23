namespace settings.restrictions {
    export class ReportRestrictionService {
        static readonly $inject = [
            'reportRestrictionGatewaySvc'
        ];
        constructor(
            private reportRestrictionGatewaySvc: ReportRestrictionGateway
        ) { }
        public getReportRestrictions() {
            return this.reportRestrictionGatewaySvc.getReportRestrictions();
        }
        public saveReportRestriction(reportRestrictionName) {
            return this.reportRestrictionGatewaySvc.saveReportRestriction(reportRestrictionName);
        }
        public saveReportRestrictionMembers(restrictionMembers, restrictionId) {
            return this.reportRestrictionGatewaySvc.saveReportRestrictionMembers(restrictionMembers, restrictionId);
        }
        public updateReportRestriction(restriction) {
            return this.reportRestrictionGatewaySvc.updateReportRestriction(restriction);
        }
        public getRestrictionMembers(restrictionId) {
            return this.reportRestrictionGatewaySvc.getRestrictionMembers(restrictionId);
        }
        public deleteReportRestrictions(reportRestrictionIds) {
            return this.reportRestrictionGatewaySvc.deleteReportRestrictions(reportRestrictionIds);
        }
    }
    (function () {
        angular.module('settings.restrictions')
            .service('reportRestrictionSvc', ReportRestrictionService);
    })();
}