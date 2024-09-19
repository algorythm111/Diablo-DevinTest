namespace settings.utilities {
    class CustomImportDemographicService implements ICustomImportDemographicService {
        public static readonly $inject = [
            'customImportDemographicGatewaySvc',
            '$q',
        ];

        constructor(
            private customImportDemographicGatewaySvc: ISettingsUtilitiesCustomImportDemographicGateway,
            private $q: IQService,
        ) {

        }

        public async getMappingFields(): Promise<DemographicMappingFieldResponse> {
            var demographicMappingFieldsListResource = await this.customImportDemographicGatewaySvc.getMappingFields();

            return demographicMappingFieldsListResource;
        }
    }
    (function () {
        angular.module('settings.util')
            .service('customImportDemographicSvc', CustomImportDemographicService);
    })();
}
