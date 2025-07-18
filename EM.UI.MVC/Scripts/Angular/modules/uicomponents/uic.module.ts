module uic {
    export const modulePath = "/em/Scripts/Angular/modules/uicomponents";

    const modules = [
        "jcs-autoValidate",
        "ngAnimate",
        "treasure-overlay-spinner",
        "ui.grid",
        "ui.grid.selection",
        "ui.grid.moveColumns",
        "ui.grid.edit",
        "ui.sortable",
        "ui.bootstrap",
        "ui.grid.exporter",
        "ui.grid.infiniteScroll",
        "ngStorage",
        "ui.grid.resizeColumns",
        "long2know", // this is the multiselect module
        "ngStorage",
        "angular-confirm",
        "ui.grid.draggable-rows"
    ];

    export const uicModule = angular.module("uic", modules);

    uicModule.filter('truncate', function () {
        return function (text: string, length: number = 30, end: string = '...') {
            if (!text) return '';
            return text.length > length ? text.substring(0, length) + end : text;
        };
    });

    const nonce = window.CSP_NONCE;
    if (nonce) {
        // add current nonce to Ui-Grid styles
        var nonceAttr = nonce ? `nonce="${nonce}"` : '';

        // Add nonce to Ui-Grid styles
         uicModule.run(['$templateCache', ($templateCache: ng.ITemplateCacheService) => {
            for (const tplName of ['ui-grid/ui-grid', 'ui-grid/uiGridMenu']) {
                let tplString: string = $templateCache.get(tplName);
                if (!tplString) continue;

                tplString = tplString.replace('<style ui-grid-style', `<style ${nonceAttr} ui-grid-style`);
                $templateCache.put(tplName, tplString);
            };
        }]);
    }

    $(() => {
        angular.bootstrap(document.getElementById("uic"), ["uic"]);
    });
}
