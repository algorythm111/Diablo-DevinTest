declare namespace admin.documentManagement {

    interface IPackage {
        packageName: string,
        packageDescription: string,
        packageTypeEnum: string,
        effectiveDate: Date,
        documents: IDocument[],
        signers: ISigner[],
        docLinks: IDocumentLink[],
        setSigningOrder: boolean
    }

    interface IDocument {
        name: string,
        displayName: string,
        fileData: any,
        mergeType: boolean
    }

    interface ISigner {
        name: string,
        signerType: string,
        authType: string,
        email: string,
        phone: string,
        signingOrder: number,
        isPlaceHolderSigner: boolean,
        isDistributionGroupSigner: boolean,
        isParticipantContact: boolean,
        signerSourceType: string,
        signerSourceId: number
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