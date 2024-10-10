//This script should not be converted into Angular as this will not be used by EM and only this code will used in Logi App Styling JS Override file only.
/*If you are ever making change to the code to this file, please check-in that code in "EM.UI.MVC" solution on file "LogiManaged-JSOverride.js". We are tracking changes & source control via EM solution & git.*/
$(document).ready(function () {
    dundas.context.ready(() => {
        window.dundas.context.ready(function () {
            if (dundas.context.currentSession != null && dundas.context.currentSession.seatKind === 'PowerUser') {
                let element = document.getElementById('applicationCore-mainMenu');
                element.style.display = 'none';
                //$("#rightDockbarContainer div.dockable-area-expanded-area div.dockable-content-container div.fileExplorer div.explorer div.childList div.node:contains('Dashboards')").hide();
                $("#rightDockbarContainer div.dockable-area-expanded-area div.dockable-content-container div.fileExplorer div.explorer div.childList div.node:contains('Reports')").hide();
                //Hiding the "Take me home" and 3 dots button for power user and when current page is error page.
                if (window.dundas.context._currentPage == 'Error/') {
                    $("#fatalError-container div.buttonContainer").hide();
                    //Below code can be update to reframe the error message on the screen.
                    //$("#fatalError-container .fatalError-messageTitle")[0].innerHTML = "Error occured, please retry. <br/><br/>" + $("#fatalError-container .fatalError-messageTitle")[0].innerHTML;
                }
            }
            var handleProviderChange = function (providerId) {
                if (providerId == dundas.constants.STANDARD_EXCEL_EXPORT_PROVIDER_ID) {
                    var element = $('#parameterValuesLocationSetting')[0]; // Get the DOM element
                    element.style.display = 'block';
                    $('#' + dundas.constants.EXCEL_INCLUDE_PARAMETERS_ID.toUpperCase()).prop("checked", true);
                }
            }

            var viewService = dundas.context.getService("ViewService");
            $(viewService).bind(viewService.constants.DialogShownEventName, function () {
                // Bind to export dialog opening
                if (this.currentDialogShown.contents[0].id == dundas.controls.ExportDialogConstants.dialogId) {
                    //Note the Key value hard coded here remain as is for now since Dundas team confirmed this id value will not change with migration.
                    //We need to find a way to avoid this hard coding of guid for later.
                    if (dundas.context.currentSession.customAttributes.find(({ key }) => key === "b41a3ee0-d7bf-4729-a225-8783bcf4ed04") != undefined) {
                        var showReportParameters = dundas.context.currentSession.customAttributes.find(({ key }) => key === "b41a3ee0-d7bf-4729-a225-8783bcf4ed04").value._singleValue == '1';
                        var providerSelect = $(this.currentDialogShown.contents).find(dundas.controls.ExportDialogConstants.providerListId);
                        $(this.currentDialogShown).bind(dundas.controls.ExportDialogConstants.providerReadyEventName, function () {
                            if (showReportParameters) {
                                console.log(showReportParameters);
                                handleProviderChange(providerSelect.val());
                            }
                        });
                    }
                }
            });

            //Diego's code changes to hide check-in button on My Project of power user.
            try {
                var parentProjectID = window.dundas.context.baseViewService.currentView.control.projectId;
            } catch (error) {
                console.error("Error accessing baseViewService or currentView:", error);
            }
            try {
                var fileSystemService = window.dundas.context.getService("FileSystemService");
                fileSystemService = new dundas.filesystem.FileSystemService();
            } catch (error) {
                console.error("Error accessing FileSystemService:", error);
            }
            try {
                var projectId = parentProjectID;

                fileSystemService.getEntryById(projectId)
                    .then(function (entry) {
                        try {
                            if (entry.friendlyName == "My Project") {
                                const toolbar = dundas.context.getService("ViewService").toolbar;
                                const checkinItem = toolbar.toolbarItems.find(toolbarItem => toolbarItem.command.caption == "Check In");
                                toolbar.removeToolbarItem(checkinItem);
                                toolbar.resetPosition();
                            }
                        } catch (error) {
                            console.error("Error modifying toolbar:", error);
                        }
                    })
                    .catch(function (error) {
                        console.error("Error fetching entry by ID:", error);
                    });
            } catch (error) {
                console.error("General error in FileSystemService or project handling:", error);
            }

        });
    });
});