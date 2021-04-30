/// <reference path="../../../../Content/node_modules/@types/angular/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-resource/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-ui-bootstrap/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-ui-router/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-ui-sortable/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular/angular-component-router.d.ts"/>

declare namespace Settings.InvestorFirms {
    type LinkStatusType = "Active" | "Denied" | "Pending" | "Terminated";

    interface ListPageColumnDefinition {
        displayName: string;
        field: string;
        visible: boolean;
    }

    interface InvestorFirmLinksDto {
        readonly companyName: string;
        readonly id: number;
        readonly investorCompanyName: string;
        readonly investorFirmName: string;
        readonly linkCreated: Date;
        readonly linkCreatedBy: string;
        readonly linkModified?: Date;
        readonly linkModifiedBy?: string;
        readonly status: LinkStatusType;
    }

    class InvestorFirmsLinksListController implements angular.OnActivate {
        public readonly columnDefinitions: ListPageColumnDefinition[];
        public readonly investorFirmLinks: InvestorFirmLinksDto[];
        public readonly pageName: string;
        public readonly spinnerStatus: { active: boolean };

        public $routerOnActivate(next?: angular.ComponentInstruction, previous?: angular.ComponentInstruction): any;
    }

    class InvestorFirmsGateway {
        public getInvestorFirmLinksPromise(companyId: number): Promise<InvestorFirmLinksDto[]>;
    }

    class InvestorFirmsService  {
        public readonly companyName: string;
        public readonly investorFirmLinks: InvestorFirmLinksDto[];
        public isInitialized: boolean;

        public getInvestorFirmLinks(): Promise<void>;
    }
}
