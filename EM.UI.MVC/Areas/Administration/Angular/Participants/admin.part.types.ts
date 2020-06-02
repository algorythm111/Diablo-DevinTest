namespace admin.participants {
    // TODO: Convert the real participant service to typescript and expose a complete interface for it.
    //       Incomplete interface follows.
    export interface IParticipantService {
        equityHolderId: number;
        equityHolder: {
            taxDistributions: ITaxDistributionEntryDTO[];
            equityHolderCompanyInfo: {
                hireDate: Date
            }
        }
        validationContext: {
            persistTabErrors: boolean;
            piuTaxDistributionsForm: boolean;
        };
        getTaxDistributions(equityHolderId: number): ng.IHttpPromise<ITaxDistributionEntryDTO[]>;
        createTaxDistribution(taxDistribution: ITaxDistributionEntryDTO): ng.IPromise<ISaveResult>;
        updateTaxDistribution(taxDistribution: ITaxDistributionEntryDTO): ng.IPromise<ISaveResult>;
        deleteTaxDistributions(taxDistributions: ITaxDistributionEntryDTO[]): ng.IPromise<ISaveResult>;
    }

    export interface ITaxDistributionEntryDTO {
        id: number,
        distributionDate: Date;
        distributionAmount: number;
    }
}