namespace administration.communications.documentLibrary {
    class DocumentLibraryController implements ng.IController {
        public isLoadingGrid = { active: true };
        public selectedItems = <EquityHolder[]>[];
        public npSelectedItems = <EquityHolder[]>[];

        public static readonly $inject: string[] = [
            "commsMainSvc",
            "docLibSvc",
            "$state",
            "uiAlertsService",
            "documentId",
            "filterifyObjService",
            "profileState",
            "$confirm",
            "$timeout",
            "$filter",
            "$localStorage",
            "$q",
            "docLibGatewaySvc",
            "gatewaySvc",
            "$scope"
        ];

        public participantColumnDefs: uiGrid.IColumnDef[] = [
            {
                field: nameof<EquityHolder>("displayName"),
                displayName: "NAME",
                visible: true,
                minWidth: 200,
                type: "text",
                name: "NAME"
            },
            {
                field: nameof<EquityHolder>("equityHolderCode"),
                displayName: "PARTICIPANT ID",
                visible: true,
                type: "number",
                name: "equityHolderCode"
            },
            {
                field: nameof<EquityHolder>("firstName"),
                displayName: "FIRST NAME",
                visible: true,
                type: "text",
                name: "firstName"
            },
            {
                field: nameof<EquityHolder>("middleName"),
                displayName: "MIDDLE NAME",
                visible: true,
                type: "text",
                name: "middleName"
            },
            {
                field: nameof<EquityHolder>("lastName"),
                displayName: "LAST NAME",
                visible: true,
                type: "text",
                name: "lastName"
            },
            {
                field: "equityHolderCompanyInfo.terminationType",
                displayName: "TERMINATION REASON",
                visible: true,
                name: "terminationReason",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.relationship",
                displayName: "RELATIONSHIP WITH COMPANY",
                visible: true,
                name: "relationshipWithCompany",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.title",
                displayName: "TITLE",
                visible: true,
                name: "title",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.department",
                displayName: "DEPARTMENT",
                visible: true,
                name: "department",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.branch",
                displayName: "BRANCH LOCATION",
                visible: true,
                name: "branchLocation",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.section",
                displayName: "SECTION",
                visible: true,
                name: "section",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.subsidiary",
                displayName: "SUBSIDIARY",
                visible: true,
                name: "subsidiary",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.experienceGroup",
                displayName: "EXPERIENCE GROUP",
                visible: true,
                name: "experienceGroup",
                filter: { type: 'select' }
            },
            {
                field: "equityHolderCompanyInfo.hireDate",
                displayName: "HIRE DATE",
                visible: true,
                cellFilter: "date: 'MM/dd/yyyy'",
                cellClass: "grid-align-center",
                filterCellFiltered: true,
                type: "date",
                name: "hireDate"
            },
            {
                field: "equityHolderCompanyInfo.terminationDate",
                displayName: "TERMINATION DATE",
                visible: true,
                cellFilter: "date: 'MM/dd/yyyy'",
                cellClass: "grid-align-center",
                type: "date",
                filterCellFiltered: true,
                name: "terminationDate"
            }
        ];

        public documentActionList: uic.types.ICallbackAction[] = [
            {
                displayName: 'SAVE',
                action: () => this.saveForm(),
                disabled: false,
                safeForReadOnly: false

            },
            {
                displayName: 'SAVE AND EXIT',
                action: () => this.savenExitForm(),
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: 'CANCEL',
                action: () => this.cancelForm(),
                disabled: false,
                safeForReadOnly: false
            }
        ];

        public npColumnDefs: uiGrid.IColumnDef[] = [
            {
                field: "id",
                displayName: "ID",
                visible: true,
                minWidth: 200,
                name: "ID"
            },
            {
                field: "displayValue",
                displayName: "DISPLAY",
                visible: true,
                name: "DISPLAY"
            }
        ];

        public participantActionList: uic.types.ICallbackAction[] = [
            {
                displayName: "Add Selected",
                action: () => this.addSelectedEquityholders(),
                disabled: false,
                safeForReadOnly: false
            }
        ];

        public npActionList: uic.types.ICallbackAction[] = [
            {
                displayName: "Add Selected",
                action: () => this.addSelectedNonParticipants(),
                disabled: false,
                safeForReadOnly: false

            }
        ];

        safeForReadOnly: boolean;
        restrictedDocAvailable: boolean;
        searchOptionSelection: number | null;
        pss: any;
        nps: {
            searchOptionSelectionText: string;
            searchOptionSelection: number | null;
            searchText: string;
            searchTextLabel: string;
        };
        searchOptions: { 1: string; 2: string; 3: string; 4: string; 5: string; 6: string; };
        allowedTypes: string[];
        searchComplete: boolean;
        participantSpinner: { active: boolean; };
        participantDataPager: (pageSize: any, pageNum: any, theDate: any, filters: any, sort: any) => any;
        callingDataPagerDirFn: any;
        asOfDate: any;
        serverFilters: IPromise<unknown>;

        constructor(
            private commsMainSvc: any,
            private docLibSvc: any,
            private $state: ng.ui.IStateService,
            private uiAlertsService: any,
            private documentId: any,
            private filterifyObjService: any,
            private profileState: any,
            private $confirm: IConfirmFactory,
            private $timeout: ng.ITimeoutService,
            private $filter: ng.IFilterService,
            private $localStorage: LocalStorageService,
            private $q: IQService,
            private docLibGatewaySvc: any,
            private gatewaySvc: GatewayService,
            private $scope: ng.IScope) {
            this.uiAlertsService.clearAlerts();

            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
            this.restrictedDocAvailable = this.isRestrictedDocAvailable();
            this.commsMainSvc.isInitialized.initialized = false;
            this.searchOptionSelection = null;

            this.pss = null;
            this.nps = {
                searchOptionSelectionText: null,
                searchOptionSelection: null,
                searchText: "",
                searchTextLabel: ""
            };

            this.searchOptions = {
                1: "Participants",
                2: "Grants",
                3: "Awards",
                4: "Exercises",
                5: "Securities",
                6: "Security Issues"
            };

            this.docLibSvc.initializeDocument(this.documentId).then(() => this.commsMainSvc.isInitialized.initialized = true);

            if (docLibSvc.isPostSave) {
                docLibSvc.isPostSave = false;
                this.uiAlertsService.clearAndSuccess("Document");
            }
            if (this.docLibSvc.document.mergeTypeDocument)
                this.allowedTypes = ["htm", "html", "doc", "docx"];
            else
                this.allowedTypes = ["htm", "html", "doc", "docx", "pdf"];

            this.participantSpinner = {
                active: false
            };

            this.participantDataPager = this.getParticipantsDataPager();

            var defer = this.$q.defer();
            var pptOptionsPromise = this.docLibGatewaySvc.getParticipantFilterOptions();

            pptOptionsPromise.then((result) => {
                var filterOptionsObj = [
                    {
                        id: 'equityHolderCompanyInfo.terminationType',
                        value: this.mashValues(result.terminationTypes)
                    },
                    {
                        id: 'equityHolderCompanyInfo.relationship',
                        value: ['Employee', 'Non-Employee']
                    },
                    {
                        id: 'equityHolderCompanyInfo.title',
                        value: this.mashValues(result.titles)
                    },
                    {
                        id: 'equityHolderCompanyInfo.department',
                        value: this.mashValues(result.departments)
                    },
                    {
                        id: 'equityHolderCompanyInfo.branch',
                        value: this.mashValues(result.branches)
                    },
                    {
                        id: 'equityHolderCompanyInfo.section',
                        value: this.mashValues(result.sections)
                    },
                    {
                        id: 'equityHolderCompanyInfo.subsidiary',
                        value: this.mashValues(result.subsidiaries)
                    },
                    {
                        id: 'equityHolderCompanyInfo.experienceGroup',
                        value: this.mashValues(result.experienceGroups)
                    }
                ];

                defer.resolve(filterOptionsObj);
            });
            this.serverFilters = defer.promise;

            this.isLoadingGrid.active = false;

            this.$scope.$on("filtersChanged",
                () => {
                    this.isLoadingGrid.active = false;
                    this.participantDataPager = this.getParticipantsDataPager();
                    $timeout(() => this.isLoadingGrid.active = true);
                });
        }

        private mashValues = (pptOption) => {
            var items = this.gatewaySvc.propToArray(pptOption);
            return items.map(item => item.value);
        }

        public isRestrictedDocAvailable(): boolean {
            return this.profileState.hasBoxApiKey && (this.profileState.participantPortalChoice == 2);
        }

        public getTypeForId(id: number): string {
            switch (id) {
                case 1:
                    return "equityholder";
                case 2:
                    return "grant";
                case 3:
                    return "rsaward";
                case 4:
                    return "exercise";
                case 5:
                    return "securitytype";
                case 6:
                    return "security";
            }
        }


        public updateSearchOptionSelectionText = () => {
            this.searchComplete = false;
            switch (this.searchOptionSelection) {
                case 1:
                    this.nps.searchOptionSelectionText = "Participant";
                    this.nps.searchTextLabel = "Participant Number(s)";
                    break;
                case 2:
                    this.nps.searchOptionSelectionText = "Grant";
                    this.nps.searchTextLabel = "Grant Number(s)";
                    break;
                case 3:
                    this.nps.searchOptionSelectionText = "Award";
                    this.nps.searchTextLabel = "Award Number(s)";
                    break;
                case 4:
                    this.nps.searchOptionSelectionText = "Exercise";
                    this.nps.searchTextLabel = "Exercise Number(s)";
                    break;
                case 5:
                    this.nps.searchOptionSelectionText = "Securities";
                    this.nps.searchTextLabel = "Securities Name(s)";
                    break;
                case 6:
                    this.nps.searchOptionSelectionText = "Security Issue Certificate";
                    this.nps.searchTextLabel = "Security Issue Certificate Number(s)";
                    break;
                default:
                    this.nps.searchOptionSelectionText = "";
                    break;
            }
            if (this.nps.searchOptionSelection == 5) {
                this.search();
            }
        };

        public showDocument = () => {
            var promise = this.docLibSvc.showDocument(this.documentId);
            return promise;
        };

        public cancelForm = () => {
            this.$state.go("DocumentLibrary");
        };

        public saveForm = () => {
            this.saveDoc(false);
        };

        public savenExitForm = () => {
            this.saveDoc(true);
        };

        private saveDoc = (exitAfterSave: boolean) => {

            this.uiAlertsService.clearAndSaving();


            if (this.documentId == 0 && (this.docLibSvc.document.file === null || this.docLibSvc.document.file === undefined)) {
                this.uiAlertsService.clearAndError(null, "No file selected, please select a file through the File Upload button.");
            }
            else {
                if (!this.docLibSvc.document.publicFlag)
                    this.updateDocumentWithNonSearchLinks();

                var promise = this.docLibSvc.updateDocument(this.documentId);
                promise.then((response) => {
                    if (response.successful) {
                        this.uiAlertsService.clearAndSuccess("Document");
                        if (this.documentId == 0) {
                            this.docLibSvc.isPostSave = true;
                            this.$state.go(this.$state.current, { id: response.createdIds[0], isPostSave: true }, { reload: true });
                        } else {
                            this.commsMainSvc.isInitialized.initialized = false;
                            var getDocumentPromise = this.docLibSvc.getDocumentDetails(this.documentId);
                            getDocumentPromise.finally(() => {
                                this.commsMainSvc.isInitialized.initialized = true;
                            });
                        }
                        if (exitAfterSave !== undefined && exitAfterSave == true) {
                            this.$state.go("DocumentLibrary");
                        }
                    } else {
                        this.uiAlertsService.clearAndError(null, response.errors[0]);
                    }
                });
                promise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert("Error while saving.  The maximum filesize is 100MB.");
                });
            }
        }

        public updateDocumentWithNonSearchLinks = () => {
            //Clear existing links from the document object
            this.docLibSvc.document.links = this.$filter('filter')(this.docLibSvc.document.links, { type: '!plan' });
            this.docLibSvc.document.links = this.$filter('filter')(this.docLibSvc.document.links, { type: '!grantpackagecode' });
            this.docLibSvc.document.links = this.$filter('filter')(this.docLibSvc.document.links, { type: '!grantpackage' });
            this.docLibSvc.document.links = this.$filter('filter')(this.docLibSvc.document.links, { type: '!exercisepackagecode' });
            this.docLibSvc.document.links = this.$filter('filter')(this.docLibSvc.document.links, { type: '!exercisepackage' });

            if (this.docLibSvc.document.grantPackageCode !== undefined && this.docLibSvc.document.grantPackageCode !== 0) {
                this.docLibSvc.document.links.push({
                    type: "grantpackagecode",
                    name: "",
                    description: "",
                    id: this.docLibSvc.document.grantPackageCode,
                    isValid: false
                });
            }
            if (this.docLibSvc.document.exercisePackageCode !== undefined && this.docLibSvc.document.exercisePackageCode !== 0) {
                this.docLibSvc.document.links.push({
                    type: "exercisepackagecode",
                    name: "",
                    description: "",
                    id: this.docLibSvc.document.exercisePackageCode,
                    isValid: false
                });
            }
            if (this.docLibSvc.document.plans !== undefined && this.docLibSvc.document.plans.selectedFilterItems.length > 0) {
                _.each(this.docLibSvc.document.plans.selectedFilterItems, (item: any) => {
                    this.docLibSvc.document.links.push({
                        type: "plan",
                        name: "",
                        description: "",
                        id: item.id * 1,
                        isValid: false
                    });
                });
            }
        }

        public addSelected = (id, objList) => {
            if (objList.length == 0) {
                this.uiAlertsService.addNew('error', undefined, 'select an item from the list.');
                return;
            };
            var type: any = this.getTypeForId(id);

            _.each(objList, (item: any) => {

                if (!this.docLibSvc.document.links.some(el => el.id === item.id)) {

                    var link = {
                        type: type,
                        name: id == 1 ? item.displayName + "(" + item.equityHolderCode + ")" : item.displayValue,
                        description: id == 1 ? item.displayName + "(" + item.equityHolderCode + ")" : item.id,
                        id: item.id,
                        isValid: false
                    };
                    this.docLibSvc.document.links.push(link);
                }
            });

            this.uiAlertsService.addNew("success", null, type.capitalize() + "(s) added successfully.");
            window.scrollTo(0, 0);
        };

        public clearLinks = (linkType) => {
            if (this.safeForReadOnly) {
                this.docLibSvc.document.links =
                    _.filter(this.docLibSvc.document.links, (item: any) => item.type !== linkType);
            }
        };


        public deleteLink = (linkType, id): void => {
            if (this.safeForReadOnly) {
                var index = 0;
                _.every(this.docLibSvc.document.links, (link: any) => {
                    if (link.id == id && link.type == linkType) {
                        this.docLibSvc.document.links.splice(index, 1);
                        return false;
                    }
                    index++;
                    return true;
                });
            }
        };

        public setCallingDataPagerFn = (directiveFn): void => {
            this.callingDataPagerDirFn = directiveFn;
        }
        public search = () => {
            this.searchComplete = false;
            this.uiAlertsService.clearAlerts();
            let promise = null;
            if (this.searchOptionSelection === 1) {
                this.$timeout(() => {
                    this.participantDataPager = this.getParticipantsDataPager();
                    this.callingDataPagerDirFn();
                });
            } else {
                promise = this.npDataPager(100, 1);
                promise.then(() => {
                    this.searchComplete = true;
                })
            }
        };

        public makeGenerallyAvailable = () => {
            if (this.docLibSvc.document.publicFlag == false || this.docLibSvc.document.links.length === 0)
                return;

            this.docLibSvc.document.publicFlag = false;
            this.$confirm({ text: "By making the document generally available it will remove all the current link selections. Continue?" },
                { size: "sm" })
                .then(() => {
                    this.docLibSvc.document.publicFlag = true;
                    // remove all links from document
                    this.docLibSvc.document.links = [];
                    this.docLibSvc.document.grantPackageCode = undefined;
                    this.docLibSvc.document.exercisePackageCode = undefined;
                    this.docLibSvc.document.plans.selectedFilterItems = [];
                });
        }

        public getParticipantsDataPager = () => {
            return (pageSize, pageNum, theDate, filters, sort) => {
                var deferredValue = this.$q.defer();
                if (angular.isUndefined(theDate)) {
                    if (angular.isUndefined(this.asOfDate)) {
                        theDate = new Date();
                    } else {
                        theDate = this.asOfDate;
                    }
                }
                var filterifiedObj = this.filterifyObjService.filterify(this.pss);
                for (var attrname in filters) {
                    filterifiedObj[attrname] = filters[attrname];
                }
                var promise = this.docLibSvc.searchParticipants(pageSize, pageNum, theDate, JSON.stringify(filterifiedObj), sort);
                promise.then((result) => deferredValue.resolve(result));

                return deferredValue.promise;
            }
        }

        public addSelectedEquityholders = () => {
            return this.addSelected(1, this.selectedItems);
        };

        public npDataPager = (pageSize, pageNum, theDate = null) => {
            var selection = this.nps.searchOptionSelectionText.replace(/ /g, "").toLowerCase();
            if (selection === "securityissuecertificate")
                selection = "securityissues";
            else if (selection !== "securities")
                selection += "s";

            var promise = this.docLibSvc.runSearch(selection, this.nps.searchText);

            return promise;
        };

        // transforms the list page data after it has been received by the list page directive
        public dataTransformer = (origData) => {
            let newData = [...origData];
            return newData;
        }

        public addSelectedNonParticipants = () => {
            return this.addSelected(this.searchOptionSelection, this.npSelectedItems);
        };
    }

    (() => {
        "use strict";

        angular.module("admin.comms")
            .controller("docDetailCtrl", DocumentLibraryController);
    })();
}