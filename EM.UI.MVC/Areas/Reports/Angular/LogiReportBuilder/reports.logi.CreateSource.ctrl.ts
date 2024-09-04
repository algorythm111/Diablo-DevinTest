(function () {

    angular.module("reports").controller("logiCreateSourceController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService"];
    function ctrlFn(reportSvc, $scope, uiAlertsService) {

        let ctrl = this;
        var url = null;
        ctrl.reportService = reportSvc;

        reportSvc.isInitialized.initialized = false;
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getVDDTrustedAccessToken().then((result) => { // getToken function uses the Trusted Access API
                    url = result.logiVDDUrl;
                    return {
                        access_token: result.trustedAccessToken,
                        expires_in: result.expiringIn,
                    };
                });
            },
        },
            url,

        );
        getEmbedManagerPromise.then((embedManager) => {
            embedManager.createComponent("source-editor", {}).then(component => {
                // Select the HTML element where the component will be rendered
                const htmlElement = document.getElementById('CustomizeBIReport');

                // Render the component into the selected HTML element with specified dimensions
                component.render(htmlElement, { width: '100%', height: '100%' });

                component.addEventListener("composer-source-editor-ready", (e) => {
                    sourceEditorReady();
                });
            }).catch(error => {
                console.error('Error creating or rendering component:', error);
            });
        });

        reportSvc.isInitialized.initialized = true;
        document.addEventListener("DOMContentLoaded", function (event) { });

        function sourceEditorReady() {
            var srcName = document.querySelector('[data-testid="source-name"]') as HTMLInputElement;
            if (srcName && srcName.value == 'Untitled dashboard') {
                srcName.value = 'testing';
            }
        }
    }
})();
