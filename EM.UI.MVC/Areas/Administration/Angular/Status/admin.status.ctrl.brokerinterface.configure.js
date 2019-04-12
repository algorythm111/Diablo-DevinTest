(function () {
    'use strict';
    angular.module("admin.status").controller("statusBrokerIntConfigModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "brokerProfile", "modalAlertService"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, brokerProfile, modalAlertService) {

        modalAlertService.clearAlerts();

        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.brokerProfile = brokerProfile;
        me.enableLookahead = me.brokerProfile.enableRsReleaseLookbackAheadConfiguration;
        me.useDates = 'defaultDates';
        me.initialized = false;
        me.hasOptionalFiles = false;
        me.newFilter = { name: '', filterType: 'Exclude', isEnabled: true, filterCategory: 'ParticipantBranch', selectedValues:[] };
        me.optionsParticipantBranch = [];
        me.optionsParticipantCompensationSource = [];
        me.optionsParticipantDepartment = [];
        me.optionsParticipantSection = [];
        me.optionsParticipantSecurityHolderCategory = [];
        me.optionsParticipantSubsidiary = [];
        me.optionsParticipantUserCode1 = [];
        me.optionsParticipantUserCode2 = [];
        me.optionsParticipantUserCode3 = [];
        me.optionsParticipantUserCode4 = [];
        me.optionsParticipantUserCode5 = [];
        me.optionsParticipantUserCode6 = [];
        me.optionsParticipantUserCode7 = [];
        me.optionsParticipantUserCode8 = [];
        me.optionsParticipantUserCode9 = [];
        me.optionsParticipantUserCode10 = [];
        me.optionsStockOptionPlan = [];
        me.alertsService = modalAlertService;

        me.optionsGrantAwardType = [
            'ISO-Incentive Stock Options',
            'NQSO-Nonqualified Stock Options',
            'CSAR-Cash-Settled Stock Appreciation Rights',
            'SSAR-Stock-Settled Stock Appreciation Rights',
            'RSA-Restricted Award Shares',
            'RSP-Restricted Stock Purchase',
            'RSU-Restricted Stock Units',
            'PSU-Performance Stock Units',
            'PSS-Performance Award Shares',
            'PNQ-Performance Nonqualified Stock Options',
            'CRSU-Cash-Settled Restricted Stock Units',
            'CPSU-Cash-Settled Performance Stock Units'
        ];

        me.optionsGrantAwardLabel = [];

        // check for optional files
        me.brokerProfile.exportFileDefinitions.forEach(function(item) {
            if (item.isOptional) {
                me.hasOptionalFiles = true;
            }
        });

        var promises = [];
        var pptPromise = me.statusGateway.getParticipantLookupOptions();
        var planPromise = me.statusGateway.getPlans();
        var awardPromise = me.statusGateway.getAwardOptions();

        promises.push(pptPromise);
        promises.push(planPromise);
        promises.push(awardPromise);

        $q.all(promises)
            .then(function (results) {

                var branches = gatewaySvc.propToArray(results[0].branches);
                branches.forEach(function(item) {
                    me.optionsParticipantBranch.push(item.value);
                });

                var compensationSources = gatewaySvc.propToArray(results[0].compensationSources);
                compensationSources.forEach(function (item) {
                    me.optionsParticipantCompensationSource.push(item.value);
                });

                var departments = gatewaySvc.propToArray(results[0].departments);
                departments.forEach(function (item) {
                    me.optionsParticipantDepartment.push(item.value);
                });

                var sections = gatewaySvc.propToArray(results[0].sections);
                sections.forEach(function (item) {
                    me.optionsParticipantSection.push(item.value);
                });

                var securityHolderCategories = gatewaySvc.propToArray(results[0].securityHolderCategories);
                securityHolderCategories.forEach(function (item) {
                    me.optionsParticipantSecurityHolderCategory.push(item.value);
                });

                var subsidiaries = gatewaySvc.propToArray(results[0].subsidiaries);
                subsidiaries.forEach(function (item) {
                    me.optionsParticipantSubsidiary.push(item.value);
                });

                var userCodes = gatewaySvc.propToArray(results[0].userCodes);

                var userCode1 = userCodes[0].value.split(',');
                for (var i = 0; i < userCode1.length; i++) 
                    me.optionsParticipantUserCode1.push(userCode1[i]);

                var userCode2 = userCodes[1].value.split(',');
                for (var i = 0; i < userCode2.length; i++)
                    me.optionsParticipantUserCode2.push(userCode2[i]);

                var userCode3 = userCodes[2].value.split(',');
                for (var i = 0; i < userCode3.length; i++)
                    me.optionsParticipantUserCode3.push(userCode3[i]);

                var userCode4 = userCodes[3].value.split(',');
                for (var i = 0; i < userCode4.length; i++)
                    me.optionsParticipantUserCode4.push(userCode4[i]);

                var userCode5 = userCodes[4].value.split(',');
                for (var i = 0; i < userCode5.length; i++)
                    me.optionsParticipantUserCode5.push(userCode5[i]);

                var userCode6 = userCodes[5].value.split(',');
                for (var i = 0; i < userCode6.length; i++)
                    me.optionsParticipantUserCode6.push(userCode6[i]);

                var userCode7 = userCodes[6].value.split(',');
                for (var i = 0; i < userCode7.length; i++)
                    me.optionsParticipantUserCode7.push(userCode7[i]);

                var userCode8 = userCodes[7].value.split(',');
                for (var i = 0; i < userCode8.length; i++)
                    me.optionsParticipantUserCode8.push(userCode8[i]);

                var userCode9 = userCodes[8].value.split(',');
                for (var i = 0; i < userCode9.length; i++)
                    me.optionsParticipantUserCode9.push(userCode9[i]);

                var userCode10 = userCodes[9].value.split(',');
                for (var i = 0; i < userCode10.length; i++)
                    me.optionsParticipantUserCode10.push(userCode10[i]);

                results[1].data.forEach(function (item) {
                    me.optionsStockOptionPlan.push(item);
                });

                var labels = gatewaySvc.propToArray(results[2].awardLabels);
                labels.forEach(function (item) {
                    me.optionsGrantAwardLabel.push(item.value);
                });

                me.initialized = true;
            });

        if (me.brokerProfile.releaseLookbackDays > 0 || me.brokerProfile.releaseLookForwardDays > 0) {
            me.useDates = 'specificDates';
        }

        me.getOptionsSet = function (category) {
            if (category === 'ParticipantBranch') {
                return me.optionsParticipantBranch;
            }
            if (category === 'ParticipantCompensationSource') {
                return me.optionsParticipantCompensationSource;
            }
            if (category === 'ParticipantDepartment') {
                return me.optionsParticipantDepartment;
            }
            if (category === 'ParticipantSection') {
                return me.optionsParticipantSection;
            }
            if (category === 'ParticipantSecurityHolderCategory') {
                return me.optionsParticipantSecurityHolderCategory;
            }
            if (category === 'ParticipantSubsidiary') {
                return me.optionsParticipantSubsidiary;
            }
            if (category === 'ParticipantUserCode1') {
                return me.optionsParticipantUserCode1;
            }
            if (category === 'ParticipantUserCode2') {
                return me.optionsParticipantUserCode2;
            }
            if (category === 'ParticipantUserCode3') {
                return me.optionsParticipantUserCode3;
            }
            if (category === 'ParticipantUserCode4') {
                return me.optionsParticipantUserCode4;
            }
            if (category === 'ParticipantUserCode5') {
                return me.optionsParticipantUserCode5;
            }
            if (category === 'ParticipantUserCode6') {
                return me.optionsParticipantUserCode6;
            }
            if (category === 'ParticipantUserCode7') {
                return me.optionsParticipantUserCode7;
            }
            if (category === 'ParticipantUserCode8') {
                return me.optionsParticipantUserCode8;
            }
            if (category === 'ParticipantUserCode9') {
                return me.optionsParticipantUserCode9;
            }
            if (category === 'ParticipantUserCode10') {
                return me.optionsParticipantUserCode10;
            }
            if (category === 'StockOptionPlan') {
                return me.optionsStockOptionPlan;
            }
            if (category === 'GrantAwardType') {
                return me.optionsGrantAwardType;
            }
            if (category === 'GrantAwardLabel') {
                return me.optionsGrantAwardLabel;
            }
        }

        me.filterCategoryOptions = [
            { id: 'ParticipantBranch', value: 'Participant - Branch' },
            { id: 'ParticipantCompensationSource', value: 'Participant - Compensation Source' },
            { id: 'ParticipantDepartment', value: 'Participant - Department' },
            { id: 'ParticipantSection', value: 'Participant - Section' },
            { id: 'ParticipantSecurityHolderCategory', value: 'Participant - Security Holder Category' },
            { id: 'ParticipantSubsidiary', value: 'Participant - Subsidiary' },
            { id: 'ParticipantUserCode1', value: 'Participant - User Code 1' },
            { id: 'ParticipantUserCode2', value: 'Participant - User Code 2' },
            { id: 'ParticipantUserCode3', value: 'Participant - User Code 3' },
            { id: 'ParticipantUserCode4', value: 'Participant - User Code 4' },
            { id: 'ParticipantUserCode5', value: 'Participant - User Code 5' },
            { id: 'ParticipantUserCode6', value: 'Participant - User Code 6' },
            { id: 'ParticipantUserCode7', value: 'Participant - User Code 7' },
            { id: 'ParticipantUserCode8', value: 'Participant - User Code 8' },
            { id: 'ParticipantUserCode9', value: 'Participant - User Code 9' },
            { id: 'ParticipantUserCode10', value: 'Participant - User Code 10' },
            { id: 'StockOptionPlan', value: 'Stock Option Plan' },
            { id: 'GrantAwardType', value: 'Grant - Award Type' },
            { id: 'GrantAwardLabel', value: 'Grant - Award Label' },
            { id: 'GrantDateRange', value: 'Grant - Date Range' }
        ];

        me.deleteFilter = function(index) {
            me.alertsService.clearAlerts();
            var alert = {};

            me.brokerProfile.connectorDataFilters.splice(index, 1);
            alert.type = "success";
            alert.message = "Filter removed from Current list.  Click Save to complete.";
            me.alertsService.addNewAlert(alert);
        }

        me.addFilter = function() {
            me.alertsService.clearAlerts();
            var alert = {};
            var filt = { name: '', filterType: 'Exclude', isEnabled: true, filterCategory: 'ParticipantBranch', selectedValues: [] };
            filt.name = me.newFilter.name;
            filt.filterType = me.newFilter.filterType;
            filt.isEnabled = me.newFilter.isEnabled;
            filt.filterCategory = me.newFilter.filterCategory;
            filt.selectedValues = me.newFilter.selectedValues;
            filt.startDate = me.newFilter.startDate;
            filt.endDate = me.newFilter.endDate;
            me.brokerProfile.connectorDataFilters.unshift(filt);

            me.newFilter.name = '';
            me.newFilter.filterType = 'Exclude';
            me.newFilter.isEnabled = true;
            me.newFilter.filterCategory = "ParticipantBranch";
            me.newFilter.selectedValues = [];

            alert.type = "success";
            alert.message = "New Filter added to Current list.  Click Save to complete.";
            me.alertsService.addNewAlert(alert);
        }

        me.changeFilterType = function () {
            me.newFilter.selectedValues = [];
        }

        me.ok = function () {
            var returnObj = {};
            if (me.useDates === 'defaultDates') {
                me.brokerProfile.releaseLookbackDays = 0;
                me.brokerProfile.releaseLookForwardDays = 0;
            }

            if (typeof (me.brokerProfile.importScheduleStart.toZonelessString) === typeof (Function))
                me.brokerProfile.importScheduleStart = me.brokerProfile.importScheduleStart.toZonelessString();
            if (typeof (me.brokerProfile.exportScheduleStart.toZonelessString) === typeof (Function))
                me.brokerProfile.exportScheduleStart = me.brokerProfile.exportScheduleStart.toZonelessString();
            returnObj.profile = me.brokerProfile;
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function() {
            $uibModalInstance.dismiss();
        }

    }

})();