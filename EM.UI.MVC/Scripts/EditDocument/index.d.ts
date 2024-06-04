interface EditDocumentConstructObj {
    data?: string;
    documentName?: string;
    documentId?: number | string;
    loginId?: string;
    isReadOnly?: boolean;
    mergeTags?: string[];
    headers?: { [key: string]: string }[];
}

interface EditDocumentMessage {
    sfdt: string,
    blob: Blob,
    documentId: number | string,
    documentName: string,
}