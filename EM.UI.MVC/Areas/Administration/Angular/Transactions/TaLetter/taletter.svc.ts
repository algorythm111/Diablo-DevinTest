class TaLetterService {

    static readonly $inject = [
        'gatewaySvc',
        '$http',
        'downloadFileSvc',
        'quickViewFileSvc',
    ];

    constructor(
        private readonly gatewaySvc: GatewayService,
        private readonly $http: ng.IHttpService,
        private readonly downloadFileSvc: util.interfaces.IDownloadService,
        private readonly quickViewFileSvc: util.interfaces.IQuickViewService,
    ) {

    }

    getHistory = (pageSize: number, pageNum: number, _: Date, filters: uic.types.IFilters, sort: uic.types.ISort) => {
        const url = '/EM/api/transaction/taletter/history';
        const params = { page: pageNum, pageSize: pageSize, filters: filters, sort: sort };
        const resource = this.gatewaySvc.createResourceWithParams(url, params);
        return resource.query().$promise as Promise<any>;
    };

    downloadHistoryFile = (id: number) => {
        const url = '/EM/api/transaction/taletter/history/:id/file';
        const resource = this.gatewaySvc.createResourceWithParams(url, { id: id }, false, false, true);
        const promise = resource.query().$promise as angular.IHttpPromise<string>;
        return promise.then(r => {
            const filename = r.headers['content-disposition'].split("; ").find(x => x.startsWith('filename='))?.substring(9);
            const contentType = r.headers['content-type'];
            this.downloadFileSvc.downloadFile(r.data, filename, contentType);
        });
    };

    viewHistoryFile = (id: number) => {
        const url = '/EM/api/transaction/taletter/history/:id/file';
        const resource = this.gatewaySvc.createResourceWithParams(url, { id: id }, false, false, true);
        const promise = resource.query().$promise as angular.IHttpPromise<string>;
        return promise.then(r => {
            const contentType = r.headers['content-type'] as string;
            const contentDisposition = r.headers['content-disposition'] as string;
            const filename = contentDisposition.split("; ").find(x => x.startsWith('filename='))?.substring(9);
            this.quickViewFileSvc.quickViewFile(r.data, filename, false, contentType);
        });
    };

    getTaLetters = () => {
        const url = '/EM/api/transaction/taletter';
        const resource = this.gatewaySvc.createResource(url);
        return resource.query().$promise as Promise<any>;
    };

    hasTransactionImport = () => {
        const url = '/EM/api/transaction/taletter/hastransactionimport';
        const resource = this.gatewaySvc.createResource(url);
        return resource.query().$promise as Promise<any>;
    };

    deleteTaLetter = (id: number) => {
        const url = '/EM/api/transaction/taletter/:id';
        const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
        return resource.delete().$promise as Promise<ISaveResult>;
    };

    /**
     * Creates a new or updates an existing TA Letter including the template file.
     * @param model TA Letter with template file in the '$$file' property.
     * @returns
     */
    createOrUpdateTaLetterWithFile = (model: TaLetterTemplate) => {
        let url = '/EM/api/transaction/taletter';
        if (+model.id) url += '/' + model.id + '/file';
        const fd = new FormData();
        fd.append('model', angular.toJson(model));
        if (model.$$file) fd.append('file', model.$$file);
        const cfg = {
            headers: angular.extend({ 'Content-Type': void 0 }, this.gatewaySvc.defaultHeaderAuth()),
            withCredentials: true,
        }
        return +model.id ? this.$http.put<ISaveResult>(url, fd, cfg) : this.$http.post<ISaveResult>(url, fd, cfg);
    };

    /**
     * Updates properties of an existing TA Letter.
     * @param model
     * @returns
     */
    updateTaLetter = (model: TaLetterTemplate) => {
        const url = '/EM/api/transaction/taletter/:id';
        const resource = this.gatewaySvc.createResourceWithParams(url, { id: model.id });
        return resource.update(model).$promise as Promise<ISaveResult>;
    };

    /**
     * Updates control number and prefix of a TA Letter. Other properties are ignored.
     * @param model TA Letter with the 'id', 'controlNumber' and 'controlNumberPrefix' properties.
     * @returns
     */
    updateControlNumber = (model: TaLetterTemplate) => {
        const url = '/EM/api/transaction/taletter/:id/controlnumber';
        const resource = this.gatewaySvc.createResourceWithParams(url, { id: model.id });
        return resource.update(model).$promise as Promise<ISaveResult>;
    };

    /**
     * Downloads template as a .docx file.
     * @param id TA letter id.
     * @returns
     */
    downloadTemplate = (id: number) => {
        return this.$http({
            method: 'GET',
            url: `/EM/api/transaction/taletter/${id}/file`,
            responseType: 'arraybuffer',
            headers: angular.extend(this.gatewaySvc.defaultHeaderAuth(), {
                'Accept': 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
            }),
        }).then(r => {
            const filename = r.headers('content-disposition').split("; ").find(x => x.startsWith('filename='))?.substring(9);
            const contentType = r.headers('content-type');
            this.downloadFileSvc.downloadFile(r.data, filename, contentType);
        });
    };

    /**
     * Queries a template in Syncfusion Document Text (.sfdt) format 
     * suitable for editing in ej2-documenteditor component.
     * @param id TA letter id.
     * @returns
     */
    getTemplateAsSfdt = (id: number) => {
        const url = '/EM/api/transaction/taletter/:id/file';
        const params = { id: id };
        const resource = this.gatewaySvc.createResourceWithParams(url, params);
        return resource.query().$promise as Promise<string>;
    };

    /**
     * Run TA Letter manually right now.
     * @param id TA letter id.
     * @returns
     */
    runTaLetter = (id: number, date?: Date) => {
        const url = '/EM/api/transaction/taletter/:id/run';
        const params = { id: id };
        const postData = date ? { value: date } : void 0;
        const resource = this.gatewaySvc.createResourceWithParams(url, params);
        return resource.set(postData).$promise as Promise<string>;
    };
}

angular.module('admin.transactions')
    .service('taLetterService', TaLetterService);