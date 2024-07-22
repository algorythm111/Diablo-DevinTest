class AdminTransactionsMergeFieldHelpModalController {

    public items;

    static readonly $inject = [
        'mergeFields',
        '$uibModalInstance',
    ];

    constructor(
        private readonly mergeFields: MergeFieldModel[],
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
    ) {
        this.items = this.mergeFields.reduce((r, a) => {
            const cat = r.find(x => x.category === a.category);
            if (cat) {
                cat.fields.push(a.field);
            } else {
                r.push({ category: a.category, fields: [a.field] });
            }
            return r;
        }, []);
    }

    cancel() {
        this.$uibModalInstance.dismiss();
    }
}

angular.module('admin.transactions')
    .controller('adminTransactionsMergeFieldHelpModalController', AdminTransactionsMergeFieldHelpModalController);