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

        public async getCustomImportLayoutsTable(): Promise<DataResponse<CustomImportLayoutDescriptor[]>> {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/customImportLayoutsTable');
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
            var issuerResource = this.gatewaySvc.basicUint8FilePostResource('/em/api/customimport/import', {});
            return issuerResource.set(fileInfo).$promise;
        }

        public async updateConnectorCompanyFileName(connectorCompanyFileId: number, fileNameTemplate: string): Promise<ISaveResult> {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/connectorCompanyFileName/:connectorCompanyFileId', { connectorCompanyFileId: connectorCompanyFileId });
            return resource.set(JSON.stringify(fileNameTemplate)).$promise;
        }

        public async deleteCustomImportLayout(layoutId: number): Promise<ISaveResult> {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/layout/:cImpLayoutId', { cImpLayoutId: layoutId });
            return resource.delete().$promise;
        }

        public async getCustomImportLayoutHistory(connectorCompanyFileId: number): Promise<DataResponse<CustomImportLayoutHistory[]>> {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/layouthistory/:connectorCompanyFileId', { connectorCompanyFileId: connectorCompanyFileId });
            return resource.query().$promise;
        }
    }

    (function () {
        angular.module('settings.util')
            .service('customImportGateway', CustomImportemographicGatewayService);
    })();
}