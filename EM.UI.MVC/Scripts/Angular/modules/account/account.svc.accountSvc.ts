class AccountService {

    public isDirty = true;
    public account: UserSession;

    static readonly $inject = [
        "gatewaySvc",
        "$q",
        "$sessionStorage",
    ];

    constructor(
        private readonly gatewaySvc: GatewayService,
        private readonly $q,
        private readonly $sessionStorage,
    ) { }


    public setAccountDirty() {
        this.isDirty = true;
    }

    public SetAccountDirtyAndUpdate() {
        this.isDirty = true;
        this.updateAccount();
    }

    public updateAccount() {
        var acctRsc = this.gatewaySvc.createResource('/EM/api/account');
        var acctPrms = this.$q.defer();
        var prms = acctRsc.query().$promise;
        prms.then((resp) => {
            this.isDirty = false;
            this.account = resp.data;
            this.$sessionStorage.suid = this.account.suid;
            acctPrms.resolve(this.account);
        });
        return acctPrms.promise;
    }

    public getAccountPromise() {
        if (!this.account || this.isDirty) {
            return this.updateAccount();
        } else {
            // data is loaded and is fine... go ahead and return it
            return this.$q.when(this.account);
        }
    };
}

angular.module("account").service("accountSvc", AccountService);
