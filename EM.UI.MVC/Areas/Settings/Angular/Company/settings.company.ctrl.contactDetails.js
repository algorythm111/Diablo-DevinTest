(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactDetailController", contactControlFunction);

    contactControlFunction.$inject = ["$scope"];
    function contactControlFunction($scope) {
        var me = this;
        me.$scope = $scope;
        let distGroups = [];
        for (var i = 0; i < 100; i++) {
            distGroups[i] = {
                name: " DG " + i,
                selected: (Math.random() % 2) === 0,
                id: i
            };
        }

        me.vm = {
            distributionGroups: distGroups
        };
    }
})();
