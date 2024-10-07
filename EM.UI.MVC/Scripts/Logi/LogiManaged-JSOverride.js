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
                    //Note the Key value hard coded here will be modified to a generic field and not hard coded based on LOGIDEVNG in next migration.
                    var showReportParameters = dundas.context.currentSession.customAttributes.find(({ key }) => key === "b41a3ee0-d7bf-4729-a225-8783bcf4ed04").value._singleValue == '1';
                    var providerSelect = $(this.currentDialogShown.contents).find(dundas.controls.ExportDialogConstants.providerListId);
                    $(this.currentDialogShown).bind(dundas.controls.ExportDialogConstants.providerReadyEventName, function () {
                        if (showReportParameters) {
                            console.log(showReportParameters);
                            handleProviderChange(providerSelect.val());
                        }
                    });
                }
            });
        });
    });
});