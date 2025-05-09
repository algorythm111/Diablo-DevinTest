namespace administration.communications.documentLibrary {
    export interface EquityHolder {
        id: number;
        firstName: string;
        middleName: string;
        lastName: string;
        displayName: string;
        equityHolderCode: string;
        ownerName: string;
        nickName: string;
        taxID: string;
        emailAddress: string;
        referenceField: string;
        dateOfBirth: Date | null;
        retirementEligibilityDate: Date | null;
        transferAgentAccountNumber: string;
        comments: string;
        userId: number;
        companyId: number;
        validBrokerageAccount: boolean;
        pPreClearanceRequired: boolean;

        prohibitEsppLongShares: boolean;
        prohibitOptionLongShares: boolean;
        prohibitRsLongShares: boolean;

        residentialAddress: Address;
        businessAddress: Address;
        participantAdvisor: ParticipantAdvisor;
        equityHolderInfo: EquityHolderInfo;
        equityHolderCompanyInfo: EquityHolderCompanyInfo;
        taxWithholdings: TaxWithholding[];
        compensationHistory: CompensationEntry[];
       
        asOfDate: Date;

        equityHolderBrokerData: EquityHolderBrokerData;
        payrollSiteId: string;
        payrollLocation: string;
    }

    export interface Address {
        id: number;
        addressLine1: string;
        addressLine2: string;
        addressLine3: string;
        addressLine4: string;
        city: string;
        state: string;
        stateCode: string;
        district: string;
        postalCode: string;
        country: string;
        countryCode: string;
        phone: string;
        cellPhone: string;
        fax: string;
        addressType: string;
        asOfDate: Date;
    }

    export interface ParticipantAdvisor {
        accountActive: boolean;
        accountAssociationCode: string;
        accountNumber: string;
        accountTypeCode: string;
        advisorId: number | null;
        brokerId: number;
        id: number;
        onlineTradingAgreementOnFile: boolean;
        sloaOnFile: boolean;
        w8OnFile: boolean;
        w9OnFile: boolean;
        dateOpened: Date | null;
        dateClosed: Date | null;
        wireRoutingNumber: string;
        defaultFixBroker: string;
    }

    export interface EquityHolderInfo {
        securityHolderGroup: string;
        securityHolderGroupAsOf: Date;
        securityHolderCategory: string;
        securityHolderCategoryAsOf: Date;
        annualSalary: number;
        annualSalaryAsOf: Date;
        compensationSource: string;
        compensationSourceAsOf: Date;
        citizenship: string;
        citizenshipAsOf: Date;
        exerciseTaxTreatment: string;
        exerciseTaxTreatmentAsOf: Date;
        expatriateTaxStatus: string;
        expatriateTaxStatusAsOf: Date;
        homeCountry: string;
        homeCountryAsOf: Date;
        hostCountry: string;
        hostCountryAsOf: Date;
        is10b51: boolean;
        is10b51AsOf: Date;
        isMobileTaxGroup: boolean;
        isMobileTaxGroupAsOf: Date;
    }

    export interface EquityHolderCompanyInfo {
        relationship: string;
        relationshipAsOf: Date;
        status: string;
        statusAsOf: Date;
        title: string;
        titleAsOf: Date | null;
        department: string;
        departmentAsOf: Date | null;
        branch: string;
        branchAsOf: Date | null;
        section: string;
        sectionAsOf: Date | null;
        subsidiary: string;
        subsidiaryAsOf: Date | null;
        taxEntityID: number;
        taxEntityIDAsOf: Date | null;
        experienceGroup: string;
        experienceGroupAsOf: Date | null;
        hireDate: Date | null;
        hireDateAsOf: Date;
        terminationDate: Date | null;
        terminationDateAsOf: Date;
        terminationType: string;
        terminationTypeAsOf: Date;
        isBlackoutInsider: boolean;
        isBlackoutInsiderAsOf: Date;
        isSection16Insider: boolean;
        isSection16InsiderAsOf: Date;
        isOfficer: boolean;
        isOfficerAsOf: Date;
        isNamedExecutive: boolean;
        isNamedExecutiveAsOf: Date;
        isOver10PercentOwner: boolean;
        isOver10PercentOwnerAsOf: Date;
        isDirector: boolean;
        isDirectorAsOf: Date;
        suspendAwardVestUponTerm: boolean;
        ownershipPercent: number;
        earliestHireStatusAsOf: Date;
    }


    export interface TaxWithholding {
        taxYear: number;
        taxItemDTO: TaxItem;
        yTDAmount: number;
    }

    export interface TaxItem {
        id: number;
        name: string;
        code: string;
        defaultTaxItem: boolean;
        defaultTaxResidualItem: boolean;
        isFICAMedicare: boolean;
        pcountry: string;
        stateOrProvince: string;
        district: string;
        city: string;
        roundingRule: string;
        applyTo: string;
        precision: number;
        minAnnualSupplementalCompensation: number | null;
        maxAnnualSupplementalCompensation: number | null;
        taxItemRates: TaxItemRate[];
        nameForTransactionTypes: string;
        taxItemEffectiveDate: Date | null;
        mostRecentRateOrAmount: string;
        withholdingSalaryLimit: string;
        brokerJurisdictionId: number | null;
        taxType: string;
    }

    export interface TaxItemRate {
        taxItemId: number;
        effectiveDate: Date;
        rate: number;
        rateOrAmountCode: string;
        annualSalaryLimit: number | null;
    }

    export interface CompensationEntry {
        taxYear: number;
        amount: number;
        supplementalAmount: number;
    }

    export interface EquityHolderBrokerData {
        userCodes: UserCodes[];
    }

    export interface UserCodes {
        id: number;
        objectKey: string;
        objectValue: string;
        controlType: string;
        isRequired: boolean;
        defaultValue: string;
        valueFromCode: string;
        checkboxValueFromCode: boolean;
        textType: string;
        isChecked: boolean;
    }
}