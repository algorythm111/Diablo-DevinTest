namespace admin.fileManager {
    (() => {
        class UploadFileConfirmation implements ng.IController {
            public companyName: string = this.$localStorage.userProfileLocal.companyName;
            public warningToggle: boolean = false;

            public static readonly $inject = [
                '$localStorage',
                '$uibModalInstance'
            ];

            constructor(
                private readonly $localStorage: UserProfileLocalStorage,
                private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService
            ) {}

            continue() {
                if (this.warningToggle) {
                    this.$localStorage["hideUploadFileWarning"] = this.warningToggle;
                }
                this.$uibModalInstance.close();
            }
        }

        angular.module('admin.fileManager')
            .controller('uploadFileConfirmation', UploadFileConfirmation);
    })();
}