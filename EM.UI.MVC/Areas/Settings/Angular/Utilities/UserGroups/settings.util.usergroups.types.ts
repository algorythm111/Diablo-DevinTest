namespace settings.utilities.usergroups {
    import IEquityHolderDto = company.dtos.IEquityHolderDto;
    import ISaveResult = util.interfaces.ISaveResult;
    import ISort = uic.types.ISort;

    export interface ISettingsUtilitiesUserGroupListScope extends ng.IScope {}

    export interface ISettingsUtilitiesUserGroupsService {
        mainUtilitiesSvc: IMainUtilitiesService;
        getEquityHolderGroups: () => ng.IHttpPromise<IEquityHolderGroupDto[]>;
        getEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<IEquityHolderGroupDto>;
        deleteEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<ISaveResult>;
        getParticipantList: (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort) => ng.IHttpPromise<IEquityHolderDto[]>;
        saveEquityHolderGroup: (userGroup: IEquityHolderGroupDto) => ng.IPromise<ISaveResult>;
    }

    export interface ISettingsUtilitiesUserGroupsGateway {
        getEquityHolderGroups: () => ng.IHttpPromise<IEquityHolderGroupDto[]>;
        getEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<IEquityHolderGroupDto>;
        deleteEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<ISaveResult>;
        getParticipantList: (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort) => ng.IHttpPromise<IEquityHolderDto[]>;
        createEquityHolderGroup: (userGroup: IEquityHolderGroupDto) => ng.IPromise<ISaveResult>;
        updateEquityHolderGroup: (userGroup: IEquityHolderGroupDto) => ng.IPromise<ISaveResult>;
    }

    export interface IUserDto {
        id: number;
        firstName: string;
        lastName: string;
        email: string;
        officePhone: string;
        loginId: string;
    }

    export interface IEquityHolderGroupMemberDto {
        equityHolderGroupId: number;
        equityHolderId: number;
        equityHolder: IEquityHolderDto;
    }


    export interface IEquityHolderGroupDto{
        id: number;
        headEquityHolderId: number;
        creationDateTime?: string | Date;
        createdByUserId?: number;
        headEquityHolder: IEquityHolderDto;
        createdBy?: IUserDto;
        lastModDateTime?: string | Date;
        groupMembers: IEquityHolderGroupMemberDto[];
        groupMemberManagementEnabled: boolean;
    }

    export interface IUserGroupDetailsParams extends ng.ui.IStateParamsService {
        id: string;
    }


    export interface ISettingsUtilitiesUserGroupDetailsScope extends ng.IScope {
        userGroupDetailFrom: ng.IFormController;
    }

    export interface IUserGroupDetailsValidationContext {
        userGroupDetailFrom: boolean;
        isValid(): boolean;
    }

}