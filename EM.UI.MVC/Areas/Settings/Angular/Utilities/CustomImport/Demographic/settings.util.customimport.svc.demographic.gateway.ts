namespace settings.utilities {
    class CustomImportemographicGatewayService implements ISettingsUtilitiesCustomImportDemographicGateway {
        public static readonly $inject = [
            'gatewaySvc',
            '$q',
        ];

        constructor(
            private gatewaySvc: GatewayService,
            private $q: IQService,
        ) {

        }

        public async getMappingFields(): Promise<DemographicMappingFieldResponse> {
            var demographicMappingFieldsListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/demographicMappingFields');

            return demographicMappingFieldsListResource.query().$promise;
        }
    }
    (function () {
        angular.module('settings.util')
            .service('customImportDemographicGatewaySvc', CustomImportemographicGatewayService);
    })();
}