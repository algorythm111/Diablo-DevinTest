(function() {
    angular.module("uic").service('uiAlertsService', svcFn);

    function svcFn() {
        var me = this;

        me.alerts = [];

        me.addNew = function (event, eventItem, errorMessage) {
            var alert = {};
            switch (event) {
                case "info":
                case "saving":
                    alert.type = "info";
                    alert.message = errorMessage === undefined ? "Saving..." : errorMessage;
                    break;
                case "saved":
                case "success":
                    alert.type = "success";
                    alert.message = errorMessage === undefined ?  eventItem + " saved successfully..." : errorMessage;
                    break;
                case "validation":
                    alert.type = "danger";
                    alert.message = errorMessage === null ? "Validation error " : errorMessage;
                    break;
                case "error":
                default:
                    alert.type = "danger";
                    alert.message = errorMessage === null ? "Error saving " + eventItem : errorMessage;
                    break;
            }
            me.alerts.push(alert);
        }

        me.clearAndSaving = function(){
            me.clearAlerts();
            me.addNew("saving");
        }

        me.clearAndError = function (eventItem, errorMsg) {
            me.clearAlerts();
            me.addNew("error", eventItem, errorMsg);
        }

        me.clearAndErrors = function(eventItem, errorMsgs) {
            me.clearAlerts();
            if (errorMsgs.length > 0) {
                errorMsgs.forEach(function(errorMsg) {
                    me.addNew("error", eventItem, errorMsg);
                });
            }
        }

        me.clearAndSuccess = function (eventItem) {
            me.clearAlerts();
            me.addNew("saved", eventItem);
        }

        me.addNewAlert = function(alert) {
            me.alerts.push(alert);
        }

        me.closeAlert = function(index) {
            me.alerts.splice(index, 1);
        }

        me.clearAlerts = function() {
            me.alerts.splice(0, me.alerts.length);
        }

        me.createSavingAlert = function() {
            var alert = {
                type: "info",
                message: "Saving changes..."
            }
            me.addNewAlert(alert);
        }

        me.createSavedAlert = function () {
            var alert = {
                type: "success",
                message: "Saved Successfully."
            }
            me.alerts.push(alert);
        }

        me.createErrorAlert = function(response) {
            if (response.status === 500) {
                var alert = {};
                alert.type = "danger";
                alert.message = "Error while saving.";
                me.alerts.push(alert);
            } else {
                if (angular.isDefined(response.data)) {
                    response.data.errors.forEach(function (item) {
                        var alert = {};
                        alert.type = "danger";
                        alert.message = item;
                        me.alerts.push(alert);
                    });
                } else {
                    var singlealert = {};
                    singlealert.type = "danger";
                    singlealert.message = response;
                    me.alerts.push(singlealert);
                }
                
            }
        }

        me.createWarningAlerts = function (warningList) {

            warningList.forEach(function (warning) {
                var alert = {};
                alert.type = "warning";
                alert.message = warning;
                me.alerts.push(alert);
            });
        }
    }
})();