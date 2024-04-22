namespace settings.restrictions {
    export class RestrictionService {

        isLoading: boolean = false;

        static readonly $inject = [
            'restrictionGatewaySvc'
        ];

        constructor(
            private restrictionGatewaySvc: RestrictionGateway
        ) { }

    }

    (function () {
        angular.module('settings.restrictions')
            .service('restrictionSvc', RestrictionService);
    })();
}