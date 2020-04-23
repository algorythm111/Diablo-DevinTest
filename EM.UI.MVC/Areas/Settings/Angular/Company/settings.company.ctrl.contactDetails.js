(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactDetailController", contactControlFunction);

    contactControlFunction.$inject = ["$scope", "$uibModalInstance", "contact", "contactService", "$q"];
    function contactControlFunction($scope, $uibModalInstance, contact, contactService, $q) {
        var me = this;
        me.$scope = $scope;
        me.$uibModalInstance = $uibModalInstance;
        me.contact = angular.copy(contact);
        me.participants = [];
        me.selectedParticipant = null;
        me.loading = true;

        contactService.getParticipants(null)
            .then(function (result) {
                me.participants = result.data;
                me.participants.forEach(function (p) {
                    if (p.id === me.contact.participantId) {
                        me.selectedParticipant = p;
                    }

                    p.dropdownDisplay = p.displayName + " (" + p.equityHolderCode + ")";
                    me.loading = false;
                });
            });

        me.titles = [
            {
                id: 1,
                name: "CEO"
            },
            {
                id: 2,
                name: "DEVELOPER"
            },
            {
                id: 3,
                name: "QA"
            }
        ];

        let distGroups = [];
        for (var i = 0; i < 100; i++) {
            distGroups[i] = {
                name: " DG " + i,
                selected: (Math.random() % 2) === 0,
                id: i
            };
        }

        me.distributionGroups = distGroups;
        distGroups.forEach(function (dg) {
            dg.selected = contact.distributionGroups.some(function (cdg) { return cdg.id === dg.id; });
        });

        me.save = save;
        me.cancel = cancel;
        me.onItemSelect = onItemSelect;
        me.updateParticipant = updateParticipant;

        me.$scope.$watch(function () { return me.selectedParticipant; },
            function (newValue, oldValue) {
                if (newValue === oldValue) {
                    return;
                }

                me.updateParticipant(newValue);
            });

        function save() {
            me.contact.distributionGroups = me.distributionGroups.filter(function (dg) { return dg.selected; });
            me.contact.participantId = me.selectedParticipant.id;
            me.$uibModalInstance.close(me.contact);
        }

        function cancel() {
            me.$uibModalInstance.dismiss("cancel");
        }

        function onItemSelect(item) {
            console.dir(item);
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
                .then(function () {
                    me.loading = false;
                });
            me.contact.participantId = newPart.id;
            me.contact.firstName = newPart.firstName;
            me.contact.lastName = newPart.lastName;
            me.contact.title = "TODO";
            me.contact.email = newPart.emailAddress;
            me.contact.phone = newPart.phone;
            me.contact.company = newPart.company;
        }
    }
})();
