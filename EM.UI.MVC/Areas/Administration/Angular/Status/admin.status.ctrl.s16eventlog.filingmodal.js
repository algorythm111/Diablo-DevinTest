(function () {
    'use strict';
    angular.module("admin.status").controller("statusS16ModalController", modalCtrl);

    modalCtrl.$inject = ["$uibModalInstance"];
    function modalCtrl($uibModalInstance) {
        var me = this;
        me.filingDate = new Date();

        me.ok = function () {
            $uibModalInstance.close(me.filingDate);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }

    }

})();