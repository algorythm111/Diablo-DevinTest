declare namespace admin.documentManagement {

    interface IPackage {
        name: string,
        description: string,
        type: string,
        effectiveDate: Date,
        documents: IDocument[],
        recipients: ISigner[],
        docLinks: IDocumentLink[],
        setSigningOrder: boolean
    }

    interface IDocument {
        fileName: string,
        name: string,
        categoryId: number,
        fileData: any,
        useMergeTags: boolean,
        ordinal: number
    }

    interface ISigner {
        firstName: string,
        lastName: string,
        role: string,
        authentication: string,
        email: string,
        phone: string,
        ordinal: number,
        isPlaceHolderSigner: boolean,
        isDistributionGroupSigner: boolean,
        isParticipantContact: boolean,
        type: string,
        EntityId: number
    }

    interface IDocumentLink {
        participantName: string,
        equityHolderId: number,
    }

    interface IAddSignerResult {
        source: string,
        participantSigners: any[],
        contactSigners: settings.company.contacts.ICompanyContactVM[],
        distributionGroup: settings.company.dtos.ILookupValueDto,
        newContact: settings.company.contacts.IContact;
    }
}