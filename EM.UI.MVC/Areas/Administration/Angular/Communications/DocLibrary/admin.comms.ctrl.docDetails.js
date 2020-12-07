"use strict";
var __spreadArrays = (this && this.__spreadArrays) || function () {
    for (var s = 0, i = 0, il = arguments.length; i < il; i++) s += arguments[i].length;
    for (var r = Array(s), k = 0, i = 0; i < il; i++)
        for (var a = arguments[i], j = 0, jl = a.length; j < jl; j++, k++)
            r[k] = a[j];
    return r;
};
var administration;
(function (administration) {
    var communications;
    (function (communications) {
        var documentLibrary;
        (function (documentLibrary) {
            var DocumentLibraryController = /** @class */ (function () {
                function DocumentLibraryController(commsMainSvc, docLibSvc, $state, uiAlertsService, documentId, filterifyObjService, profileState, $confirm, $timeout, $filter, $localStorage, $q, participantGatewaySvc, gatewaySvc, $scope) {
                    var _this = this;
                    this.commsMainSvc = commsMainSvc;
                    this.docLibSvc = docLibSvc;
                    this.$state = $state;
                    this.uiAlertsService = uiAlertsService;
                    this.documentId = documentId;
                    this.filterifyObjService = filterifyObjService;
                    this.profileState = profileState;
                    this.$confirm = $confirm;
                    this.$timeout = $timeout;
                    this.$filter = $filter;
                    this.$localStorage = $localStorage;
                    this.$q = $q;
                    this.participantGatewaySvc = participantGatewaySvc;
                    this.gatewaySvc = gatewaySvc;
                    this.$scope = $scope;
                    this.isLoadingGrid = { active: true };
                    this.selectedItems = [];
                    this.npSelectedItems = [];
                    this.participantColumnDefs = [
                        {
                            field: nameof("displayName"),
                            displayName: "NAME",
                            visible: true,
                            minWidth: 200,
                            type: "text",
                            name: "NAME"
                        },
                        {
                            field: nameof("equityHolderCode"),
                            displayName: "PARTICIPANT ID",
                            visible: true,
                            type: "number",
                            name: "equityHolderCode"
                        },
                        {
                            field: nameof("firstName"),
                            displayName: "FIRST NAME",
                            visible: true,
                            type: "text",
                            name: "firstName"
                        },
                        {
                            field: nameof("middleName"),
                            displayName: "MIDDLE NAME",
                            visible: true,
                            type: "text",
                            name: "middleName"
                        },
                        {
                            field: nameof("lastName"),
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
                    this.documentActionList = [
                        {
                            displayName: 'SAVE',
                            action: function () { return _this.saveForm(); },
                            disabled: false,
                            safeForReadOnly: false
                        },
                        {
                            displayName: 'SAVE AND EXIT',
                            action: function () { return _this.savenExitForm(); },
                            disabled: false,
                            safeForReadOnly: false
                        },
                        {
                            displayName: 'CANCEL',
                            action: function () { return _this.cancelForm(); },
                            disabled: false,
                            safeForReadOnly: false
                        }
                    ];
                    this.npColumnDefs = [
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
                    this.participantActionList = [
                        {
                            displayName: "Add Selected",
                            action: function () { return _this.addSelectedEquityholders(); },
                            disabled: false,
                            safeForReadOnly: false
                        }
                    ];
                    this.npActionList = [
                        {
                            displayName: "Add Selected",
                            action: function () { return _this.addSelectedNonParticipants(); },
                            disabled: false,
                            safeForReadOnly: false
                        }
                    ];
                    this.mashValues = function (pptOption) {
                        var items = _this.gatewaySvc.propToArray(pptOption);
                        return items.map(function (item) { return item.value; });
                    };
                    this.updateSearchOptionSelectionText = function () {
                        _this.searchComplete = false;
                        switch (_this.searchOptionSelection) {
                            case 1:
                                _this.nps.searchOptionSelectionText = "Participant";
                                break;
                            case 2:
                                _this.nps.searchOptionSelectionText = "Grant";
                                break;
                            case 3:
                                _this.nps.searchOptionSelectionText = "Award";
                                break;
                            case 4:
                                _this.nps.searchOptionSelectionText = "Exercise";
                                break;
                            case 5:
                                _this.nps.searchOptionSelectionText = "Securities";
                                break;
                            case 6:
                                _this.nps.searchOptionSelectionText = "Security Issue Certificate";
                                break;
                            default:
                                _this.nps.searchOptionSelectionText = "";
                                break;
                        }
                        if (_this.nps.searchOptionSelection == 5) {
                            _this.search();
                        }
                    };
                    this.showDocument = function () {
                        var promise = _this.docLibSvc.showDocument(_this.documentId);
                        return promise;
                    };
                    this.cancelForm = function () {
                        _this.$state.go("DocumentLibrary");
                    };
                    this.saveForm = function () {
                        _this.saveDoc(false);
                    };
                    this.savenExitForm = function () {
                        _this.saveDoc(true);
                    };
                    this.saveDoc = function (exitAfterSave) {
                        _this.uiAlertsService.clearAndSaving();
                        if (_this.documentId == 0 && (_this.docLibSvc.document.file === null || _this.docLibSvc.document.file === undefined)) {
                            _this.uiAlertsService.clearAndError(null, "No file selected, please select a file through the File Upload button.");
                        }
                        else {
                            if (!_this.docLibSvc.document.publicFlag)
                                _this.updateDocumentWithNonSearchLinks();
                            var promise = _this.docLibSvc.updateDocument(_this.documentId);
                            promise.then(function (response) {
                                if (response.successful) {
                                    _this.uiAlertsService.clearAndSuccess("Document");
                                    if (_this.documentId == 0) {
                                        _this.docLibSvc.isPostSave = true;
                                        _this.$state.go(_this.$state.current, { id: response.createdIds[0], isPostSave: true }, { reload: true });
                                    }
                                    else {
                                        _this.commsMainSvc.isInitialized.initialized = false;
                                        var getDocumentPromise = _this.docLibSvc.getDocumentDetails(_this.documentId);
                                        getDocumentPromise.finally(function () {
                                            _this.commsMainSvc.isInitialized.initialized = true;
                                        });
                                    }
                                    if (exitAfterSave !== undefined && exitAfterSave == true) {
                                        _this.$state.go("DocumentLibrary");
                                    }
                                }
                                else {
                                    _this.uiAlertsService.clearAndError(null, response.errors[0]);
                                }
                            });
                            promise.catch(function (err) {
                                _this.uiAlertsService.clearAlerts();
                                _this.uiAlertsService.createErrorAlert("Error while saving.  The maximum filesize is 100MB.");
                            });
                        }
                    };
                    this.updateDocumentWithNonSearchLinks = function () {
                        //Clear existing links from the document object
                        _this.docLibSvc.document.links = _this.$filter('filter')(_this.docLibSvc.document.links, { type: '!plan' });
                        _this.docLibSvc.document.links = _this.$filter('filter')(_this.docLibSvc.document.links, { type: '!grantpackagecode' });
                        _this.docLibSvc.document.links = _this.$filter('filter')(_this.docLibSvc.document.links, { type: '!grantpackage' });
                        _this.docLibSvc.document.links = _this.$filter('filter')(_this.docLibSvc.document.links, { type: '!exercisepackagecode' });
                        _this.docLibSvc.document.links = _this.$filter('filter')(_this.docLibSvc.document.links, { type: '!exercisepackage' });
                        if (_this.docLibSvc.document.grantPackageCode !== undefined && _this.docLibSvc.document.grantPackageCode !== 0) {
                            _this.docLibSvc.document.links.push({
                                type: "grantpackagecode",
                                name: "",
                                description: "",
                                id: _this.docLibSvc.document.grantPackageCode,
                                isValid: false
                            });
                        }
                        if (_this.docLibSvc.document.exercisePackageCode !== undefined && _this.docLibSvc.document.exercisePackageCode !== 0) {
                            _this.docLibSvc.document.links.push({
                                type: "exercisepackagecode",
                                name: "",
                                description: "",
                                id: _this.docLibSvc.document.exercisePackageCode,
                                isValid: false
                            });
                        }
                        if (_this.docLibSvc.document.plans !== undefined && _this.docLibSvc.document.plans.selectedFilterItems.length > 0) {
                            _.each(_this.docLibSvc.document.plans.selectedFilterItems, function (item) {
                                _this.docLibSvc.document.links.push({
                                    type: "plan",
                                    name: "",
                                    description: "",
                                    id: item.id * 1,
                                    isValid: false
                                });
                            });
                        }
                    };
                    this.addSelected = function (id, objList) {
                        var type = _this.getTypeForId(id);
                        _.each(objList, function (item) {
                            var link = {
                                type: type,
                                name: id == 1 ? item.displayName + "(" + item.equityHolderCode + ")" : item.displayValue,
                                description: id == 1 ? item.displayName + "(" + item.equityHolderCode + ")" : item.id,
                                id: item.id,
                                isValid: false
                            };
                            _this.docLibSvc.document.links.push(link);
                        });
                        _this.uiAlertsService.addNew("success", null, type.capitalize() + "(s) added successfully.");
                        window.scrollTo(0, 0);
                    };
                    this.clearLinks = function (linkType) {
                        if (_this.safeForReadOnly) {
                            _this.docLibSvc.document.links =
                                _.filter(_this.docLibSvc.document.links, function (item) { return item.type !== linkType; });
                        }
                    };
                    this.deleteLink = function (linkType, id) {
                        if (_this.safeForReadOnly) {
                            var index = 0;
                            _.every(_this.docLibSvc.document.links, function (link) {
                                if (link.id == id && link.type == linkType) {
                                    _this.docLibSvc.document.links.splice(index, 1);
                                    return false;
                                }
                                index++;
                                return true;
                            });
                        }
                    };
                    this.setCallingDataPagerFn = function (directiveFn) {
                        _this.callingDataPagerDirFn = directiveFn;
                    };
                    this.search = function () {
                        _this.uiAlertsService.clearAlerts();
                        var promise = null;
                        if (_this.searchOptionSelection === 1) {
                            _this.$timeout(function () {
                                _this.participantDataPager = _this.getParticipantsDataPager();
                                _this.callingDataPagerDirFn();
                            });
                        }
                        else {
                            promise = _this.npDataPager(100, 1);
                            promise.then(function () {
                                _this.searchComplete = true;
                            });
                        }
                    };
                    this.makeGenerallyAvailable = function () {
                        if (_this.docLibSvc.document.publicFlag == false || _this.docLibSvc.document.links.length === 0)
                            return;
                        _this.docLibSvc.document.publicFlag = false;
                        _this.$confirm({ text: "By making the document generally available it will remove all the current link selections. Continue?" }, { size: "sm" })
                            .then(function () {
                            _this.docLibSvc.document.publicFlag = true;
                            // remove all links from document
                            _this.docLibSvc.document.links = [];
                            _this.docLibSvc.document.grantPackageCode = undefined;
                            _this.docLibSvc.document.exercisePackageCode = undefined;
                            _this.docLibSvc.document.plans.selectedFilterItems = [];
                        });
                    };
                    this.getParticipantsDataPager = function () {
                        return function (pageSize, pageNum, theDate, filters, sort) {
                            var deferredValue = _this.$q.defer();
                            if (angular.isUndefined(theDate)) {
                                if (angular.isUndefined(_this.asOfDate)) {
                                    theDate = new Date();
                                }
                                else {
                                    theDate = _this.asOfDate;
                                }
                            }
                            var filterifiedObj = _this.filterifyObjService.filterify(_this.pss);
                            for (var attrname in filters) {
                                filterifiedObj[attrname] = filters[attrname];
                            }
                            var promise = _this.docLibSvc.searchParticipants(pageSize, pageNum, theDate, JSON.stringify(filterifiedObj), sort);
                            promise.then(function (result) { return deferredValue.resolve(result); });
                            return deferredValue.promise;
                        };
                    };
                    this.addSelectedEquityholders = function () {
                        return _this.addSelected(1, _this.selectedItems);
                    };
                    this.npDataPager = function (pageSize, pageNum, theDate) {
                        if (theDate === void 0) { theDate = null; }
                        var selection = _this.nps.searchOptionSelectionText.replace(/ /g, "").toLowerCase();
                        if (selection === "securityissuecertificate")
                            selection = "securityissues";
                        else if (selection !== "securities")
                            selection += "s";
                        var promise = _this.docLibSvc.runSearch(selection, _this.nps.searchText);
                        return promise;
                    };
                    // transforms the list page data after it has been received by the list page directive
                    this.dataTransformer = function (origData) {
                        var newData = __spreadArrays(origData);
                        return newData;
                    };
                    this.addSelectedNonParticipants = function () {
                        return _this.addSelected(_this.searchOptionSelection, _this.npSelectedItems);
                    };
                    this.uiAlertsService.clearAlerts();
                    this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
                    this.restrictedDocAvailable = this.isRestrictedDocAvailable();
                    this.commsMainSvc.isInitialized.initialized = false;
                    this.searchOptionSelection = null;
                    this.pss = null;
                    this.nps = {
                        searchOptionSelectionText: null,
                        searchOptionSelection: null,
                        searchText: ""
                    };
                    this.searchOptions = {
                        1: "Participants",
                        2: "Grants",
                        3: "Awards",
                        4: "Exercises",
                        5: "Securities",
                        6: "Security Issues"
                    };
                    this.docLibSvc.initializeDocument(this.documentId).then(function () { return _this.commsMainSvc.isInitialized.initialized = true; });
                    if (docLibSvc.isPostSave) {
                        docLibSvc.isPostSave = false;
                        this.uiAlertsService.clearAndSuccess("Document");
                    }
                    if (this.docLibSvc.document.mergeTypeDocument)
                        this.allowedTypes = ["htm", "html", "doc", "docx"];
                    else
                        this.allowedTypes = ["htm", "html", "doc", "docx", "pdf"];
                    this.searchComplete = false;
                    this.participantSpinner = {
                        active: false
                    };
                    this.participantDataPager = this.getParticipantsDataPager();
                    var defer = this.$q.defer();
                    var pptOptionsPromise = this.participantGatewaySvc.getOptions();
                    pptOptionsPromise.then(function (result) {
                        var filterOptionsObj = [
                            {
                                id: 'equityHolderCompanyInfo.terminationType',
                                value: _this.mashValues(result.terminationTypes)
                            },
                            {
                                id: 'equityHolderCompanyInfo.relationship',
                                value: ['Employee', 'Non-Employee']
                            },
                            {
                                id: 'equityHolderCompanyInfo.title',
                                value: _this.mashValues(result.titles)
                            },
                            {
                                id: 'equityHolderCompanyInfo.department',
                                value: _this.mashValues(result.departments)
                            },
                            {
                                id: 'equityHolderCompanyInfo.branch',
                                value: _this.mashValues(result.branches)
                            },
                            {
                                id: 'equityHolderCompanyInfo.section',
                                value: _this.mashValues(result.sections)
                            },
                            {
                                id: 'equityHolderCompanyInfo.subsidiary',
                                value: _this.mashValues(result.subsidiaries)
                            },
                            {
                                id: 'equityHolderCompanyInfo.experienceGroup',
                                value: _this.mashValues(result.experienceGroups)
                            }
                        ];
                        defer.resolve(filterOptionsObj);
                    });
                    this.serverFilters = defer.promise;
                    this.isLoadingGrid.active = false;
                    this.$scope.$on("filtersChanged", function () {
                        _this.isLoadingGrid.active = false;
                        _this.participantDataPager = _this.getParticipantsDataPager();
                        $timeout(function () { return _this.isLoadingGrid.active = true; });
                    });
                }
                DocumentLibraryController.prototype.isRestrictedDocAvailable = function () {
                    return this.profileState.hasBoxApiKey && (this.profileState.participantPortalChoice == 2);
                };
                DocumentLibraryController.prototype.getTypeForId = function (id) {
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
                };
                DocumentLibraryController.$inject = [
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
                    "participantGatewaySvc",
                    "gatewaySvc",
                    "$scope"
                ];
                return DocumentLibraryController;
            }());
            (function () {
                "use strict";
                angular.module("admin.comms")
                    .controller("docDetailCtrl", DocumentLibraryController);
            })();
        })(documentLibrary = communications.documentLibrary || (communications.documentLibrary = {}));
    })(communications = administration.communications || (administration.communications = {}));
})(administration || (administration = {}));
//# sourceMappingURL=admin.comms.ctrl.docDetails.js.map