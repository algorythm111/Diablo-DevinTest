namespace settings.utilities.usergroups {
    import ISaveResult = util.interfaces.ISaveResult;
    import IEquityHolderDto = company.dtos.IEquityHolderDto;

    export class SettingsUtilitiesUserGroupsGatewayService implements ISettingsUtilitiesUserGroupsGateway {

        constructor(private gatewaySvc: any) { }

        getEquityHolderGroups = (): ng.IHttpPromise<IEquityHolderGroupDto[]> => {
            const apiResource = this.gatewaySvc.createResource('/em/api/equityholder/groups/');
            const getPromise = apiResource.query().$promise;
            return getPromise;
        }

        getEquityHolderGroup = (equityHolderGroupId: number): ng.IPromise<IEquityHolderGroupDto> => {
            const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholder/groups/:equityHolderGroupId', { equityHolderGroupId: equityHolderGroupId });
            const getPromise = apiResource.query().$promise;
            return getPromise;
        }

        deleteEquityHolderGroup = (equityHolderGroupId: number): ng.IPromise<ISaveResult> => {
            const res = this.gatewaySvc.createResourceWithParams('/em/api/equityholder/groups/:equityHolderGroupId', { equityHolderGroupId: equityHolderGroupId });
            return res.delete().$promise;
        }

        getParticipantList = (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<IEquityHolderDto[]> => {
            const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: asOfDate, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            const getPromise = apiResource.query().$promise;
            return getPromise;
        }

        createEquityHolderGroup(userGroup: IEquityHolderGroupDto): ng.IPromise<ISaveResult> {
            const apiResource = this.gatewaySvc.createResource('/em/api/equityholder/groups/');
            const promise = apiResource.set(userGroup).$promise;
            return promise;
        }

        updateEquityHolderGroup(userGroup: IEquityHolderGroupDto): ng.IPromise<ISaveResult> {
            const apiResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholder/groups/:equityHolderGroupId', { equityHolderGroupId: userGroup.id });
            const promise = apiResource.update(userGroup).$promise;
            return promise;
        }

    }
    angular.module('settings.util').service('settingsUtilitiesUserGroupsGatewayService', ['gatewaySvc', SettingsUtilitiesUserGroupsGatewayService]);
}