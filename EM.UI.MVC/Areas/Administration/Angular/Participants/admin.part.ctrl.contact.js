(function () {
    angular.module("admin.participants")
    .controller("adminParticipantContactController", ctrlFn);

	//Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "$scope", "validationService", "$uibModal", "$location", "participantGatewaySvc", "pptChangeTrackerSvc", "$localStorage" ,"roleEnum"];
    function ctrlFn(participantSvc, $scope, validationService, $uibModal, $location, participantGatewaySvc, pptChangeTrackerSvc, $localStorage, roleEnum) {
        var me = this;
        me.valSvc = validationService;
        me.participantService = participantSvc;
        me.participantService.validationContext.activeForm = 'Contact';
        me.participantGateway = participantGatewaySvc;
        me.ctSvc = pptChangeTrackerSvc;
        me.particiantInfoDisabled = false; // this is to disable all the regular fields for the participant info
        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var historyTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.addressHistory.html";

        if ($localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor) {
            me.particiantInfoDisabled = true;
        }

		me.residenceAddressHistory = function() {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'addressHistoryController',
		        controllerAs: 'ctrl',
		        size: 'lg',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getResidenceAddressHistory(me.participantService.equityHolderId);
		            },
		            availableOptions: function () {
		                return me.participantService.options;
		            },
		            label: function () {
		                return 'RESIDENCE ADDRESS';
		            }
		        }
		    });

		    modalInstance.result.then(function (result) {
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            me.participantGateway.deleteResidenceAddressHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateResidenceAddressHistory(me.participantService.equityHolderId, item);
		        });

		        me.participantService.equityHolder.residentialAddress = result.currentItem;
		        me.participantService.equityHolder.residentialAddress.addressType = 'residential';
		    });
		}

		me.businessAddressHistory = function () {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'addressHistoryController',
		        controllerAs: 'ctrl',
		        size: 'lg',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getBusinessAddressHistory(me.participantService.equityHolderId);
		            },
		            availableOptions: function () {
		                return me.participantService.options;
		            },
		            label: function () {
		                return 'BUSINESS ADDRESS';
		            }
		        }
		    });

		    modalInstance.result.then(function (result) {
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            me.participantGateway.deleteBusinessAddressHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateBusinessAddressHistory(me.participantService.equityHolderId, item);
		        });

		        me.participantService.equityHolder.businessAddress = result.currentItem;
		        me.participantService.equityHolder.businessAddress.addressType = 'work';
		    });
		}

        // validation
		$scope.$watch('contactForm.$valid', function (value) {
		    if (!angular.isUndefined(value)) {
		        me.participantService.validationContext.contactForm = value;

		        //Force the field validation
		        if (me.participantService.validationContext.persistTabErrors) {
		            me.valSvc.setFormDirty($scope.contactForm);
		        }
		    }
		});

		$scope.$on("manualValidation", function (event, data) {
		    me.valSvc.setFormDirty($scope.contactForm);
        });


	}
})();