(function () {
    angular.module("settings.util").controller("settingsUtilitiesImporterTemplatesListController", ctrlFn);

    ctrlFn.$inject = ["utilitiesMainSvc", "$window"];

    function ctrlFn(utilitiesMainSvc, $window) {
        var vm = this;
        vm.gridOptions = {};
        utilitiesMainSvc.isInitialized.intialized = true;
        vm.gridOptions.rowHeight = 80;
        vm.gridOptions.columnDefs = [
            {
                field: "type",
                displayName: "template type",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 150,
                cellTemplate: "<div class=\"ui-grid-cell-contents no-nowrap text-capitalize\" title=\"{{COL_FIELD}}\">{{COL_FIELD CUSTOM_FILTERS}}</div>",
                filter: { type: 'select' }
            },
            {
                field: "templateName",
                displayName: "template name",
                enableColumnMenu: false,
                enableCellEdit: false,
                cellTemplate: "<div class=\"ui-grid-cell-contents no-nowrap text-capitalize\" title=\"TOOLTIP\">{{COL_FIELD CUSTOM_FILTERS}}</div>",
                width: 320
            },
            {
                field: "fileName",
                displayName: "file name",
                enableColumnMenu: false,
                enableCellEdit: false,
                cellTemplate: "<div class=\"ui-grid-cell-contents no-nowrap text-capitalize\" title=\"{{COL_FIELD}}\">{{COL_FIELD CUSTOM_FILTERS}}</div>",
                width: 150
            },
            {
                field: "abstract",
                displayName: "abstract",
                enableColumnMenu: false,
                enableCellEdit: false,
                cellTemplate: "<div class=\"ui-grid-cell-contents text-capitalize\" title=\"{{COL_FIELD}}\">{{COL_FIELD CUSTOM_FILTERS}}</div>"
            },
            {
                field: 'action',
                displayName: 'action',
                enableColumnMenu: false,
                enableCellEdit: false,
                cellTemplate:
                    '<button ng-click="grid.appScope.rowActionFn()" class="btn btn-primary input-sm text-capitalize">Download</button>',
                enableFiltering: false,
                width: 100
            }
        ];
        vm.gridOptions.enableRowHeaderSelection = false;

        vm.downloadFile = function (row) {
            window.location.href = "https://4129487128391287312.certent.com/Loader_Templates/files/" + row.fileName.split(".")[0] + ".xls";
        };

        vm.data = [
            {
                type: "Participant",
                templateName: "Participant (Add Only)",
                fileName: "Newparts.txt",
                abstract: "Used to add new participants to the system – NOT USED to modify existing participants"
            },
            {
                type: "Participant",
                templateName: "Participant Update - Company Info (Officer, etc.)",
                fileName: "pptcompanyinfo.txt",
                abstract:
                    "Used to modify participant information related to the company such as Section 16 Insider, Officer, etc. as of an effective date"
            },
            {
                type: "Participant",
                templateName: "Participant Update - Address (Residence and Work)",
                fileName: "pptaddress.txt",
                abstract:
                    "Used to modify participant information related to the individual such as mailing addresses as of an effective date"
            },
            {
                type: "Participant",
                templateName: "Participant Update",
                fileName: "pptupdate.txt",
                abstract: "Used to selectively update participant demographic information"
            },
            {
                type: "Participant",
                templateName: "Terminations",
                fileName: "terminations.txt",
                abstract: "Used to load a termination for one or more participants"
            },
            {
                type: "Participant",
                templateName: "YTD Supplemental Comp",
                fileName: "Ytdsupcomp.txt",
                abstract:
                    "Used to load the year-to-date supplemental compensation for one or more participants. Data is assumed to be year-to-date and will override the current system values."
            },
            {
                type: "Participant",
                templateName: "Load Tax Withholding",
                fileName: "Loadtxwthg.txt",
                abstract:
                    "Used to load the year-to-date tax withholding for one or more participants. Data is assumed to be year-to-date and will override the current system values."
            },
            {
                type: "Participant",
                templateName: "YTD Total Comp",
                fileName: "ytdtotalcomp.txt",
                abstract:
                    "Used to load the year-to-date total compensation for one or more participants. Data is assumed to be year-to-date and will override the current system values."
            },
            {
                type: "Participant",
                templateName: "Participant User Codes",
                fileName: "eqhcodes.txt",
                abstract:
                    "Used to add custom codes to participants that will display in the download of certain accounting reports. User codes serve no active function in the system."
            },
            {
                type: "Participant",
                templateName: "Experience Group",
                fileName: "Expgroup.txt",
                abstract: "Used to bulk assign participants to an experience group as of an effective date"
            },
            {
                type: "Participant",
                templateName: "Participant Tax Entity",
                fileName: "taxentity.txt",
                abstract: "Used to bulk assign participants to a tax entity as of an effective date"
            },
            {
                type: "Participant",
                templateName: "Broker Assignment",
                fileName: "broker.txt",
                abstract: "Used to assign a broker to a participant"
            },
            {
                type: "Participant",
                templateName: "PIU Tax Distributions",
                fileName: "piutaxdistributions.txt",
                abstract: "Used to load individual cash distributions to grantees of PIUs for tax payments of the LLC."
            },
            {
                type: "Participant",
                templateName: "Participant Contacts",
                fileName: "pptcontacts.txt",
                abstract: "Used to add or update participants' spouse, beneficiary, and witness contact information to support the document management functionality."
            },
            {
                type: "Transaction",
                templateName: "Option Grants",
                fileName: "Newawards.txt",
                abstract:
                    "Used to add new option-based grants to the system – limited ability to modify existing grants"
            },
            {
                type: "Transaction",
                templateName: "Option Exercise",
                fileName: "Newtxns.txt",
                abstract:
                    "Used to enter exercises for option-based grants – Limited ability to modify existing Exercises"
            },
            {
                type: "Transaction",
                templateName: "Option Exercise Taxes",
                fileName: "Optextax.txt",
                abstract: "Used to override the taxes calculated by the system on an option exercise"
            },
            {
                type: "Transaction",
                templateName: "Award Overrides",
                fileName: "Newawdovr.txt",
                abstract:
                    "Used to modify many provisions of option-based awards, such as the number of days to exercise once the participant has terminated, expiration date, and whether early exercise is allowed"
            },
            {
                type: "Transaction",
                templateName: "RS Awards",
                fileName: "Newrsawards.txt",
                abstract:
                    "Used to add new restricted stock awards to the system– limited ability to modify existing awards"
            },
            {
                type: "Transaction",
                templateName: "Dividends",
                fileName: "dividends.txt",
                abstract:
                    "Uploads DE/DEUs to the system by having the system calculate them (similar to the system UI process) or entering a specific number of DEU shares or cash to award; not used to update existing dividend records."
            },
            {
                type: "Transaction",
                templateName: "Performance Award Metrics",
                fileName: "perfawardmetrics.txt",
                abstract: "Used to adjust the cycle begin date and cycle end date of an existing performance award with banking model (CPSU, PSU, PSS)."
            },
            {
                type: "Transaction",
                templateName: "RS Taxes",
                fileName: "rstax.txt",
                abstract:
                    "Used to override the taxes calculated by the system on a tax event for a restricted stock award or PIU."
            },
            {
                type: "Transaction",
                templateName: "RS Tax Elections",
                fileName: "rstaxpaymethod.txt",
                abstract:
                    "Used to load or override the tax payment elections (Withhold to Cover, Sell to Cover, etc.) on restricted stock awards"
            },
            {
                type: "Transaction",
                templateName: "Warrants",
                fileName: "Warrants.txt",
                abstract: "Used to load warrants"
            },
            {
                type: "Transaction",
                templateName: "Fair Value Details",
                fileName: "Newfvdetails.txt",
                abstract:
                    "Used to override the fair value (FV) calculated by the system – can be used to load either the entire FV or to override one or more of the parameters and the system will pick up the other parameters as normal. All entries are \"as of\" an effective date."
            },
            {
                type: "Transaction",
                templateName: "Vesting Templates",
                fileName: "Vstemplate.txt",
                abstract: "Used to bulk create generic vesting schedules"
            },
            {
                type: "Transaction",
                templateName: "Vesting Tranche",
                fileName: "Splvesting.txt",
                abstract:
                    "Used to enter vesting dates on a tranche-by-tranche basis – also used for vesting accelerations"
            },
            {
                type: "Transaction",
                templateName: "Performance Cycle Schedules",
                fileName: "perfcycltemplate.txt",
                abstract: "Used to bulk create performance cycle schedules"
            },
            {
                type: "Transaction",
                templateName: "Termination Parameters",
                fileName: "grantstermpara.txt",
                abstract:
                    "Used to set termination parameters for both options and restricted stock award types. It is similar to newawdovr, but includes restricted stock awards and deals only with termination parameters."
            },
            {
                type: "Transaction",
                templateName: "Award Exchange",
                fileName: "awardexchange.txt",
                abstract: "Used to bulk enter award exchanges such as option, RS, or PIU repricing's."
            },
            {
                type: "Transaction",
                templateName: "Service Period Overrides",
                fileName: "Newsvcovr.txt",
                abstract:
                    "Used to override the service period of an option or restricted stock award – Once loaded, the compensation expense will be applied in a straight-line fashion with true-ups for vesting."
            },
            {
                type: "Transaction",
                templateName: "EVF/EPF",
                fileName: "evfepf.txt",
                abstract:
                    "Used to enter the expected vest factor (EVF) and the expected performance factor (EPF) for performance-based restricted awards and PIUs"
            },
            {
                type: "Transaction",
                templateName: "Historical Tax Event",
                fileName: "historicaltaxevent.txt",
                abstract:
                    "Used to load restricted award and PIU tax events where all information is known and the system is to calculate nothing.The design assumes that an RSTaxes template will be used afterwards to upload the tax items."
            },
            {
                type: "Transaction",
                templateName: "Grant Acceptance",
                fileName: "grantacceptinfo.txt",
                abstract:
                    "Used to upload grant package information and acceptance status for awards and PIUs already in the system."
            },
            {
                type: "Transaction",
                templateName: "Grant User Codes",
                fileName: "grantcodes.txt",
                abstract: "Used to add custom grant codes to grants that will display in the download of certain accounting reports. Grant codes serve no active function in the system."
            },
            {
                type: "Transaction",
                templateName: "Award Labels",
                fileName: "awardlabels.txt",
                abstract: "Used to add award labels to existing option grants, restricted stock awards, and PIUs."
            },
            {
                type: "Transaction",
                templateName: "Expense Override",
                fileName: "expenseoverride.txt",
                abstract:
                    "Used to load historical expense \"as of\" a certain date. Certent recommends discussing the use of this template with a support representative if you are unsure as to its proper use. Data loaded from this template is available only in reports and cannot be seen via the user interface"
            },
            {
                type: "Transaction",
                templateName: "Forfeiture Override",
                fileName: "forfeitureoverride.txt",
                abstract: "Used to load forfeiture rates at the grant/award level with an as-of date"
            },
            {
                type: "Transaction",
                templateName: "Seed Capital Issuance",
                fileName: "seedcapissuance.txt",
                abstract: "Used to add new Convertible Debt or SAFE agreement issuances into the system"
            },
            {
                type: "Transaction",
                templateName: "Seed Capital Conversion",
                fileName: "seedcapconversion.txt",
                abstract: "Used to convert Convertible Debt or SAFE agreements to stock issuances in the system"
            },
            {
                type: "Transaction",
                templateName: "PIU Awards",
                fileName: "newpiuawards.txt",
                abstract: "Used to add new Profit Interest Unit records to the system."
            },
            {
                type: "Transaction",
                templateName: "PIU Performance True-up",
                fileName: "piuperformancetrueup.txt",
                abstract: " Used to true-up performance banking PIU incremental shares prior to distribution date."
            },
            {
                type: "Other",
                templateName: "Security Transactions",
                fileName: "Sectrans.txt",
                abstract:
                    "Used to add direct security sales into the system. These transactions are recorded for share-tracking purposes only. There is no compensation expense associated with security transactions."
            },
            {
                type: "Other",
                templateName: "Security Market Prices",
                fileName: "Newmkprc.txt",
                abstract:
                    "Used to bulk enter the fair market value(s) of the company security on given dates – overrides prices already in the table"
            },
            {
                type: "Other",
                templateName: "ISO DD",
                fileName: "Isodd.txt",
                abstract: "Used to enter ISO Disqualifying Dispositions to be displayed on the ISO DD report"
            },
            {
                type: "Other",
                templateName: "Security Issue",
                fileName: "Securityinfo.txt",
                abstract: "Used to create one or more company securities"
            },
            {
                type: "Other",
                templateName: "Security Repurchase",
                fileName: "Secrepurchase.txt",
                abstract: "Used to enter the repurchase of stock shares by the company from a participant"
            },
            {
                type: "Other",
                templateName: "Fiscal Period Setup",
                fileName: "fiscalperiod.txt",
                abstract:
                    "Used to set up company fiscal periods, which must be set up in order to see expense in future periods"
            },
            {
                type: "Other",
                templateName: "Plan FMV Details",
                fileName: "planfmvrules.txt",
                abstract: "Used to upload the fair market value parameters for a stock incentive plan."
            },
            {
                type: "Other",
                templateName: "Tax Items",
                fileName: "taxitems.txt",
                abstract:
                    "Used to load tax items to be used in the taxation of items such as option exercises and restricted award lapses"
            },
            {
                type: "Accounting",
                templateName: "Tax Entity Rates",
                fileName: "taxentityrates.txt",
                abstract:
                    "Used to add tax entities and to add or update tax entity rates"
            },
            {
                type: "Other",
                templateName: "Participant Financial Account Info",
                fileName: "partsfinac.txt",
                abstract:
                    "Used by Brokers/Advisors to load Participant Account info (TO BE USED BY THE ADVISOR ROLE ONLY)"
            },
            {
                type: "ESPP",
                templateName: "ESPP Eligibility",
                fileName: "esppelig.txt",
                abstract: "Used to load eligibility records"
            },
            {
                type: "ESPP",
                templateName: "ESPP Enrollment",
                fileName: "esppenroll.txt",
                abstract: "Used to load new enrollments or to import mid-cycle elections"
            },
            {
                type: "ESPP",
                templateName: "ESPP Contribution",
                fileName: "esppcontrib.txt",
                abstract: "Used to load contribution records"
            },
            {
                type: "ESPP",
                templateName: "ESPP Contribution with Currency Conversion",
                fileName: "esppcontcur.txt",
                abstract:
                    "Used to load foreign currency contribution records with a currency conversion, denominated in USD"
            },
            {
                type: "ESPP",
                templateName: "ESPP Payroll",
                fileName: "espppayroll.txt",
                abstract: "Used to upload payroll records"
            },
            {
                type: "ESPP",
                templateName: "ESPP Disposition",
                fileName: "esppdisp.txt",
                abstract: "Used to load dispositions"
            },
            {
                type: "ESPP",
                templateName: "ESPP Historical Purchase",
                fileName: "espphistpur.txt",
                abstract:
                    "Used to import purchase transactions into the system for historical purchases processed in a client’s former administration system"
            },
            {
                type: "ESPP",
                templateName: "ESPP Reset",
                fileName: "esppreset.txt",
                abstract:
                    "Used to import details about a reset that occurs for purchases uploaded with the ESPP Historical Purchase template"
            },
            {
                type: "Section 16",
                templateName: "Section 16 Transactions",
                fileName: "s16transaction.txt",
                abstract:
                    "Used to import new Section 16 transactions - NOT USED to modify existing transactions"
            },
            {
                type: "Section 16",
                templateName: "Section 16 Holdings",
                fileName: "s16holding.txt",
                abstract:
                    "Used to import new Section 16 holdings - NOT USED to modify existing holdings"
            },
            {
                type: "Other",
                templateName: "Exchange Rates",
                fileName: "exchangerates.txt",
                abstract:
                    "Used for adding/updating currency exchange rates."
            },
            {
                type: "Participant Attribute",
                templateName: "Define Participant Attribute",
                fileName: "definepptattributes.txt",
                abstract: "Used to define participant attribute label(s)."
            },
            {
                type: "Participant Attribute",
                templateName: "Participant Attribute Value",
                fileName: "pptattributes.txt",
                abstract: "Used to add/update value(s) for participant attribute label(s)."

            },
            {
                type: "Grant Attribute",
                templateName: "Define Grant Attribute",
                fileName: "definegrantattribute.txt",
                abstract: "Used to define grant attribute label(s)."

            },
            {
                type: "Grant Attribute",
                templateName: "Grant Attribute Value",
                fileName: "grantattributes.txt",
                abstract: "Used to add/update value(s) for grant attribute label(s)."
            },
            {
                type: "Transaction Attribute",
                templateName: "Define Transaction Attribute",
                fileName: "definetransattribute.txt",
                abstract: "Used to define transaction attribute label(s)."
            },
            {
                type: "Transaction Attribute",
                templateName: "Transaction Attribute Value",
                fileName: "transattributes.txt",
                abstract: "Used to add/ update value(s) for transaction attribute label(s)."
            }
        ];

        if (userProfile.enabledTaxGroup) {
            vm.data.push(
                {
                    type: "Other",
                    templateName: "Tax Groups",
                    fileName: "taxgroups.txt",
                    abstract: "Used to add tax groups to the system and assign/update tax items to tax groups."
                });
        }

        if (userProfile.enhancedAccountingEnabled) {
            vm.data.push(
                {
                    type: "Other",
                    templateName: "Grant Override",
                    fileName: "grantoverride.txt",
                    abstract: "Add or update grant overrides"
                });
        }

        if (userProfile.enabledHybridModel) {
            vm.data.push(
                {
                    type: "Transactions",
                    templateName: "Performance Hybrid",
                    fileName: "perfhybridbanking.txt",
                    abstract: "Used to import final payouts and DEUs associated with performance factors that have been calculated outside of the system."
                });
        }

        if (userProfile.grantTransfersEnabled) {
            vm.data.push(
                {
                    type: "Transfer Grants",
                    templateName: "Transfer Awards",
                    fileName: "transferaward.txt",
                    abstract: "Used to transfer awards."
                });
            vm.data.push(
                {
                    type: "Transfer Grants",
                    templateName: "Transfer Options",
                    fileName: "transferoption.txt",
                    abstract: "Used to transfer options."
                });
        }

        //Validate the multicurrency flag.
        if (!userProfile.companyCurrencySettings?.allowMultiCurrency) {
            vm.data = _.filter(vm.data,
                function (item: any) {
                    return item.fileName !== "exchangerates.txt";
                });
        }

        //exclude templates for non baml platform
        if (userProfile.configCompanyName.toLowerCase() !== "baml") {
            vm.data = _.filter(vm.data,
                function (item: any) {
                    return item.fileName !== "esppcontcur.txt";
                });
        }

        if (!userProfile.enableDocumentManagement) {
            vm.data = _.filter(vm.data,
                function (item: any) {
                    return item.fileName !== "pptcontacts.txt";
                });
        }

        if (userProfile.roleId === 23) {

            vm.esppdata = _.filter(vm.data,
                function (item: any) {
                    return item.type.toLowerCase() === "espp" || item.type.toLowerCase() === "participant" || item.type.toLowerCase() === "accounting";
                });
            vm.gridOptions.data = vm.esppdata;
        }
        else if (userProfile.roleId === 1000) {
            vm.gridOptions.data = [
                {
                    type: "Restrictions",
                    templateName: "Assign Restrictions to Users",
                    fileName: "applyrestrictions.txt",
                    abstract: "Used to add/update restriction(s) assigned to Users."
                }
            ];

        }
        else {
            vm.gridOptions.data = vm.data;
        }

        
    }
})();