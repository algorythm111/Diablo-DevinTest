namespace Settings.InvestorFirms {
    class InvestorFirmsService {
        private readonly _userProfile: UserProfileLocalStorage;
        
        public static readonly $inject = ["$localStorage", "$q", "investorFirmsGateway"];

        public readonly spinnerStatus = {
            active: false
        };

        public investorFirmLinks: InvestorFirmLinksDto[] = [];
        public selectedLinkRecords: InvestorFirmLinksDto[] = [];

        constructor($localStorage: LocalStorageService,
            private readonly $q: ng.IQService,
            private readonly investorFirmsGateway: InvestorFirmsGateway) {
            this._userProfile = $localStorage?.userProfileLocal;
        }

        public get companyId(): number {
            return this._userProfile.companyId;
        }

        public get companyName(): string {
            return this._userProfile.companyName;
        }

        public getInvestorFirmLinks(): ng.IPromise<InvestorFirmLinksDto[]> {
            this.spinnerStatus.active = true;

            const deferred = this.$q.defer<InvestorFirmLinksDto[]>();
            const self: InvestorFirmsService = this;

            this.investorFirmsGateway.getInvestorFirmLinksPromise(this.companyId)
                .then((response: DataResponse<InvestorFirmLinksDto[]>) => {
                    self.investorFirmLinks = response.data;
                    deferred.resolve(response.data);
                })
                .catch((error: any) => {
                    self.investorFirmLinks = [];
                    deferred.reject(error);
                })
                .finally(() => {
                    self.spinnerStatus.active = false;
                });

            return deferred.promise;
        }
    }

    InvestorFirms.Module.service("investorFirmsService", InvestorFirmsService);
}
