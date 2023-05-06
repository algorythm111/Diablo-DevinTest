declare namespace admin.documentManagement {

    interface IDocument {
        fileName: string,
        name: string,
        categoryId: number,
        fileData: any,
        useMergeTags: boolean,
        documentIndex: number,
        contentLength: number,
        contentType?: string,
        id?: number,
    }

    interface IAddSignerResult {
        source: recipients.SignerSource,
        participantSigners?: admin.participants.IEquityHolder[],
        contactSigners?: settings.company.contacts.ICompanyContactVM[],
        distributionGroup?: settings.utilities.lookups.services.ILookupValueDto,
        newContact?: settings.company.contacts.ICompanyContact;
    }

    interface IEnvelopeDocumentLibraryDtoVm {
        id: number;
        packageId: number;
        envelopeId: number;
        packageType: string;
        documentCode: string;
        category: string;
        documentFriendlyName: string;
        attachedTo: string;
        packageName: string;
        envelopeCode: string;
        envelopeStatus: string;
        envelopeStatusDate: string;
        packageTypeEnum: documentPackages.PackageType;
        isDownloading?: boolean;
        isViewing?: boolean;
    }

    interface LinkedBeneficiary {
        id: number;
        recipientId: number;
        type: 'Beneficiary';
        lookupValue: settings.utilities.lookups.services.ILookupValueDto;
    }

    interface PackageOptions {
        beneficiaries: settings.utilities.lookups.services.ILookupValueDto[];
        categories: { [key: number]: string; }[];
        jobTitles: settings.utilities.lookups.services.ILookupValueDto[];
        distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
    }
}