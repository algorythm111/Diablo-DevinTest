(() => {
    angular.module('account').controller('acctProfileController', ctrlFn);

    ctrlFn.$inject = ["acctProfileSvc", "$sessionStorage"];
    function ctrlFn(acctProfileSvc, $sessionStorage) {
        this.profileService = acctProfileSvc;
        this.profileService.initialize();
        Object.keys($sessionStorage).forEach(key => {
            if (key.indexOf("ui-grid") > -1) {
                const uiGridStorage = $sessionStorage[key];
                Object.keys(uiGridStorage)
                    .forEach(val => {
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

        this.login = () => {
            if (!this.profileService.selectedRole) {
                this.profileService.errMessage = 'Invalid role';
                return;
            }

            this.profileService.redirect();
        }

        this.pickRole = () => {
            this.profileService.selectRole();
        }

        this.pickCompany = () => {
            this.profileService.selectCompany();
        }

        this.pickProxyCompany = () => {
            this.profileService.selectProxyCompany();
        }

        this.pickProxyEquityholder = ($item, $model, $label, $event) => {
            this.profileService.selectedProxyEquityholder = $item;
            this.profileService.selectProxyEquityholder();
        }

    }

})();