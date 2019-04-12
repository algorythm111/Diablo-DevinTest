(function () {
    angular.module("admin.participants")
    .controller("adminParticipantCompensationController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "uiAlertsService", "$localStorage"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, uiAlertsService, $localStorage) {
        var me = this;
        me.valSvc = validationService;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.participantService.validationContext.activeForm = 'Compensation';
        me.compEntry = {};
        me.compEntry.taxYear = new Date().getFullYear();
        me.compEntry.amount = 0;
        me.compEntry.supplementalAmount = 0;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        // validation
        $scope.$watch('compensationForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.participantService.validationContext.compensationForm = value;

                //Force the field validation
                if (me.participantService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.compensationForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.compensationForm);
        });

        me.setCompensation = function () {
            uiAlertsService.clearAlerts();
            // check for dupes, and if none add to the grid
            var shouldAdd = true;
            for (var i = 0; i < me.gridOptions.data.length; i++) {
                if (me.gridOptions.data[i].taxYear === me.compEntry.taxYear) {
                    shouldAdd = false;
                    //me.gridOptions.data[i].amount = me.compEntry.amount;
                    //me.gridOptions.data[i].supplementalAmount = me.compEntry.supplementalAmount;
                }
            }
            if (shouldAdd) {
                //me.gridOptions.data.push(me.compEntry);
                me.participantService.equityHolder.compensationHistory.push(me.compEntry);
                me.gridOptions.data = me.participantService.equityHolder.compensationHistory;
            } else {
                uiAlertsService.clearAlerts();
                var err = me.compEntry.taxYear + " Tax year already exists.";
                uiAlertsService.createErrorAlert(err);
            }
            //me.saveChangesFn(me.compEntry);
            me.compEntry = {};
            me.compEntry.taxYear = new Date().getFullYear();
            me.compEntry.amount = 0;
            me.compEntry.supplementalAmount = 0;
        }


        me.gridOptions = {
            columnDefs: [
                { field: 'taxYear', displayName: 'Tax Year', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly },
                { field: 'amount', displayName: 'YTD Amount', enableColumnMenu: false, cellFilter: 'customCurrency', type: 'number', cellClass: 'part-grid-align-number-right', enableCellEdit: me.safeForReadOnly },
                { field: 'supplementalAmount', displayName: 'YTD Supplemental Amount', enableColumnMenu: false, cellFilter: 'customCurrency', type: 'number', cellClass: 'part-grid-align-number-right', headerCellClass: 'grid-align-left', enableCellEdit: me.safeForReadOnly }
            ]
        }


        // Save changes to a withholding
        me.saveChangesFn = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();
            var savingItem = rowEntity;
            delete savingItem.$$hashKey;
            var savePromise = me.participantService.saveCompensationEntry(savingItem);
            savePromise.then(function(result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function(err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }
        

        // Get Data
        if (angular.isDefined(me.participantService.equityHolder.compensationHistory) && me.participantService.equityHolder.compensationHistory.length > 0) {
            me.gridOptions.data = me.participantService.equityHolder.compensationHistory;
        } else {
            var dataPromise = me.participantService.getCompensationHistory(me.participantService.equityHolderId);
            dataPromise.then(function (data) {
                me.gridOptions.data = data.data;
            });
        }

    };
})();