namespace settings.restrictions {
    export class RestrictionsController {

        isTabLoading: boolean = false;

        public static readonly $inject = [
            'restrictionSvc',
            '$localStorage'
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private $localStorage: LocalStorageService
        ) { }


        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        get accessibleMenus() {
            return this.localStorage['accessibleMenus'];
        }

    }

    (function () {
        angular.module('settings.restrictions')
            .controller('restrictionsController', RestrictionsController);

    })();
}