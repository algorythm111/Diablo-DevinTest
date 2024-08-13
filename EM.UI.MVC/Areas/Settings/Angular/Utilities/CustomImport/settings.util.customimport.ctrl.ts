namespace settings.utilities {
    class SettingsUtilitiesCustomImportController {
     
        isInitialized = true;
        isModifyLayoutEnabled = true;
        isModifyLayoutChecked = false;
        isNewLayout = true;
        acceptedTypes = <string[]>[];
        selectedAction : Action;
        ActionType = Action;
        
        fileTypes = <FileType[]>[];    

        public static readonly $inject = [
            "utilitiesMainSvc"
        ];

        constructor(
            private utilitiesMainService: utilities.MainUtilitiesService
        ) {
            this.init();
        }

        //#region Methods: Public
        public filterFileTypes() {
            if (this.isNewLayout)
                return this.fileTypes.filter(x => x.type === 'custom');
            return this.fileTypes.filter(x => x.type === 'default');
        };

        //#endregion

        //#region Methods: Private
        private init() : void{
            this.utilitiesMainService.isInitialized.intialized = true;
            this.acceptedTypes = ["xls", "xlsx", "csv", "psv", "txt"];
            this.selectedAction = Action.ValidateForError;
            this.fileTypes = [
                {
                    type: "custom",
                    fileName: "custom_file_1",
                },
                {
                    type: "custom",
                    fileName: "custom_file_2",
                },
                {
                    type: "default",
                    fileName: "default_file_1",
                },
                {
                    type: "default",
                    fileName: "default_file_1",
                }];
        }
        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('SettingsUtilitiesCustomImportController', SettingsUtilitiesCustomImportController);
    })();
}