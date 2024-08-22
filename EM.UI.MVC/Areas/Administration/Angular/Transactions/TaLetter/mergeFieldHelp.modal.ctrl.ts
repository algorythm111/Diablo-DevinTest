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
            const text = '[[' + a.field + ']]';
            if (cat) {
                cat.fields.push(text);
            } else {
                r.push({ category: a.category, fields: [text] });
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