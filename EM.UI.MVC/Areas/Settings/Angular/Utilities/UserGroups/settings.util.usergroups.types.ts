namespace settings.utilities.usergroups {
    import IEquityHolderDto = company.dtos.IEquityHolderDto;
    import ISaveResult = util.interfaces.ISaveResult;
    import ISort = uic.types.ISort;

    export interface ISettingsUtilitiesUserGroupListScope extends ng.IScope {}

    export interface ISettingsUtilitiesUserGroupsService {
        getEquityHolderGroups: () => ng.IHttpPromise<IEquityHolderGroupDto[]>;
        getEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<IEquityHolderGroupDto>;
        deleteEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<ISaveResult>;
        getParticipantList: (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort) => ng.IHttpPromise<IEquityHolderDto[]>;
    }

    export interface ISettingsUtilitiesUserGroupsGateway {
        getEquityHolderGroups: () => ng.IHttpPromise<IEquityHolderGroupDto[]>;
        getEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<IEquityHolderGroupDto>;
        deleteEquityHolderGroup: (equityHolderGroupId: number) => ng.IPromise<ISaveResult>;
        getParticipantList: (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort) => ng.IHttpPromise<IEquityHolderDto[]>;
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
        groupMembers: IEquityHolderGroupMemberDto[];
    }

    export interface IUserGroupDetailsParams extends ng.ui.IStateParamsService {
        id: string;
    }

    export const Component = (moduleOrName: string | ng.IModule, options: any): Function => (controller: Function) => {
        const module = typeof moduleOrName === 'string' ? angular.module(moduleOrName) : moduleOrName;
        const component = angular.extend(options, { controller: controller }) as ng.IComponentOptions;
        module.component(options.selector, component);
    }

    //export function Component(moduleOrName: string | ng.IModule, selector: string, options: {
    //    controllerAs?: string,
    //    template?: string,
    //    templateUrl?: string
    //}) {
    //    return (controller: Function) => {
    //        var module = typeof moduleOrName === "string" ? angular.module(moduleOrName) : moduleOrName;
    //        module.component(selector, angular.extend(options, { controller: controller }));
    //    }
    //}

    export const Inject = (...injections: string[]): Function => (target: Function) => {
        target.$inject = injections;
        return target;
    };
}