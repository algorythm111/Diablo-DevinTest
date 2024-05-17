"use strict";
var admin;
(function (admin) {
    var fileManager;
    (function (fileManager) {
        (function () {
            var UploadFileConfirmation = /** @class */ (function () {
                function UploadFileConfirmation($localStorage, $uibModalInstance) {
                    this.$localStorage = $localStorage;
                    this.$uibModalInstance = $uibModalInstance;
                    this.companyName = this.$localStorage.userProfileLocal.companyName;
                    this.warningToggle = false;
                }
                UploadFileConfirmation.prototype.continue = function () {
                    if (this.warningToggle) {
                        this.$localStorage["hideUploadFileWarning"] = this.warningToggle;
                    }
                    this.$uibModalInstance.close();
                };
                UploadFileConfirmation.$inject = [
                    '$localStorage',
                    '$uibModalInstance'
                ];
                return UploadFileConfirmation;
            }());
            angular.module('admin.fileManager')
                .controller('uploadFileConfirmation', UploadFileConfirmation);
        })();
    })(fileManager = admin.fileManager || (admin.fileManager = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.fileManager.ctrl.uploadFileConfirmation.js.map