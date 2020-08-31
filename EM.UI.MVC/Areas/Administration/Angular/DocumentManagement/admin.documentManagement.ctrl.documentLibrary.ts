namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentLibraryController', [
            "$q",
            ($q) => new DocumentLibraryController($q)]);

        class DocumentLibraryController implements ng.IController {
            vm: {
                listVm: Pick<uic.types.IListPageViewModel<any>, 'actionlist' | 'columndefs' | 'datasourcepromise'>
            }

            constructor($q: ng.IQService) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");

                var defer = $q.defer<any>();
                defer.resolve([{
                    hello: "world"
                }]);

                this.vm = {
                    listVm: {
                        actionlist: [
                            {
                                action: () => { },
                                disabled: false,
                                displayName: "bleh",
                            },
                        ],
                        columndefs: [
                            { displayName: "Hello World", name: "hello", type: "string" }
                        ],
                        datasourcepromise: defer.promise
                    }
                };
            }
        }
    })();
}