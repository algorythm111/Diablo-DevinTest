(function () {

    angular.module("reports").controller("logiCreateSourceController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService"];
    function ctrlFn(reportSvc, $scope, uiAlertsService) {

        let ctrl = this;
        var url = null;
        ctrl.reportService = reportSvc;
        let addEntityobserver = null;
        let selectConnectionobserver = null;

        reportSvc.isInitialized.initialized = false;
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getVddTrustedAccessToken().then((result) => { // getToken function uses the Trusted Access API
                    url = result.logiVddUrl;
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

                const htmlElement = document.getElementById('CustomizeBIReport');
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
                setTimeout(() => {
                    var srcName = document.querySelector('[data-testid="source-name"]') as HTMLInputElement;
                    if (srcName && (srcName.value == 'Untitled dashboard')) {
                        srcName.value = 'testing';
                    }
                    var addEntityBtn = document.querySelector('[data-testid="add-entities-button"]');
                    addEntityBtn.addEventListener("click", (e) => {
                        addEntityobserver = observeDOMChanges(onAddEntityDOMChange);
                    });
                }, 20);

            }
        function loadEntityCreation() {
          //  var addEntityDropdown = document.querySelector('[data-testid="add-entity-menu"]');
          //  addEntityDropdown.setAttribute('visibility', 'hidden');
            var addEntityFromDataConnection = document.querySelector('[data-testid="add-entity-from-connection"]') as HTMLElement;
            if (addEntityFromDataConnection) {
                addEntityFromDataConnection.click();
                var connectionDropdown = document.querySelector('[data-testid="connection-select"]') as HTMLElement;
                selectConnectionobserver = observeDOMChanges(onConnectionDOMChange);
                connectionDropdown.click();
                connectionDropdown.setAttribute('disabled', 'true'); 
            }
        }

        function selectEntitySource() {
            var managedConnection = document.querySelector('[data-testid="target-item-Managed"]') as HTMLElement;
            managedConnection.click();
        }

        // Function to observe DOM changes
        function observeDOMChanges(callback) {
            var observer = new MutationObserver(callback);
            observer.observe(document.body, { childList: true, subtree: true });
            return observer;
        }

        // Callback function to handle Add Button DOM changes
        function onAddEntityDOMChange(mutations) {
            for (let mutation of mutations) {
                if (mutation.addedNodes.length) {
                    // Check if the options list or the popup is present
                    var optionsList = document.querySelector('[data-testid="add-entity-menu"]');
                    if (optionsList) {
                        // Stop observing after options are found
                        addEntityobserver.disconnect();
                        loadEntityCreation();
                        return;
                    }
                }
            }
        }

        // Callback function to handle Connections Dropdown DOM changes
        function onConnectionDOMChange(mutations) {
            for (let mutation of mutations) {
                if (mutation.addedNodes.length) {
                    // Check if the connections list or the popup is present
                    var connectionsList = document.querySelector('[data-testid="connection-select"]');
                    if (connectionsList) {
                        // Stop observing after connections are found
                        selectConnectionobserver.disconnect();
                        selectEntitySource();
                        return;
                    }
                }
            }
        }

    }
})();
