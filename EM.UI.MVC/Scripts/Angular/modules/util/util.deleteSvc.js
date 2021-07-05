(function () {
    angular.module("util").factory('deleteService', dlSvc);

    dlSvc.$inject = ["$confirm", "$q"];

    // Implements util.interfaces.IDeleteService
    function dlSvc($confirm, $q) {
        return {
            confirmAndDelete: function (message, size, items, itemsName, vm, initialized, uiAlertsSvc, action, params, callback) {
                if (items.length > 0) {
                    $confirm(
                        { text: message },
                        { size: size })
                        .then(function () {
                            uiAlertsSvc.clearAlerts();
                            initialized = false;
                            uiAlertsSvc.addNewAlert({
                                type: "info",
                                message: "Deleting " + items.length + " " + itemsName + "."
                            });
                            var deletePromises = [];
                            items.forEach(function (row) {
                                if (params)
                                    var deletePromise = action
                                        .apply(window, _.map(params, function (item) { return row[item]; }));
                                else
                                    var deletePromise = action(row.id);
                                deletePromises.push(deletePromise);
                            });

                            $q.all(deletePromises)
                                .then(function (results) {
                                    uiAlertsSvc.clearAlerts();
                                    var deletedCount = 0;
                                    results.forEach(function (result) {
                                        if (result.successful) {
                                            deletedCount += 1;
                                        }
                                    });
                                    items = []; // setting items to [] does not make selected rows back to [], leave it here for now
                                    var alert = deletedCount === results.length
                                        ? {
                                            type: "success",
                                            message: "Deleted selected " + itemsName + "."
                                        }
                                        : {
                                            type: "warning",
                                            message: "Unable to delete all " + itemsName + "."
                                        };
                                    uiAlertsSvc.addNewAlert(alert);
                                    initialized = true;
                                    vm.reloadData();

                                    if (angular.isFunction(callback)) {
                                        callback(deletedCount === results.length);
                                    }
                                });
                        });
                }
            },

            delete: function (items, itemsName, vm, uiAlertsSvc, action) {
                if (items.length > 0) {
                    uiAlertsSvc.clearAlerts();
                    uiAlertsSvc.addNewAlert({
                        type: "info",
                        message: "Deleting " + items.length + " " + itemsName + "."
                    });
                    var deletePromises = [];
                    items.forEach(function (row) {
                        deletePromises.push(action(row.id));
                    });

                    $q.all(deletePromises)
                        .then(function (results) {
                            uiAlertsSvc.clearAlerts();
                            var deletedCount = 0;
                            results.forEach(function (result) {
                                if (result.successful) {
                                    deletedCount += 1;
                                }
                            });
                            var alert = deletedCount === results.length
                                ? {
                                    type: "success",
                                    message: "Deleted selected " + itemsName + "."
                                }
                                : {
                                    type: "warning",
                                    message: "Unable to delete all " + itemsName + "."
                                };
                            uiAlertsSvc.addNewAlert(alert);
                            vm.reloadData();
                        });
                }
            },
            spliceConfirmAndDelete: function (message, size, list, index, count) {
                $confirm(
                    { text: message },
                    { size: size })
                    .then(function () {
                        return list.splice(index, count);
                    });
            }
        };
    }

})();