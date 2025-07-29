namespace admin.participants {
	(function () {
		angular.module("admin.participants")
		.controller("adminParticipantContactController", ctrlFn);

		//Injection notation needed for proper minification
		ctrlFn.$inject = ["participantSvc", "$scope", "validationService", "$uibModal", "$location", "participantGatewaySvc", "pptChangeTrackerSvc", "$localStorage", "roleEnum", "$q","uiAlertsService"];
		function ctrlFn(participantSvc, $scope, validationService, $uibModal, $location, participantGatewaySvc, pptChangeTrackerSvc, $localStorage, roleEnum, $q, uiAlertsService: uic.UiAlertsService,) {
			var me = this;
			me.valSvc = validationService;
			me.participantService = participantSvc;
			me.participantService.validationContext.activeForm = 'Contact';
			me.participantGateway = participantGatewaySvc;
			me.localData = [];
			me.ctSvc = pptChangeTrackerSvc;
			me.particiantInfoDisabled = false; // this is to disable all the regular fields for the participant info
			// template locator
			var protocol = $location.protocol();
			var host = $location.host();
			var historyTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.addressHistory.html";
			var mobilityHistoryTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.mobilityAddressHistory.html";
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
			

			me.getHistoricalItems = function () {
				return me.participantGateway.getMobilityAddressHistory(me.participantService.equityHolderId);
			};
			me.mobilityAddressHistory = function () {
				// Get the data outside
				var historicalItemsPromise = me.participantGateway.getMobilityAddressHistory(me.participantService.equityHolderId);

				var modalInstance = $uibModal.open({
					templateUrl: mobilityHistoryTemplate,
					controller: 'mobilityAddressHistoryController',
					controllerAs: 'ctrl',
					size: 'lg',
					scope: $scope,
					// feed these into the controller
					resolve: {
						historicalItems: function () {
							return me.getHistoricalItems();
						},
						availableOptions: function () {
							return me.participantService.options;
						},
						participantService: function () {
							return me.participantService;
						},
						label: function () {
							return 'MOBILITY ADDRESS';
						}
					}
				});

				modalInstance.result.then(function (result) {
					var uniqueItems = result.changedItems.filter(function (item, index, self) {
						return index === self.findIndex(function (t) {
							return t.asOfDate === item.asOfDate;
						});
					});

					var deferred = $q.defer();
					var promises = [];
					var hasError = false;
					// process deleted items first
					result.deletedItems.forEach(function (item) {
						promises.push(me.participantGateway.deleteMobilityAddressHistory(me.participantService.equityHolderId, item.asOfDate));
					});

					uniqueItems.forEach(function (item) {
						if (item.isDateModified) {
							if (hasError) return; // If we already have an error, skip further processing
							// Wrap the validate + update flow in a promise and push it
							var validateAndUpdatePromise = me.validateDate(item.asOfDate, item.toDate, item.oldAsOfDate).then(function (isNoOverlap) {
								if (isNoOverlap) {
									// Only push update if no overlap
									return me.participantGateway.updateMobilityAddressHistory(
										me.participantService.equityHolderId,
										item,
										item.oldAsOfDate
									);


								} else {
									if (!hasError) {

											uiAlertsService.addDanger(
												"The effective dates entered overlap with one or more tax item's effective dates already on the list."
											);
										hasError = true;
									}
									// Do NOT push to update list if overlap
									return;
								}
							});
							
						}
						else {
							validateAndUpdatePromise = me.participantGateway.updateMobilityAddressHistory(
								me.participantService.equityHolderId,
								item,
								item.oldAsOfDate
							);
						}
						// Push the full promise into the array
						promises.push(validateAndUpdatePromise);
					});


					$q.all(promises).then(function () {
						deferred.resolve();
						me.participantService.reloadAndReinitializeData();
						me.participantService.isInitialized.initialized = false;
					});
				});
			}
			me.isTaxGroupsEnabled = (): boolean => $localStorage.userProfileLocal.enabledTaxGroup;

			me.isMobilityFieldDisabled = function () {
				return me.particiantInfoDisabled
					|| !me.participantService.equityHolder.equityHolderInfo.isMobileTaxGroup
					|| !me.isTaxGroupsEnabled();
			};
			/* Validates a new mobility tax item to / from dates before the new item is added to the grid.
			 * @param newFromDate The new 'From' date to validate.
			 * @param newToDate The new 'To' date to validate.
			 * @returns true if the to / from dates are good without overlapping the to / from dates already in the grid; otherwise, false.
			 */
			me.validateDate = function (newFromDate: Date, newToDate: Date, oldAsOfDate: Date): boolean {
				return me.getHistoricalItems().then(function (result) {
					var gridData = result.data || result || [];
					gridData = gridData.filter(item => item.asOfDate !== oldAsOfDate);

				for (var i = 0; i < gridData.length; i++) {
					var currentItem = gridData[i];

					if (
						moment(newFromDate).isSameOrAfter(currentItem.asOfDate) &&
						moment(newFromDate).isSameOrBefore(currentItem.toDate)
					) {
						return false;
					}

					if (
						moment(newToDate).isSameOrAfter(currentItem.asOfDate) &&
						moment(newToDate).isSameOrBefore(currentItem.toDate)
					) {
						return false;
					}

					if (
						moment(newFromDate).isBefore(currentItem.asOfDate) &&
						moment(newToDate).isAfter(currentItem.toDate)
					) {
						return false;
					}
				}

				return true;

				}).catch(function (error) {
					return false;
				});
			};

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
}