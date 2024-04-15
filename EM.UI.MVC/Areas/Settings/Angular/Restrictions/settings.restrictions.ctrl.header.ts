namespace settings.restrictions {
    class RestrictionsPlanController {

        test: string = "hello";

        public static readonly $inject = [
            "restrictionSvc"
        ];

        constructor(
            private restrictionSvc: RestrictionService
        ) { }

    }

    (function () {
        angular.module('settings.restrictions')
            .controller('restrictionsPlanController', RestrictionsPlanController);

    })();
}