namespace settings.utilities.usergroups {
    @Component('settings.util',
        {
            selector: 'settingsUtilitiesUserGroups',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.html',
            bindings: {}
        })
    @Inject('$state')
    export class SettingsUtilitiesUserGroups {
        constructor(private $state: ng.ui.IStateService) {
            this.$state.go('UserGroups.List');
        }
    }
}