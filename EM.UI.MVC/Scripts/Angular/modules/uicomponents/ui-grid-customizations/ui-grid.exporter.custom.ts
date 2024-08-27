/*!
 * Customized ui.grid.exporter module; 
 * see defaultExporterFieldCallback function (~line 1696) for 
 * customized and (commented-out) original.
 * 
 * ui-grid - v4.12.2 - 2023-01-23
 * http://ui-grid.info/
 * Copyright (c) 2023 ; License: MIT 
 */

uic.uicModule.config(['$provide', ($provide: ng.auto.IProvideService) => {
    $provide.decorator('GridOptions', ['$delegate', ($delegate) => {
        const gridOptions = angular.copy($delegate);
        gridOptions.initialize = function (options) {
            const initOptions = $delegate.initialize(options) as uiGrid.IGridOptions;
            initOptions.exporterFieldCallback = (grid, row, col, value) => value;
            return initOptions;
        };
        return gridOptions;
    }]);
}]);

// Rm inline style from downloadFile
uic.uicModule.run(['uiGridExporterService', (uiGridExporterService) => {
    uiGridExporterService.downloadFile = downloadFile.bind(uiGridExporterService);
}]);

function downloadFile(fileName, csvContent, columnSeparator, exporterOlderExcelCompatibility, exporterIsExcelCompatible) {
    var D = document,
        a = D.createElement('a'),
        strMimeType = 'application/octet-stream;charset=utf-8',
        rawFile,
        ieVersion = this.isIE();

    if (exporterIsExcelCompatible) {
        csvContent = 'sep=' + columnSeparator + '\r\n' + csvContent;
    }

    // IE10+
    if (navigator.msSaveBlob) {
        return navigator.msSaveOrOpenBlob(
            new Blob(
                [exporterOlderExcelCompatibility ? "\uFEFF" : '', csvContent],
                { type: strMimeType }),
            fileName
        );
    }

    if (ieVersion) {
        var frame = D.createElement('iframe');

        document.body.appendChild(frame);

        frame.contentWindow.document.open('text/html', 'replace');
        frame.contentWindow.document.write(csvContent);
        frame.contentWindow.document.close();
        frame.contentWindow.focus();
        frame.contentWindow.document.execCommand('SaveAs', true, fileName);

        document.body.removeChild(frame);
        return true;
    }

    // html5 A[download]
    if ('download' in a) {
        var blob = new Blob(
            [exporterOlderExcelCompatibility ? "\uFEFF" : '', csvContent],
            { type: strMimeType }
        );
        rawFile = URL.createObjectURL(blob);
        a.setAttribute('download', fileName);
    } else {
        rawFile = 'data: ' + strMimeType + ',' + encodeURIComponent(csvContent);
        (a as HTMLAnchorElement).setAttribute('target', '_blank');
    }

    a.href = rawFile;
    a.style.display = 'none'; // only change
    D.body.appendChild(a);
    setTimeout(function () {
        if (a.click) {
            a.click();
            // Workaround for Safari 5
        } else if (document.createEvent) {
            var eventObj = document.createEvent('MouseEvents');
            eventObj.initEvent('click', true, true);
            a.dispatchEvent(eventObj);
        }
        D.body.removeChild(a);

    }, this.delay);
};