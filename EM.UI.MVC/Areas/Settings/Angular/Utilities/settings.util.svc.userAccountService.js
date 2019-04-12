 (function () {
    angular.module("settings.util")
        .service("userAccountSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["userAccountGatewaySvc", "gatewaySvc"];

    function svcFn(userAccountGatewaySvc, gatewaySvc) {
        var me = this;

        //data structure for user account
        me.isInitialized = { initialized: false };
        me.options = {};

        //set validation context
        me.validationContext = {};
        me.validationContext.userSendNotificationForm = true;
        me.validationContext.isValid = function() {
            return me.validationContext.userSendNotificationForm;
        }

        //clear options if any
        clearOptions();

        // api calls

        //get user account details
        me.getuserAccountDetailList = function (pageSize, pageNum, filters, sort) {
            var promise = userAccountGatewaySvc.getuserAccountDetailListPromise(pageSize, pageNum, filters, sort);
            return promise;
        };

        //update user account details
        me.updateUserAccounts = function(dto) {
            var promise = userAccountGatewaySvc.updateUserAccountPromise(dto);
            return promise;
        };

        //rest user account password
        me.resetUserAccountPassword = function(dto) {
            var promise = userAccountGatewaySvc.resetUserAccountPasswordPromise(dto);
            return promise;
        };

        //get user account options
        me.getOptions = function () {
            var getOptionsPromise = userAccountGatewaySvc.getOptions();
            return getOptionsPromise;
        }

        //send notification
        me.sendNotification = function(dto) {
            var notificationPromise = userAccountGatewaySvc.sendNotification(dto);
            return notificationPromise;
        }

        //clear options
        function clearOptions() {
            me.options = {
                notificationTarget: []//,
                //statusFilter: []
            };
        }

        //load options
        me.loadDefaults = function () {
            var optionsPromise = me.getOptions();
            return optionsPromise;
        };

        //prop to array function
        me.propToArray = function(data) {
            return gatewaySvc.propToArray(data);
        };


    };
})();                       