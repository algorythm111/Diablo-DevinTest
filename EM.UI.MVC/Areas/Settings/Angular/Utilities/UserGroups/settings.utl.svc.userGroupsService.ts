namespace settings.utilities.usergroups {
    import ISaveResult = util.interfaces.ISaveResult;
    import IEquityHolderDto = company.dtos.IEquityHolderDto;

    export class SettingsUtilitiesUserGroupsService implements ISettingsUtilitiesUserGroupsService {
        mainUtilitiesSvc: IMainUtilitiesService;

        constructor(mainUtilitiesSvc: IMainUtilitiesService, private gatewaySvc: ISettingsUtilitiesUserGroupsGateway) {
            this.mainUtilitiesSvc = mainUtilitiesSvc;
        }

        getEquityHolderGroups = (): ng.IHttpPromise<IEquityHolderGroupDto[]> => {
            const p = this.gatewaySvc.getEquityHolderGroups();
            return p;
        }

        getEquityHolderGroup = (equityHolderGroupId: number): ng.IPromise<IEquityHolderGroupDto> => {
            const p = this.gatewaySvc.getEquityHolderGroup(equityHolderGroupId);
            return p;
        }

        deleteEquityHolderGroup = (equityHolderGroupId: number): ng.IPromise<ISaveResult> => {
            const p = this.gatewaySvc.deleteEquityHolderGroup(equityHolderGroupId);
            return p;
        }

        getParticipantList = (pageSize: number, pageNum: number, asOfDate: Date, filters, sort: uic.types.ISort): ng.IHttpPromise<IEquityHolderDto[]> => {
            const p = this.gatewaySvc.getParticipantList(pageSize, pageNum, asOfDate, filters, sort);
            return p;
        }

        saveEquityHolderGroup(userGroup: IEquityHolderGroupDto): ng.IPromise<ISaveResult> {
            const p = userGroup.id === 0
                ? this.gatewaySvc.createEquityHolderGroup(userGroup)
                : this.gatewaySvc.updateEquityHolderGroup(userGroup);
            return p;
        }

    }
    angular.module('settings.util').service('settingsUtilitiesUserGroupsService', ['utilitiesMainSvc', 'settingsUtilitiesUserGroupsGatewayService',SettingsUtilitiesUserGroupsService]);
}