namespace settings.utilities {
    class CustomImportemographicGatewayService implements ISettingsUtilitiesCustomImportGateway {
        public static readonly $inject = [
            'gatewaySvc',
        ];

        constructor(
            private gatewaySvc: GatewayService,
        ) {

        }

        public async getMappingFields(fileTypeId: number): Promise<Primitive<MappingField[]>> {
            var mappingFieldsListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/mappingFields/:fileTypeId', { fileTypeId: fileTypeId });

            return mappingFieldsListResource.query().$promise;
        }
        public async getCustomImportLayouts(): Promise<Primitive<CustomImportLayoutDescriptor[]>> {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/customImportLayouts');
            return resource.query().$promise;
        }
        public async getFileTypes(): Promise<Primitive<FileType[]>> {
            var fileTypesListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/fileTypes');

            return fileTypesListResource.query().$promise;
        }

        public async saveLayout(layout: CustomImportLayout): Promise<ISaveResult> {
            var fileTypesListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/layout');

            return fileTypesListResource.set(layout).$promise;
        }

        public async issuerImport(fileInfo: ImportFileInfo): Promise<ISaveResult> {
            var issuerResource = this.gatewaySvc.basicFilePostResource('/em/api/customimport/import/:layoutId/:actionType', { layoutId: fileInfo.layoutId, actionType: fileInfo.actionType });
            return issuerResource.set(fileInfo.file).$promise;
        }
    }

    (function () {
        angular.module('settings.util')
            .service('customImportGateway', CustomImportemographicGatewayService);
    })();
}