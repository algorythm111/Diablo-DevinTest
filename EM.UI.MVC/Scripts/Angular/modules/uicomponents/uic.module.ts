module uic {
    export const modulePath = "/em/Scripts/Angular/modules/uicomponents";

    const modules = [
        "jcs-autoValidate",
        "ngAnimate",
        "ngMaterial",
        "treasure-overlay-spinner",
        "ui.grid",
        "ui.grid.selection",
        "ui.grid.moveColumns",
        "ui.grid.edit",
        "ngTouch",
        "ui.sortable",
        "ui.bootstrap",
        "ui.grid.exporter",
        "ui.grid.infiniteScroll",
        "LocalStorageModule",
        "ngStorage",
        "ui.grid.resizeColumns",
        "long2know", // this is the multiselect module
        "ngStorage",
        "angular-confirm",
        "pendo",
        "ui.grid.draggable-rows"
    ];

    export const uicModule = angular.module("uic", modules);

    const nonce = (document.querySelector('meta[name="CSP_NONCE"]') as HTMLMetaElement)?.content;
    if (nonce) {
        // add current nonce to mdTheme
        var nonceAttr = nonce ? `nonce="${nonce}"` : '';
        uicModule.config(["$mdThemingProvider", $mdThemingProvider => $mdThemingProvider.setNonce(nonce)]);

        // Add nonce to Ui-Grid styles
        uicModule.run(($templateCache: ng.ITemplateCacheService) => {
            for(const tplName of ['ui-grid/ui-grid', 'ui-grid/uiGridMenu']) {
                let tplString: string = $templateCache.get(tplName);
                if (!tplString) continue;

                tplString = tplString.replace('<style ui-grid-style', `<style ${nonceAttr} ui-grid-style`);
                $templateCache.put(tplName, tplString);
            };
        });
    }

    $(() => {
        angular.bootstrap(document.getElementById("uic"), ["uic"]);
    });
}
