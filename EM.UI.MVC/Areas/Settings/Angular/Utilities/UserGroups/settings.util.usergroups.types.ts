namespace settings.utilities.usergroups {
    import IEquityHolderDto = company.dtos.IEquityHolderDto;
    import ISaveResult = util.interfaces.ISaveResult;

    export interface ISettingsUtilitiesUserGroupListScope extends ng.IScope {}

    export interface ISettingsUtilitiesUserGroupsService {
        getEquityHolderGroups(): ng.IHttpPromise<IEquityHolderGroupDto[]>;
        getEquityHolderGroup(equityHolderGroupId: number): ng.IHttpPromise<IEquityHolderGroupDto>;
        deleteEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<ISaveResult>;
    }

    export interface ISettingsUtilitiesUserGroupsGateway {
        getEquityHolderGroups(): ng.IHttpPromise<IEquityHolderGroupDto[]>;
        getEquityHolderGroup(equityHolderGroupId: number): ng.IHttpPromise<IEquityHolderGroupDto>;
        deleteEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<ISaveResult>;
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
        creationDateTime: string | Date;
        createdByUserId: number;
        headEquityHolder: IEquityHolderDto;
        createdBy: IUserDto;
        lastModDateTime: string | Date;
    }
}