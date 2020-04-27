(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactDetailController", contactControlFunction);

    contactControlFunction.$inject = ["$scope", "$uibModalInstance", "contact", "contactService", "$q", "$timeout", "validationService"];
    function contactControlFunction($scope, $uibModalInstance, contact, contactService, $q, $timeout, validationService) {
        var me = this;
        me.$scope = $scope;
        me.$uibModalInstance = $uibModalInstance;
        me.validationService = validationService;

        me.loading = true;
        initialize()
            .finally(function () {
                me.loading = false;
            });

        me.save = save;
        me.cancel = cancel;
        me.onItemSelect = onItemSelect;
        me.updateParticipant = updateParticipant;
        me.filterParticipants = filterParticipants;
        me.selectParticipant = selectParticipant;

        me.$scope.$watch(function () { return me.selectedParticipant; },
            function (newValue, oldValue) {
                if (newValue === oldValue || newValue === undefined) {
                    return;
                }

                me.updateParticipant(newValue);
            });

        function save() {
            validationService.setFormDirty($scope.contactForm);
            if (me.$scope.contactForm.$valid === false) {
                return;
            }

            if (me.selectedParticipant === null) {
                me.contact.participantId = null;
            }
            else {
                me.contact.participantId = me.selectedParticipant.id;
            }

            if (me.title === null) {
                me.contact.titleId = null;
            }
            else {
                me.contact.titleId = me.title.id;
            }

            me.contact.distributionGroupIds = me.selectedDistributionGroups.map(function (dg) { return dg.id; });
            me.$uibModalInstance.close(me.contact);
        }

        function cancel() {
            me.$uibModalInstance.dismiss("cancel");
        }

        function onItemSelect(item) {
            console.dir(item);
        }

        function filterParticipants() {
            if (me.participantFilterPromise) {
                $timeout.cancel(me.participantFilterPromise);
            }

            me.participantFilterPromise = $timeout(function () {
                me.fetchingParticipants = true;
                contactService.getParticipants(me.participantFilter)
                    .then(function (results) {
                        me.participantFilterPromise = null;
                        me.participants = results;
                        me.participants.forEach(function (p) { p.dropdownDisplayName = p.displayName + " (" + p.equityHolderCode + ")"; });
                    })
                    .finally(function () {
                        me.fetchingParticipants = false;
                    });
            }, 1000);
        }

        function selectParticipant(part) {
            me.selectedParticipant = part;
            me.isopen = false;
            me.updateParticipant(part);
        }

        function updateParticipant(newPart) {
            me.loading = true;
            let titlePromies = contactService.getParticipantTitle(newPart.id)
                .then(function (results) {
                    me.contact.title = results.equityHolderCompanyInfo.title;
                });
            let company = contactService.getCompany(newPart.companyId)
                .then(function (results) {
                    me.contact.company = results.companyName;
                });

            $q.all([titlePromies, company])
                .finally(function () {
                    me.loading = false;
                });
            me.contact.participantId = newPart.id;
            me.contact.firstName = newPart.firstName;
            me.contact.lastName = newPart.lastName;
            me.contact.email = newPart.emailAddress;
            me.contact.phone = newPart.phone;
            me.contact.company = newPart.company;
        }

        function initialize() {
            if (contact === null) {
                me.contact = {};
            }
            else {
                me.contact = angular.copy(contact);
            }

            me.participants = [];
            me.titles = [];
            me.selectedParticipant = null;
            me.title = null;
            me.selectedDistributionGroups = [];
            me.participantFilter = null;
            me.filterParticipantPromise = null;

            let jobTitlePromise = contactService.getJobTitles()
                .then(function (results) {
                    me.titles = results.data.lookupValues;
                    me.title = me.titles.find(function (t) { return t.id === me.contact.titleId; });
                });
            let distributionGroupsPromise = contactService.getDistributionGroups()
                .then(function (results) {
                    me.distributionGroups = results.data.lookupValues;
                    me.selectedDistributionGroups = me.distributionGroups.filter(function (d) {
                        return me.contact.distributionGroupIds.some(function (i) { return i === d.id; });
                    });
                });

            return $q.all([jobTitlePromise, distributionGroupsPromise]);
        }
    }
})();
