namespace settings.utilities.usergroups {
    import ISaveResult = util.interfaces.ISaveResult;

    export class SettingsUtilitiesUserGroupsService implements ISettingsUtilitiesUserGroupsService {

        constructor(private gatewaySvc: ISettingsUtilitiesUserGroupsGateway) { }

        getEquityHolderGroups = (): ng.IHttpPromise<IEquityHolderGroupDto[]> => {
            const p = this.gatewaySvc.getEquityHolderGroups();
            return p;
        }

        getEquityHolderGroup = (equityHolderGroupId: number): ng.IHttpPromise<IEquityHolderGroupDto> => {
            const p = this.gatewaySvc.getEquityHolderGroup(equityHolderGroupId);
            return p;
        }

        deleteEquityHolderGroup = (equityHolderGroupId: number): ng.IHttpPromise<ISaveResult> => {
            const p = this.gatewaySvc.deleteEquityHolderGroup(equityHolderGroupId);
            return p;
        }

    }
    angular.module('settings.util').service('settingsUtilitiesUserGroupsService', ['settingsUtilitiesUserGroupsGatewayService', SettingsUtilitiesUserGroupsService]);
}