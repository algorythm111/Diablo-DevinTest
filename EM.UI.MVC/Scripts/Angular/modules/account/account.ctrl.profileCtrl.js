(function() {
    angular.module('account').controller('acctProfileController', ctrlFn);

    ctrlFn.$inject = ["acctProfileSvc", "$sessionStorage"];
    function ctrlFn(acctProfileSvc, $sessionStorage) {
        var me = this;

        me.profileService = acctProfileSvc;
        me.profileService.initialize();
        Object.keys($sessionStorage).forEach(function (key) {
            if (key.indexOf("ui-grid") > -1) {
                var uiGridStorage = $sessionStorage[key];
                Object.keys(uiGridStorage)
                    .forEach(function(val) {
                        if (val.indexOf("_filter") > -1) {
                            uiGridStorage[val] = null;
                        }
                    });
            }
            if (key === "templateSessionStorage") {
                $sessionStorage[key] = null;
            }
        });
        $sessionStorage.$apply();
        me.login = function() {
            if (!me.profileService.selectedRole) {
                me.profileService.errMessage = 'Invalid role';
                return;
            }

            me.profileService.redirect();

        }

        me.pickRole = function() {
            me.profileService.selectRole();
        }

        me.pickCompany = function() {
            me.profileService.selectCompany();
        }

        me.pickProxyCompany = function () {
            me.profileService.selectProxyCompany();
        }

        me.pickProxyEquityholder = function ($item, $model, $label, $event) {
            me.profileService.selectedProxyEquityholder = $item;
            me.profileService.selectProxyEquityholder();
        }

    }

})();