namespace util.interfaces {
    /**
     * @deprecated Use ISaveResult from \Areas\Globals\global.d.ts
     */
    export interface ISaveResult {
        successful: boolean;
        successfulWithWarnings: boolean;
        errors: string[];
        messages: string[];
        warnings: string[];
        recordsChanged: number;
        createdIds: number[];
    }

    export interface IDeletableScope {
        reloadData: () => void;
    }

    export interface IDeleteService {
        confirmAndDelete: (message: string,
            size: string,
            items: { id: number }[],
            caption: string,
            scope: IDeletableScope,
            initialized: boolean,
            uiAlertsSvc: any,
            actions: (id: number) => ng.IHttpPromise<void>,
            params?: any,
            callback?: (bool) => void) => void;

        spliceConfirmAndDelete: (message: string, size: 'sm', list: any[], index: number, count: number) => void;
    }


    export interface IUiMessageProvider {
        ActiveLotsWarning: string;
        AwardsWithActiveLotsWarning: string;
    }

    export interface IDownloadService {
        downloadFile: (data: any, filename: string, contentType: string, isMergeTypeFromGrantPage?: boolean) => void;
    }

    export interface IQuickViewService {
        quickViewFile: (data: any, filename: string, isFileType?: boolean, type?: string) => void;
    }

    export interface IValidationResult {
        errors: { errorMessage: string, propertyName: string }[];
        isValid: boolean;
    }

    export interface ICustomModalTemplateProvider {
        template: string;
    }
}
