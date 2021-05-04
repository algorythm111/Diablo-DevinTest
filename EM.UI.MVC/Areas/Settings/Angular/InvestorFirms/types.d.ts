/// <reference path="../../../../Content/node_modules/@types/angular/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-resource/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-ui-bootstrap/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-ui-router/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular-ui-sortable/index.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/angular/angular-component-router.d.ts"/>
/// <reference path="../../../../Content/node_modules/@types/ui-grid/index.d.ts"/>

declare namespace Settings.InvestorFirms {
    type LinkStatusType = "Active" | "Denied" | "Pending" | "Terminated";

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

    class InvestorFirmsLinksListController {
        public readonly columnDefinitions: uiGrid.IColumnDef[];
        public readonly pageName: string;
        public readonly spinnerStatus: { active: boolean };
    }

    class InvestorFirmsGateway {
        public getInvestorFirmLinksPromise(companyId: number): ng.IPromise<DataResponse<InvestorFirmLinksDto[]>>;
    }

    class InvestorFirmsService  {
        public readonly companyId: number;
        public readonly companyName: string;

        public investorFirmLinks: InvestorFirmLinksDto[];
        public selectedLinkRecords: InvestorFirmLinksDto[];

        public getInvestorFirmLinks(): ng.IPromise<InvestorFirmLinksDto[]>;
    }
}
