declare namespace admin.documentManagement {

    interface IDocument {
        fileName: string,
        name: string,
        categoryId: number,
        fileData: any,
        useMergeTags: boolean,
        ordinal: number
    }

    interface IDocumentLink {
        participantName: string,
        equityHolderId: number,
        relationship: string,
        status: string,
        hireDate: string,
        terminationDate: string,
        entityId: number,
        Id: number,
        type: string
    }

    interface IAddSignerResult {
        source: string,
        participantSigners: any[],
        contactSigners: settings.company.contacts.ICompanyContactVM[],
        distributionGroup: settings.company.dtos.ILookupValueDto,
        newContact: settings.company.contacts.IContact;
    }
}