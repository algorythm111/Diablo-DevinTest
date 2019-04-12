(function () {
    angular.module("settings.util")
    .service("vestingTemplateGatewaySvc", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc"];
    function svcFn($resource, gatewaySvc) {
        var me = this;

        me.getVestingTemplateListPromise = function () {
            var vestingTemplateListResource = gatewaySvc.createResource('/em/api/award/vestingtemplates');
            return vestingTemplateListResource.query().$promise;
        };

        me.getVestingTemplateDetailPromise = function (templateId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/vestingtemplates/detail/:id', { id: templateId });
            return apiResource.query().$promise;
        };

        me.deleteTemplatePromise = function (templateId) {
            var deleteTemplateResource = gatewaySvc.createResourceWithParams('/em/api/award/vestingtemplates/:id/vestingtemplate', { id: templateId }, false);
            return deleteTemplateResource.delete().$promise;
        }

        me.getOptions = function () {
            var optionResource = gatewaySvc.createResource('/em/api/award/vestingtemplates/options');
            var getPromise = optionResource.query().$promise;
            return getPromise;
        }

        me.saveTemplate = function (templateDetail, recalculate) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/award/vestingtemplates/save', { vestingTemplate: templateDetail, recalculate: recalculate });
            var savePromise = apiResource.set(templateDetail).$promise;
            return savePromise;
        }


    };

})();