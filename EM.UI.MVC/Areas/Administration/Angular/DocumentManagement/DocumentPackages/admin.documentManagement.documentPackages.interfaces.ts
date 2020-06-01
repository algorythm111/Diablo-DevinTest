declare namespace admin.documentManagement {

    interface IPackageDetailDto {
        name: string,
        description: string,
        type: string,
        effectiveDate: Date,
        documents: IDocument[],
        recipients: admin.documentManagement.recipients.ISigner[],
        docLinks: IDocumentLink[],
        setSigningOrder: boolean
    }
}