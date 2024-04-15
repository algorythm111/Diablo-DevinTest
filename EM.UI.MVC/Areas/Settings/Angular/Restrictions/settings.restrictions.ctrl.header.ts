namespace settings.restrictions {
    class RestrictionsPlanController {

        test: string = "hello";

        constructor() { }

    }

    (function () {
        angular.module('settings.restrictions')
            .controller('restrictionsPlanController', RestrictionsPlanController);

    })();
}