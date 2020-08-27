namespace settings.utilities.usergroups {
    
    export class SettingsUtilitiesUserGroups {

        constructor(
            private mainUtilitiesSvc: IMainUtilitiesService,
            private $state: ng.ui.IStateService) {

            this.$state.go('UserGroups.List');
        }

       
    }

    angular.module('settings.util').component('settingsUtilitiesUserGroups',
        {
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.html',
            bindings: {

            },
            controller: ['utilitiesMainSvc', '$state', SettingsUtilitiesUserGroups]
        });
}