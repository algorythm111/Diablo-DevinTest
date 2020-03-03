(function () {
    angular.module("admin.participants")
    .controller("adminParticipantContactController", ctrlFn);

	//Injection notation needed for proper minification
	ctrlFn.$inject = ["participantSvc", "$scope", "validationService", "$uibModal", "$location", "participantGatewaySvc", "pptChangeTrackerSvc", "$localStorage", "roleEnum", "$q"];
	function ctrlFn(participantSvc, $scope, validationService, $uibModal, $location, participantGatewaySvc, pptChangeTrackerSvc, $localStorage, roleEnum, $q) {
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
				var deferred = $q.defer();
				var promises = [];
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            promises.push(me.participantGateway.deleteResidenceAddressHistory(me.participantService.equityHolderId, item.asOfDate));
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            promises.push(me.participantGateway.updateResidenceAddressHistory(me.participantService.equityHolderId, item));
				});
				$q.all(promises).then(function () {
					deferred.resolve();
					me.participantService.reloadAndReinitializeData();
					me.participantService.isInitialized.initialized = false;
		        });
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
				var deferred = $q.defer();
				var promises = [];
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            promises.push(me.participantGateway.deleteBusinessAddressHistory(me.participantService.equityHolderId, item.asOfDate));
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            promises.push(me.participantGateway.updateBusinessAddressHistory(me.participantService.equityHolderId, item));
				});
				$q.all(promises).then(function () {
					deferred.resolve();
					me.participantService.reloadAndReinitializeData();
					me.participantService.isInitialized.initialized = false;
		        });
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