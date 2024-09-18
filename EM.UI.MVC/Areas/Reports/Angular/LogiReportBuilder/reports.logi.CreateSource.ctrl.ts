(function () {

    angular.module("reports").controller("logiCreateSourceController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$localStorage"];
    function ctrlFn(reportSvc, $localStorage) {

        let ctrl = this;
        var url = null;
        ctrl.reportService = reportSvc;
        let addEntityobserver = null;
        let selectConnectionobserver = null;
        let initialLoad = true;

        reportSvc.isInitialized.initialized = false;
        url = $localStorage["LogiDiscoveryURL"];
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getLogiDataDiscoveryToken().then((result) => { // getToken function uses the Trusted Access API
                    return {
                        access_token: result.data,
                        expires_in: $localStorage["LogiSessionTimeout"],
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
            if (initialLoad) {
                setTimeout(() => {
                    var addEntityBtn = document.querySelector('[data-testid="add-entities-button"]');
                    if (addEntityBtn) {
                        addEntityBtn.addEventListener("click", (e) => {
                            addEntityobserver = observeDOMChanges(onAddEntityDOMChange);
                        });
                    }

                    var srcName = document.getElementById('source-name') as HTMLInputElement;
                    if (srcName && (srcName.value == 'Untitled Source')) {
                        srcName.value = 'testing';
                    }
                }, 20);
            }
        }

        function loadEntityCreation() {
            var addEntityFromDataConnection = document.querySelector('[data-testid="add-entity-from-connection"]') as HTMLElement;
            if (addEntityFromDataConnection) {
                addEntityFromDataConnection.click();
                var connectionDropdown = document.querySelector('[data-testid="connection-select"]') as HTMLElement;
                selectConnectionobserver = observeDOMChanges(onConnectionDOMChange);
                connectionDropdown.removeAttribute('disabled'); 
                connectionDropdown.click();
                
            }
        }

        function selectEntitySource() {
            var managedConnection = document.querySelector('[data-testid="target-item-Managed"]') as HTMLElement;
            if (managedConnection) {
                managedConnection.click();
                var connectionDropdown = document.querySelector('[data-testid="connection-select"]') as HTMLElement;
                connectionDropdown.setAttribute('disabled', 'true'); 
            }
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
