namespace settings.utilities {
    class SettingsUtilitiesCustomImportController {
     
        isInitialized = true;
        isModifyLayoutEnabled = true;
        isModifyLayoutChecked = false;
        acceptedTypes = { types: [] };
        fileTypes = [];

        public static readonly $inject = [
            "utilitiesMainSvc"
        ];

        constructor(
            private utilitiesMainService: utilities.MainUtilitiesService
        ) {
            this.init();
        }

        //#region Methods: Public
        public layoutOptionOnClick(checkValue: string) : void{
            if (checkValue === 'newLayout') {
                this.isModifyLayoutEnabled = false;
                this.isModifyLayoutChecked = false;
                this.fileTypes = this.acceptedTypes.types;
            } else {
                this.isModifyLayoutEnabled = true;
                this.fileTypes = []; // TODO : to be implemented later
            }
        }

        public modifyLayoutOnClick(): void {
            this.isModifyLayoutChecked = !this.isModifyLayoutChecked;
        }
        //#endregion

        //#region Methods: Private
        private init() : void{
            this.utilitiesMainService.isInitialized.intialized = true;
            this.acceptedTypes.types = ["xls", "xlsx", "csv", "psv", "txt"];
        }
        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('SettingsUtilitiesCustomImportController', SettingsUtilitiesCustomImportController);
    })();
}