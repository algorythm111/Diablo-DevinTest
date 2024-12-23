class TransferPopupConfirmation {

    static readonly $inject = [
        "$uibModalInstance",
        "label",
        "transferResult"
    ];
    constructor(private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService, private label: string, private transferData: any) {
        var vm = this;
        vm.label = label;
        vm.transferData = transferData;
    }

    private close() {
        window.location.href = './Index';
    }
};


angular.module('admin.grants').controller('transferPopupConfirmation', TransferPopupConfirmation);