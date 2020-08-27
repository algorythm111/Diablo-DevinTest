namespace settings.utilities.usergroups {
    
    export class SettingsUtilitiesUserGroupsDetail {

        pageName: string;
        userId: number;
        isNewUserGroup: boolean;

        constructor(
            private mainUtilitiesSvc: IMainUtilitiesService,
            private userGroupSvc: ISettingsUtilitiesUserGroupsService,
            private uiAlertsService: IUiAlertsService,
            private $confirm: IConfirmFactory,
            private $q: ng.IQService,
            private $scope: ISettingsUtilitiesUserGroupListScope,
            private $state: ng.ui.IStateService,
            private $stateParams: ng.ui.IStateParamsService) {

            this.pageName = 'User Groups';
            this.userId = Number(this.$stateParams.id);
            this.isNewUserGroup = this.userId === 0;


        }

       
    }

    const options: ng.IComponentOptions = {} as ng.IComponentOptions;
    options.templateUrl = '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.details.html';
    options.bindings = {};
    options.controller = ['utilitiesMainSvc', 'settingsUtilitiesUserGroupsService', 'uiAlertsService', '$confirm', '$q', '$scope', '$state', '$stateParams', SettingsUtilitiesUserGroupsDetail] as any[];
    
    angular.module('settings.util').component('settingsUtilitiesUserGroupsDetail', options);

}