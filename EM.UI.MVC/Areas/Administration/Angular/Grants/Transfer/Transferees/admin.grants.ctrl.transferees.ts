namespace admin.grants {
    class AdminGrantTransfereeController {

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
            .controller('adminGrantTransfereeController', AdminGrantTransfereeController);
    })();
}