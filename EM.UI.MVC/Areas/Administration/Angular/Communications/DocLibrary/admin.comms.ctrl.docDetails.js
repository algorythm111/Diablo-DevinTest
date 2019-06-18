(function() {
    "use strict";

    angular.module("admin.comms").controller("docDetailCtrl", controllerFn);

    controllerFn.$inject = ["commsMainSvc", "docLibSvc", "$element", "$scope", "$state", "deleteService", "uiAlertsService", "$uibModal", "documentId", "filterifyObjService", "profileState", "$confirm", "$localStorage", "$timeout", "$filter"];

    function controllerFn(commsMainSvc, docLibSvc, $element, $scope, $state, deleteService, uiAlertsService, $uibModal, documentId, filterifyObjService, profileState, $confirm, $localStorage, $timeout, $filter) {
        var me = this;
        me.uiAlertsSvc = uiAlertsService;
        me.uiAlertsSvc.clearAlerts();

        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        me.documentId = documentId;
        me.commsMainSvc = commsMainSvc;
        me.docLibSvc = docLibSvc;
        me.filterifySvc = filterifyObjService;
        me.profileState = profileState;

        me.restrictedDocAvailable = restrictedDocAvailable();
        me.commsMainSvc.isInitialized.initialized = false;
        me.searchOptionSelection = null;

        me.filterSecurities = function(item) {
            item === 'security';
        };

        //$scope.filterSecurities = function(item) {

        //};

        //participantSearchSelections
        me.pss = null;
        me.nps = {};
        me.searchOptions = {
            1: "Participants",
            2: "Grants",
            3: "Awards",
            4: "Exercises",
            5: "Securities",
            6: "Security Issues"
        };

        me.documentActionList = [
            {
                displayName: 'SAVE',
                action: saveForm,
                disabled: false,
                safeForReadOnly: false

            },
            {
                displayName: 'SAVE AND EXIT',
                action: savenExitForm,
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: 'CANCEL',
                action: cancelForm,
                disabled: false,
                safeForReadOnly: false
            }
        ];
        function restrictedDocAvailable() {
            return me.profileState.hasBoxApiKey && (me.profileState.participantPortalChoice == 2);
        }

        (function initializeDocument(){
            me.docLibSvc.initializeDocument(me.documentId).then(function(){
                me.commsMainSvc.isInitialized.initialized = true;
            });
            if (docLibSvc.isPostSave) {
                docLibSvc.isPostSave = false;
                me.uiAlertsSvc.clearAndSuccess("Document");
            }
            if (me.docLibSvc.document.mergeTypeDocument)
                me.allowedTypes = ["htm", "html", "doc", "docx"];
            else
                me.allowedTypes = ["htm", "html", "doc", "docx", "pdf"];
        })();

        function getTypeForId(id) {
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

        function getTypeIdForString(str) {
            switch (str) {
                case "equityholder":
                case "participant":
                    return 1;
                case "grant":
                    return 2;
                case "award":
                    return 3;
                case "exercise":
                    return 4;
                case "securitytype":
                    return 5;
                case "security":
                    return 6;
            }
        }

        me.updateSearchOptionSelectionText = function () {
            me.searchComplete = false;
            switch (me.searchOptionSelection) {
                case 1:
                    me.nps.searchOptionSelectionText = "Participant";
                    break;
                case 2:
                    me.nps.searchOptionSelectionText = "Grant";
                    break;
                case 3:
                    me.nps.searchOptionSelectionText = "Award";
                    break;
                case 4:
                    me.nps.searchOptionSelectionText = "Exercise";
                    break;
                case 5:
                    me.nps.searchOptionSelectionText = "Securities";
                    break;
                case 6:
                    me.nps.searchOptionSelectionText = "Security Issue Certificate";
                    break;
                default:
                    me.nps.searchOptionSelectionText = "";
                    break;
            }
            if (me.nps.searchOptionSelection == 5) {
                me.search();
            }
        };

        me.showDocument = function() {
            var promise = me.docLibSvc.showDocument(me.documentId);
            return promise;
        };
        
        function cancelForm() {
            $state.go("DocumentLibrary");
        };

        function saveForm() {
            saveDoc(false);
        };

        function savenExitForm() {
            saveDoc(true);
        };

        function saveDoc(exitAfterSave) {
            
            me.uiAlertsSvc.clearAndSaving();


            if (me.documentId == 0 && (me.docLibSvc.document.file === null || me.docLibSvc.document.file === undefined)) {
                me.uiAlertsSvc.clearAndError(null, "No file selected, please select a file through the File Upload button.");
            }
            else {
                if(!me.docLibSvc.document.publicFlag)
                    updateDocumentWithNonSearchLinks();

                var promise = me.docLibSvc.updateDocument(documentId);
                promise.then(function(response) {
                    if (response.successful) {
                        me.uiAlertsSvc.clearAndSuccess("Document");
                        if (documentId == 0) {
                            docLibSvc.isPostSave = true;
                            $state.go($state.current, { id: response.createdIds[0], isPostSave: true }, { reload: true });
                        } else {
                            me.commsMainSvc.isInitialized.initialized = false;
                            var getDocumentPromise = me.docLibSvc.getDocumentDetails(documentId);
                            getDocumentPromise.finally(function() {
                                me.commsMainSvc.isInitialized.initialized = true;

                            });
                        }
                        if (exitAfterSave !== undefined && exitAfterSave == true) {
                            $state.go("DocumentLibrary");
                        }
                    } else {
                        me.uiAlertsSvc.clearAndError(null, response.errors[0]);
                    }
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert("Error while saving.  The maximum filesize is 100MB.");
                });
            }
        };        

        function updateDocumentWithNonSearchLinks() {
            //var newLinks = [];
            //Clear existing links from the document object
            docLibSvc.document.links = $filter('filter')(docLibSvc.document.links, { type: '!plan' });
            docLibSvc.document.links = $filter('filter')(docLibSvc.document.links, { type: '!grantpackagecode' });
            docLibSvc.document.links = $filter('filter')(docLibSvc.document.links, { type: '!grantpackage' });
            docLibSvc.document.links = $filter('filter')(docLibSvc.document.links, { type: '!exercisepackagecode' });
            docLibSvc.document.links = $filter('filter')(docLibSvc.document.links, { type: '!exercisepackage' });

            if (me.docLibSvc.document.grantPackageCode !== undefined && me.docLibSvc.document.grantPackageCode !== 0) {
                me.docLibSvc.document.links.push({
                    type: "grantpackagecode",
                    name: "",
                    description: "",
                    id: me.docLibSvc.document.grantPackageCode,
                    isValid: false
                });
            }
            if (me.docLibSvc.document.exercisePackageCode !== undefined && me.docLibSvc.document.exercisePackageCode !== 0) {
                me.docLibSvc.document.links.push({
                    type: "exercisepackagecode",
                    name: "",
                    description: "",
                    id: me.docLibSvc.document.exercisePackageCode,
                    isValid: false
                });
            }
            if (me.docLibSvc.document.plans !== undefined && me.docLibSvc.document.plans.selectedFilterItems.length > 0) {
                _.each(me.docLibSvc.document.plans.selectedFilterItems, function (item) {
                    me.docLibSvc.document.links.push({
                        type: "plan",
                        name: "",
                        description: "",
                        id: item.id * 1,
                        isValid: false
                    });
                });
            }
            //me.docLibSvc.document.links = newLinks;
        }

        me.addSelected = function (id, objList) {
            var type = getTypeForId(id);
           
            _.each(objList, function (item) {
                var link = {
                    type: type,
                    name: id == 1 ? item.displayName + "(" + item.equityHolderCode + ")" : item.displayValue,
                    description: id == 1 ? item.displayName + "(" + item.equityHolderCode + ")" : item.id,
                    id: item.id,
                    isValid: false
                };
                me.docLibSvc.document.links.push(link);
            });

            me.uiAlertsSvc.addNew("success", null, type.capitalize() + "(s) added successfully.");
            window.scrollTo(0,0);
        };
        
        me.clearLinks = function (linkType) {
            if (me.safeForReadOnly) {
                me.docLibSvc.document.links = _.filter(me.docLibSvc.document.links, function (item) {
                    return item.type !== linkType;
                });
            }
        };

        me.deleteLink = function (linkType, id) {
            if (me.safeForReadOnly) {
                var index = 0;
                _.every(me.docLibSvc.document.links, function (link) {
                    if (link.id == id && link.type == linkType) {
                        me.docLibSvc.document.links.splice(index, 1);
                        return false;
                    }
                    index++;
                    return true;
                });
            }
        };

        me.setCallingDataPagerFn = function (directiveFn) {
            me.callingDataPagerDirFn = directiveFn;
        }
        me.search = function () {
            me.uiAlertsSvc.clearAlerts();
            var promise = null;
            if (me.searchOptionSelection === 1) {
                $timeout(function () {
                    me.participantDataPager = getParticipantsDataPager();
                    me.callingDataPagerDirFn();
                });
            } else {
                promise = me.npDataPager(100, 1);
                promise.then(function() {
                    me.searchComplete = true;
                })
            }
             
        };

        me.makeGenerallyAvailable = function () {
            
            if (me.docLibSvc.document.publicFlag == false || me.docLibSvc.document.links.length === 0)
                return;

            me.docLibSvc.document.publicFlag = false;
            $confirm({ text: "By making the document generally available it will remove all the current link selections. Continue?" },
                    { size: "sm" })
               .then(function () {
                   me.docLibSvc.document.publicFlag = true;
                   // remove all links from document
                   me.docLibSvc.document.links = [];
                   me.docLibSvc.document.grantPackageCode = undefined;
                   me.docLibSvc.document.exercisePackageCode = undefined;
                   me.docLibSvc.document.plans.selectedFilterItems = [];
               });
        };

        //PARTICIPANT LIST PAGE
        me.searchComplete = false;
        $scope.participantSelectedRows = { rows: [] };
        me.participantSpinner = {
            active: false
        };
        me.participantColumnDefs = [
            { field: "displayName", displayName: "NAME", visible: true, minWidth: 200, name: "NAME" },
            { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true, name: "equityHolderCode" },
            { field: "firstName", displayName: "FIRST NAME", visible: true, name: "firstName" },
            { field: "middleName", displayName: "MIDDLE NAME", visible: true, name: "middleName" },
            { field: "lastName", displayName: "LAST NAME", visible: true, name: "lastName" }
        ];
        
        function getParticipantsDataPager() {
            return function (pageSize, pageNum, theDate, filters) {
                if (angular.isUndefined(theDate)) {
                    if (angular.isUndefined(me.asOfDate)) {
                        theDate = new Date();
                    } else {
                        theDate = me.asOfDate;
                    }
                }
                var filterifiedObj = me.filterifySvc.filterify(me.pss);
                for (var attrname in filters) {
                    filterifiedObj[attrname] = filters[attrname];
                }
                var promise = me.docLibSvc.searchParticipants(pageSize, pageNum, theDate, JSON.stringify(filterifiedObj));

                return promise;
            }
        }
        me.participantDataPager = getParticipantsDataPager();
        me.addSelectedEquityholders = function () {
            return me.addSelected(1, me.participantSelectedRows.rows);
        };

        me.participantActionList = [
              {
                  displayName: "Add Selected",
                  action: me.addSelectedEquityholders,
                  disabled: false,
                  safeForReadOnly: false
              }
        ];
        
        me.npDataPager = function (pageSize, pageNum, theDate) {
            var selection = me.nps.searchOptionSelectionText.replace(/ /g, "").toLowerCase();
            if (selection === "securityissuecertificate")
                selection = "securityissues";
            else if(selection !== "securities")
                selection += "s";

            var promise = me.docLibSvc.runSearch(selection, me.nps.searchText);
                       
            return promise;
        };

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                newData.push(item);
            });
            return newData;
        }

        me.npIsLoadingGrid = false;
        me.npSelectedRows = { rows: [] };
        me.addSelectedNonParticipants = function () {
            return me.addSelected(me.searchOptionSelection, me.npSelectedRows.rows);
        };
        me.npActionList = [
              {
                  displayName: "Add Selected",
                  action: me.addSelectedNonParticipants,
                  disabled: false,
                  safeForReadOnly: false

              }
        ];
        me.npColumnDefs = [
            { field: "id", displayName: "ID", visible: true, minWidth: 200, name: "ID" },
            { field: "displayValue", displayName: "DISPLAY", visible: true, name: "DISPLAY" }
        ];
    }

})();