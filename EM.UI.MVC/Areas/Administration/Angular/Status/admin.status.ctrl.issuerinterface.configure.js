(function () {
    'use strict';
    angular.module("admin.status").controller("statusIssuerIntConfigModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "issuerProfile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, issuerProfile) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.issuerProfile = issuerProfile;
        me.enableLookahead = me.issuerProfile.enableExportLookbackAhead;
        me.useDates = 'defaultDates';        
        me.importScheduleName = me.issuerProfile.importScheduleName;
        me.importFrequency = me.issuerProfile.importScheduleFrequency;
        me.importScheduleStart = me.issuerProfile.importScheduleStart;
        me.importScheduleEnd = me.issuerProfile.importScheduleEnd;
        me.exportScheduleName = me.issuerProfile.exportScheduleName;
        me.exportFrequency = me.issuerProfile.exportScheduleFrequency;
        me.exportScheduleStart = me.issuerProfile.exportScheduleStart;
        me.exportScheduleEnd = me.issuerProfile.exportScheduleEnd;

        if (me.issuerProfile.releaseLookbackDays > 0 || me.issuerProfile.releaseLookForwardDays > 0) {
            me.useDates = 'specificDates';

            var lookBack = GetDurationIntervalForDisplay(me.issuerProfile.releaseLookbackDays);
            me.lookbackduration = lookBack.duration;
            me.lookbackinterval = lookBack.interval;

            var lookForward = GetDurationIntervalForDisplay(me.issuerProfile.releaseLookForwardDays);
            me.lookforwardduration = lookForward.duration;
            me.lookforwardinterval = lookForward.interval;
        }

        me.duration = [];
        for (var value = 1; value <= 100; value++) {
            me.duration.push(value);
        }

        me.ok = function () {
            var returnObj = {};

            if (me.useDates === 'defaultDates') {
                me.issuerProfile.releaseLookbackDays = 0;
                me.issuerProfile.releaseLookForwardDays = 0;
            }
            else {
                me.issuerProfile.releaseLookbackDays = GetDurationIntervalForSave(me.lookbackduration, me.lookbackinterval);
                me.issuerProfile.releaseLookForwardDays = GetDurationIntervalForSave(me.lookforwardduration, me.lookforwardinterval);
            }

            if (typeof (me.issuerProfile.importScheduleStart.toZonelessString) === typeof (Function))
                me.issuerProfile.importScheduleStart = me.importScheduleStart.toZonelessString();
            if (typeof (me.issuerProfile.exportScheduleStart.toZonelessString) === typeof (Function))
                me.issuerProfile.exportScheduleStart = me.exportScheduleStart.toZonelessString();


            returnObj.profile = me.issuerProfile;
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function() {
            $uibModalInstance.dismiss();
        }

        function GetDurationIntervalForDisplay(days) {
            var result = {};
            result.duration = days;
            result.interval = 'D';
            if (days > 0) {
                if (days >= 365) {
                    if ((days % 365) == 0) {
                        result.duration = days / 365;
                        result.interval = 'Y';
                    }
                    else if ((days % 30) == 0) {
                        result.duration = days / 30;
                        result.interval = 'M';
                    }
                    else if ((days % 7) == 0) {
                        result.duration = days / 7;
                        result.interval = 'W';
                    }
                } else if (days >= 30) {
                    if ((days % 30) == 0) {
                        result.duration = days / 30;
                        result.interval = 'M';
                    }
                    else if ((days % 7) == 0) {
                        result.duration = days / 7;
                        result.interval = 'W';
                    }
                } else if (days >= 7) {
                    if ((days % 7) == 0) {
                        result.duration = days / 7;
                        result.interval = 'W';
                    }
                }
            }
            return result;
        }

        function GetDurationIntervalForSave(duration, interval) {
            var days = duration;

            switch (interval) {
                case 'Y':
                    days = duration * 365;
                    break;

                case 'M':
                    days = duration * 30;
                    break;

                case 'W':
                    days = duration * 7;
                    break;

                default:
                    days = duration;
                    break;
            }
            return days;
        }
    }

})();