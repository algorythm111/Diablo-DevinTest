(function () {

    angular.module("reports").controller("logiCreateSourceController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$localStorage"];
    function ctrlFn(reportSvc, $localStorage) {

        let ctrl = this;
        var url = null;
        ctrl.reportService = reportSvc;
        let addEntityobserver = null;
        let selectConnectionobserver = null;
        let selectFolderobserver = null;
        let entityDropdownobserver = null;
        let initialLoad = true;
        let callFromAddEntity = false;

        reportSvc.isInitialized.initialized = false;
        url = $localStorage["LogiDiscoveryURL"];
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getLogiDataDiscoveryToken().then((result) => { // getToken function uses the Trusted Access API
                    return {
                        access_token: result.data,
                        expires_in: $localStorage["LogiTokenTimeout"],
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

        function addHelp() {
            const tooltip = document.getElementById('helpTooltip');
            const tooltipText = document.getElementById('tooltipText');

            const helpTargets = [
                {
                    selector: 'h1',
                    helpText: 'Define basic information about this data source.',
                },
                {
                    selector: '[data-testid="collapsible-container-heading"]',
                    helpText: 'Add and edit the unique Name and optional Description of your source.',
                }
            ];

            // Show tooltip on mouseenter
            helpTargets.forEach(target => {
                const element = document.querySelector(target.selector);
                if (element) {
                    element.addEventListener('mouseenter', function (event) {
                        tooltipText.innerText = target.helpText;
                        tooltip.style.display = 'block';

                        // Position the tooltip below the element
                        const rect = element.getBoundingClientRect();
                        tooltip.style.left = rect.left + 'px';
                        tooltip.style.top = (rect.bottom + window.scrollY + 5) + 'px'; // Adjust position
                        tooltip.style.maxWidth = '400px';
                        tooltip.style.opacity = '1'; // Show tooltip
                    });

                    element.addEventListener('mouseleave', function () {
                        tooltip.style.display = 'none'; // Hide tooltip
                        tooltip.style.opacity = '0'; // Fade out
                    });
                }
            });
        };



        function sourceEditorReady() {
            if (initialLoad) {
                setTimeout(() => {
                    addHelp();
                    var addEntityBtn = document.querySelector('[data-testid="add-entities-button"]');
                    if (addEntityBtn) {
                        addEntityBtn.addEventListener("click", (e) => {
                            addEntityobserver = observeDOMChanges(onAddEntityDOMChange);
                        });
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
                var selectFolder = document.querySelector('.zdView-Input .zd-input') as HTMLElement;
                if (selectFolder) {
                    selectFolder.addEventListener("click", (e) => {
                        selectFolderobserver = observeDOMChanges(onSelectFolderDOMChange);
                    });
                    callFromAddEntity = true;
                    setTimeout(() => { selectFolder.click(); }, 800);
                    
                }
            }
        }

        // This Handles selecting the Custom Data sources by defualt when user enter the entity creation page.
        function loadSelectFolderPopup() {
            var folderList = document.querySelectorAll('.bp3-tree-root li');
            folderList.forEach(item => {
                if (item.textContent.includes('Data Connectors')) {
                    item.remove();
                }
            });

            if (callFromAddEntity) {
                const dataCubeFolder = folderList[0] as HTMLElement;
                const caret = dataCubeFolder.querySelector('.bp3-tree-node-caret') as HTMLElement;
                caret.click();
                const labels = document.querySelectorAll('.bp3-tree-node-label');

                // Find the one that contains the text "Custom Data Sources"
                const customDataSourceElement = Array.from(labels).find(label => label.textContent.trim() === 'Custom Data Sources') as HTMLElement;
                customDataSourceElement.click();
                const apply = document.querySelector('[data-testid="folder-select-select-button"]') as HTMLElement;
                apply.click();
                callFromAddEntity = false;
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

        // Callback function to handle select folder click DOM changes
        function onSelectFolderDOMChange(mutations) {
            for (let mutation of mutations) {
                if (mutation.addedNodes.length) {
                    var folderList = document.querySelectorAll('.bp3-tree-root li');
                    if (folderList && folderList.length > 0) {
                        // Stop observing after options are found
                        selectFolderobserver.disconnect();
                        loadSelectFolderPopup();
                        return;
                    }
                    else {
                        // Added retrace mechanism - if the popup opens with empty data close the popup and retry opening popup in 400 milliseconds.
                        selectFolderobserver.disconnect();
                        var popupCancel = document.querySelector('[data-testid="folder-select-cancel-button"]') as HTMLElement;
                        if (popupCancel)
                            popupCancel.click();
                        var selectFolder = document.querySelector('.zdView-Input .zd-input') as HTMLElement;
                        if (selectFolder)
                            setTimeout(() => { selectFolder.click(); }, 400);
                        break;
                    }
                }
            }
        }

    }
})();
