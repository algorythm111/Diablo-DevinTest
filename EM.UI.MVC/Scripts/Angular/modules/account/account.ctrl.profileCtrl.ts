module account {
    function accountProfileController(acctProfileSvc: any, $sessionStorage: ngStorage.StorageService, $localStorage: LocalStorageService): void {
        this.profileService = acctProfileSvc;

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
                this.profileService.errMessage = "Invalid role";
                return;
            }
            this.profileService.redirect();
        };

        this.pickRole = () => {
            this.profileService.selectRole();
        };

        this.pickCompany = () => {
            this.profileService.selectCompany();
        };

        this.pickProxyCompany = () => {
            this.profileService.selectProxyCompany();
        };

        this.pickProxyEquityholder = ($item: any) => {
            this.profileService.selectedProxyEquityholder = $item;
            this.profileService.selectProxyEquityholder();
        };

        this.clearLocalStorageBeforeLogin = () => {
            $localStorage["hideUploadFileWarning"] = undefined;
        }

        this.$onInit = () => {
            this.profileService.initialize();
            this.profileService.selectedRole = this.profileService.roleList[0];
            this.profileService.selectedCompany = this.profileService.companyList[0];
            this.profileService.selectedProxyCompany = this.profileService.proxyCompanyList[0];
            this.clearLocalStorageBeforeLogin()
        };
    };

    accountProfileController.$inject = ["acctProfileSvc", "$sessionStorage", "$localStorage"];
    accountModule.controller("acctProfileController", accountProfileController);
}
