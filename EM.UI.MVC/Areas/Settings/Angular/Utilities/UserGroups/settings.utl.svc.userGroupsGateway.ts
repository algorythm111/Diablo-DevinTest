namespace settings.utilities.usergroups {
    import ISaveResult = util.interfaces.ISaveResult;

    export class SettingsUtilitiesUserGroupsGatewayService implements ISettingsUtilitiesUserGroupsGateway {

        constructor(private gatewaySvc: any) { }

        getEquityHolderGroups = (): ng.IHttpPromise<IEquityHolderGroupDto[]> => {
            const apiResource = this.gatewaySvc.createResource('/em/api/equityholder/groups/');
            const getPromise = apiResource.query().$promise;
            return getPromise;
        }

        getEquityHolderGroup = (equityHolderGroupId: number): ng.IHttpPromise<IEquityHolderGroupDto> => {
            const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholder/groups/', { equityHolderGroupId: equityHolderGroupId });
            const getPromise = apiResource.query().$promise;
            return getPromise;
        }

        deleteEquityHolderGroup = (equityHolderGroupId: number): ng.IPromise<ISaveResult> => {
            const res = this.gatewaySvc.createResourceWithParams('/em/api/equityholder/groups/:equityHolderGroupId', { equityHolderGroupId: equityHolderGroupId });
            return res.delete().$promise as ng.IPromise<ISaveResult>;
        }

    }
    angular.module('settings.util').service('settingsUtilitiesUserGroupsGatewayService', ['gatewaySvc', SettingsUtilitiesUserGroupsGatewayService]);
}