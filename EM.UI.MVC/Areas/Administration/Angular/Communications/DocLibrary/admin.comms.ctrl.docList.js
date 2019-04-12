(function () {

    "use strict";

    angular.module("admin.comms").controller("docLibraryCtrl", controllerFn);

    controllerFn.$inject = ["commsMainSvc", "docLibSvc", "$scope", "$state", "deleteService", "uiAlertsService", "$uibModal"];

    function controllerFn(commsMainSvc, docLibSvc, $scope, $state, deleteService, uiAlertsService, $uibModal) {
        var me = this;
        uiAlertsService.clearAlerts();
        me.commsMainSvc = commsMainSvc;
        me.docLibSvc = docLibSvc;
        me.commsMainSvc.isInitialized.initialized = false;

        $scope.selectedRows = { rows: [] };
        me.pageName = "Document Library";

        me.documentDetail = function (rowEntity) {
            me.docLibSvc.selectedDoc = {};
            me.commsMainSvc.isInitialized.initialized = false;
            $state.go("DocumentLibrary.Details", { id: rowEntity.id });
        };

        me.newDocument = function () {
            me.docLibSvc.selectedDoc = {};
            me.commsMainSvc.isInitialized.initialized = false;
            $state.go("DocumentLibrary.Details", { id: 0 });
        };
        
        me.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                "Deleting the document cannot be undone. Continue?",
                "sm",
                $scope.selectedRows.rows,
                "documents",
                me,
                me.commsMainSvc.isInitialized.initialized,
                uiAlertsService,
                me.docLibSvc.deleteDocument,
                null,
                function(res) {
                    $scope.selectedRows.rows = [];
                });
        };
        
        me.columnDefs = [
            { field: "documentCode", displayName: "DOCUMENT CODE", visible: true, enableColumnMenu: false },
            { field: "category.category", displayName: "CATEGORY", visible: true, enableColumnMenu: false },
            { field: "documentName", displayName: "DOCUMENT NAME", visible: true, enableColumnMenu: false },
            { field: "fileName", displayName: "FILE NAME", visible: true, enableColumnMenu: false },
            { field: "effectiveDate", displayName: "EFFECTIVE DATE", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: "linkedTo", displayName: "LINKED TO", visible: true, enableColumnMenu: false, maxWidth: 200, cellTemplate: '<div popover-class="comms-doc-linkedTo-popover" class="top-buffer5" uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col) | removeHTMLTags | limitTo: 25 }}<span ng-if="grid.getCellValue(row, col).length > 48">&hellip;</span></div>' }, // html tag is 23 characters, 48 - 23 = 25
            { field: "lastModified", displayName: "LAST MODIFIED", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        var dataPromise = me.docLibSvc.getDocList();
        me.datasourcePromise = dataPromise;
        me.datasourcePromise.then(function (response) {
            me.commsMainSvc.isInitialized.initialized = true;
        });

        me.filterSearch = function () { };
        me.reloadData = function () {
            me.commsMainSvc.isInitialized.initialized = false;
            var dataPromise = me.docLibSvc.getDocList();
            me.datasourcePromise = dataPromise;
            me.datasourcePromise.then(function (response) {
                $scope.selectedRows.rows = [];
                me.commsMainSvc.isInitialized.initialized = true;
            });
        };

        me.dataTransformer = function (origData) {
            var newData = [];

            origData.forEach(function (item) {
                // modify data here
                if (item.effectiveDate) {
                    item.effectiveDate = new Date(item.effectiveDate);
                    item.effectiveDate.setHours(0, 0, 0, 0);
                }

                // construct linkedTo popover
                if (angular.isDefined(item.links)) {
                    var grantPackageStr = "", planStr = "", grantStr = "", partStr = "", exercisepkgStr = "", rsawardStr = "", exerciseStr = "", securityStr = "", securityissuecertificateStr = "", securitycertificateStr = "", securitytypeStr = "",
                        grantPackageLabel = "", planLabel = "", grantLabel = "", partLabel = "", exercisepkgLabel = "", rsawardLabel = "", exerciseLabel = "", securityLabel = "", securityissuecertificateLabel = "", securitycertificateLabel = "", securitytypeLabel = "";
                    var undefinedName = " Unknown ";
                    var lineBreak = "<br />";
                    item.links.forEach(function (link) {
                        if (link.type === "equityholder") {
                            if (link.name) {
                                partStr += link.name + " " + lineBreak;
                            } else {
                                partStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "plan") {
                            if (link.name) {
                                planStr += link.name + " " + lineBreak;
                            } else {
                                planStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "grantpackage") {
                            if (link.name) {
                                grantPackageStr += link.name + " " + lineBreak;
                            } else {
                                grantPackageStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "grant") {
                            if (link.name) {
                                grantStr += link.name + " " + lineBreak;
                            } else {
                                grantStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "exercisepackage") {
                            if (link.name) {
                                exercisepkgStr += link.name + " " + lineBreak;
                            } else {
                                exercisepkgStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "rsaward") {
                            if (link.name) {
                                rsawardStr += link.name + " " + lineBreak;
                            } else {
                                rsawardStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "exercise") {
                            if (link.name) {
                                exerciseStr += link.name + " " + lineBreak;
                            } else {
                                exerciseStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "security") {
                            if (link.name) {
                                securityStr += link.name + " " + lineBreak;
                            } else {
                                securityStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "securityissuecertificate") {
                            if (link.name) {
                                securityissuecertificateStr += link.name + " " + lineBreak;
                            } else {
                                securityissuecertificateStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "securitycertificate") {
                            if (link.name) {
                                securitycertificateStr += link.name + " " + lineBreak;
                            } else {
                                securitycertificateStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        } else if (link.type === "securitytype") {
                            if (link.name) {
                                securitytypeStr += link.name + " " + lineBreak;
                            } else {
                                securitytypeStr += link.description + undefinedName + link.id + lineBreak;
                            }
                        }
                    });

                    // replace the last ',' with '\n'
                    if (grantPackageStr.length > 0) {
                        grantPackageLabel = "<strong>Grant Package(s):</strong><br /> " + grantPackageStr;
                    }
                    if (exercisepkgStr.length > 0) {
                        exercisepkgLabel = "<strong>Exercise Package(s):</strong><br /> " + exercisepkgStr;//Added by Raghu 01/18/2017
                    }
                    if (planStr.length > 0) {
                        planLabel = "<strong>Plan(s):</strong><br /> " + planStr;
                    }
                    if (grantStr.length > 0) {
                        grantLabel = "<strong>Grant(s):</strong><br /> " + grantStr;
                    }
                    if (partStr.length > 0) {
                        partLabel = "<strong>Participant(s):</strong><br /> " + partStr;
                    }
                    if (rsawardStr.length > 0) {
                        rsawardLabel = "<strong>RS Awards(s):</strong><br /> " + rsawardStr;
                    }
                    if (exerciseStr.length > 0) {
                        exerciseLabel = "<strong>Exercise(s):</strong><br /> " + exerciseStr;
                    }
                    if (securityStr.length > 0) {
                        securityLabel = "<strong>Security(s):</strong><br /> " + securityStr;
                    }
                    if (securityissuecertificateStr.length > 0) {
                        securityissuecertificateLabel = "<strong>Security Issue Certificate(s):</strong><br /> " + securityissuecertificateStr;
                    }
                    if (securitycertificateStr.length > 0) {
                        securitycertificateLabel = "<strong>Security Certificate(s):</strong><br /> " + securitycertificateStr;
                    }
                    if (securitytypeStr.length > 0) {
                        securitytypeLabel = "<strong>Security Type(s):</strong><br /> " + securitytypeStr;
                    }
                    

                    // combine the labels
                    item.linkedTo = grantPackageLabel + exercisepkgLabel + planLabel + partLabel + grantLabel + rsawardLabel + exerciseLabel + securityLabel + securityissuecertificateLabel + securitycertificateLabel + securitytypeLabel;
                }

                //item.systemEntryDate = new Date(item.systemEntryDate);
                newData.push(item);
            });
            return newData;
        }

        me.actionList = [
            {
                displayName: "New Document",
                action: me.newDocument,
                safeForReadOnly: false
            },
            {
                displayName: "Delete Selected",
                action: me.deleteSelected,
                safeForReadOnly: false
            }
        ];


    }

})();