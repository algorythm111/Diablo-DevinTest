namespace settings.bulkAccountingUpdate {
    export class BulkUpdateController {

        isTabLoading: boolean = false;

        public static readonly $inject = [
            '$localStorage'
        ];

        constructor(
            private readonly $localStorage: LocalStorageService
        ) { }


        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        get accessibleMenus() {
            return this.localStorage['accessibleMenus'];
        }

    }

    (function () {
        angular.module('settings.bulkAccountingUpdate')
            .controller('bulkUpdateController', BulkUpdateController);

    })();
}