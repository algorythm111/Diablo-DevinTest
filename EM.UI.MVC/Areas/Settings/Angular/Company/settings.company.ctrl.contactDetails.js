(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactDetailController", contactControlFunction);

    contactControlFunction.$inject = ["$scope", "$uibModalInstance", "contact", "contactService"];
    function contactControlFunction($scope, $uibModalInstance, contact, contactService) {
        var me = this;
        me.$scope = $scope;
        me.$uibModalInstance = $uibModalInstance;
        me.contact = angular.copy(contact);
        me.participants = [];

        contactService.getParticipants(null)
            .then(function (result) {
                me.participants = result.data;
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

        function save() {
            me.contact.distributionGroups = me.distributionGroups.filter(function (dg) { return dg.selected; });
            me.$uibModalInstance.close(me.contact);
        }

        function cancel() {
            me.$uibModalInstance.dismiss("cancel");
        }
    }
})();
