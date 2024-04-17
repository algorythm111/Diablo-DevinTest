namespace settings.restrictions {
    export class RestrictionGateway {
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

    }

    (function () {
        angular.module("settings.restrictions")
            .service("restrictionGatewaySvc", RestrictionGateway);

    })();
}