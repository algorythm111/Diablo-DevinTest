declare namespace admin.documentManagement {

    interface IDocument {
        fileName: string,
        name: string,
        categoryId: number,
        fileData: any,
        useMergeTags: boolean,
        documentIndex: number,
        size: number
    }

    interface IFile {
        size: number,
        name: string,
        lastModified: number,
    }

    interface IAddSignerResult {
        source: recipients.SignerSource,
        participantSigners: admin.participants.IEquityHolder[],
        contactSigners: settings.company.contacts.ICompanyContactVM[],
        distributionGroup: settings.utilities.lookups.services.ILookupValueDto,
        newContact: settings.company.contacts.IContact;
    }

    interface ILinkDetailDTO<T> extends recipients.ILink {
        entity: T;
        entityLinkId: number;
        envelopeStatus: string;
        id: number;
    }

    interface ILinkedEquityHolderDetail {

    }

    interface ILinkedPlanDetail {

    }

    interface ILinkedGrantDetail {

    }

    interface ILinkedGrantPackageCodeDetail {

    }
}