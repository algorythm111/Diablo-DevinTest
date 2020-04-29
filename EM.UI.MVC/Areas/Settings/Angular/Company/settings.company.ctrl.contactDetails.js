(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactDetailController", contactControlFunction);

    contactControlFunction.$inject = ["$scope", "contactService", "$q", "$timeout", "validationService", "$state"];
    function contactControlFunction($scope, contactService, $q, $timeout, validationService) {
        var me = this;

        // Bind parameters
        me.$scope = $scope;
        me.contactService = contactService;
        me.$q = $q;
        me.$timeout = $timeout;
        me.validationService = validationService;

        // Bind VM objects
        me.contact = {
            pParticipant: null,
            title: null,
            distributionGroups: []

        };
        me.loading = true;
        me.participants = [];
        me.titles = [];
        me.selectedDistributionGroups = [];
        me.participantFilter = null;
        me.filterParticipantPromise = null;
        me.isopen = false;
        me.fetchingParticipants = false;

        // Bind Methods
        me.save = save;
        me.cancel = cancel;
        me.filterParticipants = filterParticipants;
        me.selectParticipant = selectParticipant;

        // Perform Data Fetches
        let jobTitlePromise = contactService.getJobTitles()
            .then(function (results) {
                me.titles = results.data.lookupValues;
            });
        let distributionGroupsPromise = contactService.getDistributionGroups()
            .then(function (results) {
                me.distributionGroups = results.data.lookupValues;
            });

        $q.all([jobTitlePromise, distributionGroupsPromise])
            .finally(function () {
                me.loading = false;
            });

        function save() {
            //validationService.setFormDirty($scope.contactForm);
            //if (me.$scope.contactForm.$valid === false) {
            //    return;
            //}

            //if (me.selectedParticipant === null) {
            //    me.contact.participantId = null;
            //}
            //else {
            //    me.contact.participantId = me.selectedParticipant.id;
            //}

            //if (me.title === null) {
            //    me.contact.titleId = null;
            //}
            //else {
            //    me.contact.titleId = me.title.id;
            //}

            //me.contact.distributionGroupIds = me.selectedDistributionGroups.map(function (dg) { return dg.id; });
            window.location.href = '/em/Settings/Company/ContactList';
        }

        function cancel() {
            window.location.href = '/em/Settings/Company/ContactList';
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
            me.contact.firstName = null;
            me.contact.lastName = null;
            me.contact.company = null;
            me.contact.title = null;
            me.contact.email = null;
            me.contact.phone = null;
            me.contact.distributionGroups = [];
            me.contact.isActive = false;
            me.contact.selectedParticipant = null;

            me.isopen = false;

            me.loading = true;
            let titlePromies = contactService.getParticipantTitle(part.id)
                .then(function (results) {
                    me.contact.title = results.equityHolderCompanyInfo.title;
                });
            let company = contactService.getCompany(part.companyId)
                .then(function (results) {
                    me.contact.company = results.companyName;
                });

            $q.all([titlePromies, company])
                .finally(function () {
                    me.loading = false;
                });
            me.contact.participantId = part.id;
            me.contact.firstName = part.firstName;
            me.contact.lastName = part.lastName;
            me.contact.email = part.emailAddress;
            me.contact.phone = part.phone;
            me.contact.company = part.company;
        }
    }
})();
