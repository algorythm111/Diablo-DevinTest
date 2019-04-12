(function () {
    angular.module("settings.util")
        .service("vestingTemplateSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["utilitiesMainSvc", "vestingTemplateGatewaySvc", "gatewaySvc", "$q"];

    function svcFn(utilitiesMainSvc, vestingTemplateGatewaySvc, gatewaySvc, $q) {
        var me = this;

        me.utilitiesMainService = utilitiesMainSvc;

        me.templateId = 0;
        me.templateDetail = {
            id: 0,
            scheduleName: '',
            description: '',
            isDefault: false,
            numberOfSegments: 1,
            vestingTemplateSegments: [
                {
                    segmentNumber: 1,
                    vestFrequency: '',
                    periodicUnits: 1,
                    periodicUnitType: '',
                    vestingPercent: 100
                }
            ]
        };
        me.isNewTemplate = false;

        me.templateOptions = {};
        

        //set validation context
        me.validationContext = {};
        me.validationContext.vestingTemplateDetailForm = true;
        me.validationContext.isValid = function () {
            return me.validationContext.vestingTemplateDetailForm;
        }

        //get vesting template list
        me.getVestingTemplateList = function () {
            var promise = vestingTemplateGatewaySvc.getVestingTemplateListPromise();
            promise.then(function() {
                me.utilitiesMainService.isInitialized.initialized = true;
            });
            return promise;
        };

        //get vesting template detail
        me.getVestingTemplateDetail = function (templateId) {
            var promise = vestingTemplateGatewaySvc.getVestingTemplateDetailPromise(templateId);
            return promise;
        };

        //delete a template
        me.deleteTemplate = function (templateId) {
            var deletePromise = vestingTemplateGatewaySvc.deleteTemplatePromise(templateId);
            return deletePromise;
        };

        //get user account options
        me.getOptions = function () {
            var getOptionsPromise = vestingTemplateGatewaySvc.getOptions();
            return getOptionsPromise;
        };

        //save changes
        me.saveTemplate = function(templateDetail, recalculate) {
            var savePromise = vestingTemplateGatewaySvc.saveTemplate(templateDetail, recalculate);
            return savePromise;
        }

        var initializeVestingTemplateOptions = function () {
            var promise = me.getOptions();
            promise.then(function (result) {
                me.templateOptions.units = gatewaySvc.propToArray(result.data.units);
                me.templateOptions.frequencies = gatewaySvc.propToArray(result.data.frequencies);
            });
            return promise;
        };

        var initializeTemplateDetail = function () {
            var promise = me.getVestingTemplateDetail(me.templateId);
            promise.then(function (result) {
                me.templateDetail = result.data;
            });
        };

        var initializeData = function() {
            me.utilitiesMainService.isInitialized.initialized = false;
            me.isNewTemplate = false;
            var deferredValue = $q.defer();
            var promise1 = initializeTemplateDetail();
            var promise2 = initializeVestingTemplateOptions();

            $q.all([promise1, promise2]).then(function(result) {
                deferredValue.resolve(result);
                me.utilitiesMainService.isInitialized.initialized = true;
            });

            return deferredValue.promise;
        };

        me.loadDefaults = function () {
            me.utilitiesMainService.isInitialized.initialized = false;
            me.templateId = 0;
            me.isNewLookup = true;
            var optionsPromise = initializeVestingTemplateOptions();
            optionsPromise.then(function () {
                me.utilitiesMainService.isInitialized.initialized = true;
            });
        };

        me.initializeData = function (templateId) {
            me.templateId = templateId;
            if (templateId === 0) {
                me.loadDefaults();
            } else {
                initializeData();
            }
        };


        me.isNewTemplate = isNewTemplate(me.templateId);

        function isNewTemplate(templateId) {
            if (isNaN(templateId)) {
                return true;
            } else if (templateId > 0) {
                return false;
            }
            return true;
        };

    };
})();