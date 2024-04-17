namespace settings.restrictions {
    export class RestrictionService {

        static readonly $inject = [
            'restrictionGatewaySvc'
        ];

        constructor(
            private restrictionGateaySvc: RestrictionGateway
        ) { }
    }

    (function () {
        angular.module('settings.restrictions')
            .service('restrictionSvc', RestrictionService);
    })();
}