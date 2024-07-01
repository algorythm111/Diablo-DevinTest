namespace admin.grants {
    class AdminGrantConfirmTransferController {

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
            .controller('adminGrantConfirmTransferController', AdminGrantConfirmTransferController);
    })();
}