interface EditDocumentConstructObj {
    data?: string;
    documentName?: string;
    documentId?: number | string;
    loginId?: string;
    isReadOnly?: boolean;
    mergeFields?: MergeFieldModel[];
    headers?: { [key: string]: string }[];
    errors?: string[];
}

interface EditDocumentMessage {
    sfdt: string,
    blob: Blob,
    contentType: string,
    documentId: number | string,
    documentName: string,
}

interface MergeFieldModel {
    field: string;
    category: string;
}
