namespace settings.utilities {
    class CustomImportemographicGatewayService implements ISettingsUtilitiesCustomImportGateway {
        public static readonly $inject = [
            'gatewaySvc',
        ];

        constructor(
            private gatewaySvc: GatewayService,
        ) {

        }

        public async getDemographicMappingFields(): Promise<GetMappingFieldResponse<DemographicMappingField>> {
            var demographicMappingFieldsListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/demographicMappingFields');

            return demographicMappingFieldsListResource.query().$promise;
        }
    }
    (function () {
        angular.module('settings.util')
            .service('customImportDemographicGatewaySvc', CustomImportemographicGatewayService);
    })();
}