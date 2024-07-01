namespace admin.grants {
    class AdminGrantTransferDetailsController {

        public static $inject = [
        ];

        constructor(
        ) {
            this.init();
        }

        private init() {
        }
    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantTransferDetailsController', AdminGrantTransferDetailsController);
    })();
}