namespace util.interfaces {
    (() => {
        angular.module('util')
            .factory('quickViewFileSvc', ["$window", ($window) => new QuickViewService($window)
            ]);

        class QuickViewService implements IQuickViewService {
            constructor(private $window: ng.IWindowService) {

            }

            // If data is raw then needs to made into blob object. If isFile is true then the type is File and could be used as is. 
            public quickViewFile(data: any, fileName: string, isFile = false, type = "application/pdf") {
                try {
                    let file = isFile ? data : new Blob([data], { type: type });
                    if (this.$window.navigator && this.$window.navigator.msSaveOrOpenBlob) {
                        // For IE or Edge browers
                        this.$window.navigator.msSaveOrOpenBlob(file, fileName);
                    }
                    else {
                        var url = URL.createObjectURL(file);
                        this.$window.open(url, "__blank")
                    }
                }
                catch (ex) {
                    console.log("Opening the quick view failed with following exception:");
                    console.log(ex);
                }
            }
        }
    })();
}