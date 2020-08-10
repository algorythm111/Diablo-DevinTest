(function() {
    angular.module("util").factory("downloadFileSvc", drvFn);

    drvFn.$inject = [];

    // Implements IDownloadService 
    function drvFn() {
        return {
            downloadFile: function (data, fileName, contentType, isMergeTypeFromGrantPage) {
                var success = false;
                if (fileName && typeof(fileName) === 'string') {
                    fileName = fileName.replace(/"/g, '');
                }
                if (isMergeTypeFromGrantPage) {
                    // if it is a merge type, open it in a new tab as pdf. isMergeTypeFromGrantPage is only possibly true in view grant package in a grant detail
                    try {
                        var blob = new Blob([data], { type: contentType });
                        if (window.navigator.msSaveOrOpenBlob) {
                            window.navigator.msSaveOrOpenBlob(blob, fileName)
                        } else {
                            var urlCreators = window.URL || window.webkitURL || window.mozURL || window.msURL;
                            var url = urlCreators.createObjectURL(blob);
                            window.open(url);
                        }
                        success = true;
                    } catch (ex) {
                        console.log("Download link method with simulated click failed with the following exception:");
                        console.log(ex);
                    }
                    return;
                }
                try {
                    var blob = new Blob([data], { type: contentType });
                    if (navigator.msSaveBlob)
                        navigator.msSaveBlob(blob, fileName);
                    else {
                        var saveBlob = navigator.webkitSaveBlob || navigator.mozSaveBlob || navigator.saveBlob;
                        if (saveBlob === undefined)
                            throw "Not supported";

                        saveBlob(blob, fileName);
                    }
                    console.log("save success");
                    success = true;
                } catch (ex) {
                    console.log("saveBlob method failed with the following exception:");
                    console.log(ex);
                }

                if (!success) {
                    var urlCreator = window.URL || window.webkitURL || window.mozURL || window.msURL;
                    if (urlCreator) {
                        var link = document.createElement("a");
                        if ("download" in link) {
                            try {
                                var blob = new Blob([data], { type: contentType });

                                var url = urlCreator.createObjectURL(blob);
                                link.setAttribute("href", url);
                                link.setAttribute("download", fileName);

                                var event = document.createEvent("MouseEvents");
                                event.initMouseEvent("click", true, true, window, 1, 0, 0, 0, 0, false, false, false, false, 0, null);
                                link.dispatchEvent(event);

                                success = true;
                            } catch (ex) {
                                console.log("Download link method with simulated click failed with the following exception:");
                                console.log(ex);
                            }
                        } 
                    }
                }

                if (!success) {
                    try {
                        console.log("Trying download link method with window.location ...");
                        var blob = new Blob([data], { type: contentType });
                        var url = urlCreator.createObjectURL(blob);
                        window.location = url;
                        console.log("Download link method with window.location succeeded");
                        success = true;
                    } catch (ex) {
                        console.log("Download link method with window.location failed with the following exception:");
                        console.log(ex);
                    }
                }

            }
        };
    }
})();
