namespace Settings.InvestorFirms {
    class InvestorFirmsService {
        private readonly _userProfile: UserProfileLocalStorage;

        private _investorFirmLinks: InvestorFirmLinksDto[];
        private _isInitialized: boolean;
        
        public static readonly $inject = ["$localStorage", "investorFirmsGateway"];

        constructor($localStorage: LocalStorageService,
            private readonly investorFirmsGateway: InvestorFirmsGateway) {
            this._userProfile = $localStorage?.userProfileLocal;
            this._investorFirmLinks = [];
            this._isInitialized = true;
        }

        public get companyId(): number {
            return this._userProfile.companyId;
        }

        public get companyName(): string {
            return this._userProfile.companyName;
        }

        public get investorFirmLinks(): InvestorFirmLinksDto[] {
            return this._investorFirmLinks;
        }

        public get isInitialized(): boolean {
            return this._isInitialized;
        }

        public set isInitialized(value: boolean) {
            this._isInitialized = value;
        }

        public async getInvestorFirmLinks(): Promise<void> {
            try {
                const result = await this.investorFirmsGateway.getInvestorFirmLinksPromise(this.companyId);
                this._investorFirmLinks = [...result];
            } catch (error) {
                // TODO
                this._investorFirmLinks = [];
            }
        }
    }

    InvestorFirms.Module.service("investorFirmsService", InvestorFirmsService);
}
