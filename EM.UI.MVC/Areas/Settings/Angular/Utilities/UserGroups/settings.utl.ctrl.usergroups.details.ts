namespace settings.utilities.usergroups {
    import ICallbackAction = uic.types.ICallbackAction;
    import IListPageViewModel = uic.types.IListPageViewModel;
    import IEquityHolderDto = company.dtos.IEquityHolderDto;
    import ISort = uic.types.ISort;
    import IParticipantService = admin.participants.IParticipantService;

    type ListViewProps = 'datapager' | 'columndefs' | 'selectedrows' | 'spinnerstatus';


    export class SettingsUtilitiesUserGroupsDetail {

        pageName: string;
        equityHolderGroupId: number;
        isNewUserGroup: boolean;
        actionList: ICallbackAction[];
        userGroup: IEquityHolderGroupDto;
        listName: string;
        participantListView: Pick<IListPageViewModel<IEquityHolderDto>, ListViewProps>;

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
            this.equityHolderGroupId = Number(this.$stateParams.id);
            this.isNewUserGroup = this.equityHolderGroupId === 0;
            this.listName = "Participants Selection";

            this.actionList = [
                { displayName: "Save", action: this.saveChanges, disabled: false, safeForReadOnly: false },
                { displayName: "Save & Exit", action: this.saveChangesAndExit, disabled: false, safeForReadOnly: false },
                { displayName: "Exit Without Saving", action: this.exitWithoutSaving, disabled: false }
            ];

            if (this.equityHolderGroupId > 0) {
                this.userGroupSvc.getEquityHolderGroup(this.equityHolderGroupId).then(result => {
                    this.userGroup = result;
                    this.mainUtilitiesSvc.isInitialized.intialized = true;
                });
            }

            this.participantListView = {
                columndefs: [
                    // visible columns
                    { displayName: 'NAME', field: nameof<IEquityHolderDto>('displayName'), visible: true },
                    { displayName: 'PARTICIPANT ID', field: nameof<IEquityHolderDto>('equityHolderCode'), visible: true, }
                    /*{ field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, name: 'NAME' },
                    { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, name: 'equityHolderCode' },
                    { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.relationship' },
                    { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.status' },
                    { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.department' },
                    { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.hireDate' },
                    { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.branch' },
                    { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.section' },
                    { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.experienceGroup' },*/

                    // hidden first columns
                    /*{ field: 'firstName', displayName: 'FIRST NAME', visible: false, name: 'firstName' },
                    { field: 'middleName', displayName: 'MIDDLE NAME', visible: false, name: 'middleName' },
                    { field: 'lastName', displayName: 'LAST NAME', visible: false, name: 'lastName' },
                    { field: 'ownerName', displayName: 'OWNER NAME', visible: false, name: 'ownerName' },
                    { field: 'nickName', displayName: 'NICK NAME', visible: false, name: 'nickName' },
                    { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false, name: 'emailAddress' },
                    { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false, name: 'referenceField' },
                    { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'dateOfBirth' },
                    { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'retirementEligibilityDate' },
                    { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false, name: 'transferAgentAccountNumber' },
                    { field: 'comments', displayName: 'COMMENTS', visible: false, name: 'comments' },
                    { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false, name: 'equityHolderInfo.securityHolderGroup' },
                    { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, name: 'equityHolderInfo.securityHolderCategory' },
                    { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', visible: false, name: 'equityHolderInfo.annualSalary' },
                    { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, name: 'equityHolderInfo.compensationSource' },
                    { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, name: 'equityHolderInfo.citizenship' },
                    { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, name: 'equityHolderInfo.exerciseTaxTreatment' },
                    { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, name: 'equityHolderInfo.expatriateTaxStatus' },
                    { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, name: 'equityHolderInfo.homeCountry' },
                    { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, name: 'equityHolderInfo.hostCountry' },
                    { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, name: 'equityHolderCompanyInfo.title' },
                    { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.subsidiary' },
                    { field: 'equityHolderCompanyInfo.taxEntityCode', displayName: 'TAX ENTITY CODE', visible: false, name: 'equityHolderCompanyInfo.taxEntityCode' },
                    { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.terminationDate' },
                    { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.terminationType' },
                    { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isBlackoutInsider' },
                    { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isSection16Insider' },
                    { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOfficer' },
                    { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isNamedExecutive' },
                    { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOver10PercentOwner' },
                    { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isDirector' },
                    { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.suspendAwardVestUponTerm' },
                    { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false, name: 'equityHolderCompanyInfo.ownershipPercent' }*/
                ],
                selectedrows: [],
                datapager: this.dataPager.bind(this),
                spinnerstatus: { active: false }
            };

        }

        dataPager = (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort): ng.IHttpPromise<IEquityHolderDto[]> => {
            this.participantListView.spinnerstatus.active = true;
            const promise = this.userGroupSvc.getParticipantList(pageSize, pageNum, asOfDate, filters, sort);
            promise.then(result => {
                debugger;
                console.log(result);
            }).finally(() => {
                this.participantListView.spinnerstatus.active = false;
            });
            return promise;
        }

        saveChanges = (): void => {
            console.log('save changes');
        }

        saveChangesAndExit = (): void => {
            console.log('save & exit changes');
        }

        exitWithoutSaving = (): void => {
            console.log('exit without changes');
        }

       
    }

    const options: ng.IComponentOptions = {} as ng.IComponentOptions;
    options.templateUrl = '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.details.html';
    options.bindings = {};
    options.controller = ['utilitiesMainSvc', 'settingsUtilitiesUserGroupsService', 'uiAlertsService', '$confirm', '$q', '$scope', '$state', '$stateParams', SettingsUtilitiesUserGroupsDetail] as any[];
    
    angular.module('settings.util').component('settingsUtilitiesUserGroupsDetail', options);

}