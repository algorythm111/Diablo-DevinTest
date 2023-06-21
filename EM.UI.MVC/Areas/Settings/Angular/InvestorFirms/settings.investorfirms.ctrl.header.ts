namespace Settings.InvestorFirms {
    class InvestorFirmsHeaderController {
        private readonly _firmsService: InvestorFirmsService;

        public static readonly $inject = ["investorFirmsService"];

        constructor(investorFirmsService: InvestorFirmsService) {
            this._firmsService = investorFirmsService;
        }

        public get service(): InvestorFirmsService {
            return this._firmsService;
        }
    }

    investorFirmsModule.controller("investorFirmsHeaderController", InvestorFirmsHeaderController);
}
