(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactDetailController", contactControlFunction);

    contactControlFunction.$inject = ["$scope", "contactService", "$q", "$timeout", "validationService", "companySvc"];
    function contactControlFunction($scope, contactService, $q, $timeout, validationService, companySvc) {
        var me = this;

        // Bind parameters
        me.$scope = $scope;
        me.contactService = contactService;
        me.$q = $q;
        me.$timeout = $timeout;
        me.validationService = validationService;
        me.companySvc = companySvc;

        // Bind Methods
        me.save = save;
        me.exit = exit;
        me.filterParticipants = filterParticipants;
        me.selectParticipant = selectParticipant;

        // Bind VM objects
        me.contact = {
            participant: null,
            firstName: null,
            lastName: null,
            company: null,
            title: null,
            email: null,
            phone: null,
            distributionGroups: [],
            isActive: false
        };
        me.loading = true;
        me.participants = [];
        me.titles = [];
        me.participantFilter = null;
        me.filterParticipantPromise = null;
        me.isopen = false;
        me.fetchingParticipants = false;
        me.actionList = [
            {
                displayName: "SAVE",
                action: me.save,
                disabled: false
            },
            {
                displayName: "SAVE & EXIT",
                action: function () {
                    me.save().then(me.exit);
                },
                disabled: false
            },
            {
                displayName: "EXIT WITHOUT SAVING",
                action: me.exit,
                disabled: false
            }
        ];

        // Perform Data Fetches
        me.companySvc.initializeData();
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
            // TODO: Post to server
            me.validationService.setFormDirty(me.$scope.contactForm);
            if (me.$scope.contactForm.$invalid) {
                var defer = $q.defer();
                defer.reject(false);
                return defer.promise;
            }

            var newContact = {
                firstName: me.contact.firstName,
                lastName: me.contact.lastName,
                company: me.contact.company,
                email: me.contact.email,
                phone: me.contact.phone,
                isActive: me.contact.isActive,
                distributionGroupIds: me.contact.distributionGroups.map(function (dg) { return dg.id; })
            };
            newContact.jobTitleId = null;
            if (me.contact.title !== null) {
                newContact.jobTitleId = me.contact.title.id;
            }
            newContact.participantId = null;
            if (me.contact.participant !== null) {
                newContact.participantId = me.contact.participant.id;
            }

            return me.contactService.createContact(newContact);
        }

        function exit() {
            window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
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
            me.contact.firstName = null;
            me.contact.lastName = null;
            me.contact.company = null;
            me.contact.title = null;
            me.contact.email = null; //part.emailAddress;
            me.contact.phone = null; //part.residentialAddress?.phone;
            me.contact.distributionGroups = [];
            me.contact.isActive = false;
            me.contact.participant = part;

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
            let equityHolderInfo = contactService.getEquityHolder(part.id)
                .then(function (results) {
                    me.contact.firstName = results.firstName;
                    me.contact.lastName = results.lastName;
                    me.contact.email = results.emailAddress;
                    if (results.residentialAddress !== null) {
                        me.contact.phone = results.residentialAddress.phone;
                    }
                });

            $q.all([titlePromies, company, equityHolderInfo])
                .finally(function () {
                    me.loading = false;
                });
        }
    }
})();
