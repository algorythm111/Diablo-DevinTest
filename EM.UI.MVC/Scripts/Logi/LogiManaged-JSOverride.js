//This script should not be converted into Angular as this will not be used by EM and only this code will used in Logi App Styling JS Override file only.
/*If you are ever making change to the code to this file, please check-in that code in "EM.UI.MVC" solution on file "LogiManaged-JSOverride.js". We are tracking changes & source control via EM solution & git.*/
$(document).ready(function () {
    dundas.context.ready(() => {
        window.dundas.context.ready(function () {
            if (dundas.context.currentSession != null && dundas.context.currentSession.seatKind === 'PowerUser') {
                $("#mainMenu-header #mainMenu-searchContainer").hide();
                $("#mainMenu-content #listMenuHome").hide();
                $("#mainMenu-content #listMenuData").hide();
                $("#mainMenu-footer").hide();
                if (window.dundas.context._currentPage == 'Home/') {
                    $("#title section h1").hide();
                }
            }
            let handleProviderChange = function (providerId) {
                if (providerId == dundas.constants.STANDARD_EXCEL_EXPORT_PROVIDER_ID) {
                    let element = $('#parameterValuesLocationSetting')[0]; // Get the DOM element
                    element.style.display = 'block';
                    $('#' + dundas.constants.EXCEL_INCLUDE_PARAMETERS_ID.toUpperCase()).prop("checked", true);
                }
            }

            let viewService = dundas.context.getService("ViewService");
            $(viewService).bind(viewService.constants.DialogShownEventName, function () {
                // Bind to export dialog opening
                if (this.currentDialogShown.contents[0].id == dundas.controls.ExportDialogConstants.dialogId) {
                    //Note the Key value hard coded here remain as is for now since Dundas team confirmed this id value will not change with migration.
                    //We need to find a way to avoid this hard coding of guid for later.
                    if (dundas.context.currentSession.customAttributes.find(({ key }) => key === "b41a3ee0-d7bf-4729-a225-8783bcf4ed04") != undefined) {
                        let showReportParameters = dundas.context.currentSession.customAttributes.find(({ key }) => key === "b41a3ee0-d7bf-4729-a225-8783bcf4ed04").value._singleValue == '1';
                        let providerSelect = $(this.currentDialogShown.contents).find(dundas.controls.ExportDialogConstants.providerListId);
                        $(this.currentDialogShown).bind(dundas.controls.ExportDialogConstants.providerReadyEventName, function () {
                            if (showReportParameters) {
                                console.log(showReportParameters);
                                handleProviderChange(providerSelect.val());
                            }
                        });
                    }
                }
            });
        });
    });
});