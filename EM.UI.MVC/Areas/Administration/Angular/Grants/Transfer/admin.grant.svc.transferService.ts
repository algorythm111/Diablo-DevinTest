class TransferService {
    public preselectedTransferees = { rows: [] };
    public totalAvailableRows = 0;
    public currentDisplayedRows = [];
    public isLoadingGrid = { active: true };
    public isGranteeListTouched = false;
    // TODO:Store the transfer reasons in backend and fetch the values from there.
    public transferReasons = ["Estate Planning", "Divorce", "Death", "Others"] as string[];
    public transferDetails = {
        transferDate: null as Date,
        transferReason: null as string,
        fullGrantTransfer: null as boolean,
        transferorDetails: null as admin.grants.TransferorDetails,
    };
    public transferGrantDetails = null;
    public validationErrorKey = 'invalidShares';
    public validationErrorKeyDividends = 'invalidDividends';
    public isLoading = false;
    public selectedGrants = null;
    public transactionId = 0;
    public transferDatas = [];
    public maskingRestrictions = this.$localStorage.userProfileLocal.maskingRestrictions;

    static readonly $inject = [
        "grantGateway",
        "gatewaySvc",
        "$q",
        "$localStorage",
        "$sessionStorage",
        "grantService",
        "uiAlertsService",
        "$uibModal",
        "$location"
    ];
    protocol = this.$location.protocol();
    host = this.$location.host();
    confirmUploadModal = this.protocol + "://" + this.host + "/em/Areas/Administration/Angular/Grants/Transfer/admin.part.model.transferPopupMessage.html";
    constructor(
        private readonly grantGateway: GrantGateway,
        private readonly gatewaySvc: GatewayService,
        private readonly $q: ng.IQService,
        private readonly $localStorage: LocalStorageService,
        private readonly $sessionStorage: ngStorage.StorageService,
        private readonly grantService: GrantService,
        private readonly uiAlertsService: uic.UiAlertsService,
        private readonly $uibModal: ng.ui.bootstrap.IModalService,
        private readonly $location: ng.ILocationService
    ) {

    }

    public get isGrantTransferEnabled() {
        return this.$localStorage.userProfileLocal.grantTransfersEnabled;
    }
    public isComponentMasked(componentName) {
        return this.maskingRestrictions.includes(componentName);
    }

    public async initializeTransferAccordians() {
        this.selectedGrants = this.$sessionStorage["transferor_grants_detail"];
        const oldEquityholderCodes = this.selectedGrants[0].transferees ? this.selectedGrants[0].transferees.map(t => t.participantId) : [];
        const newEquityholderCodes = this.preselectedTransferees.rows.map(t => t.equityHolderCode);

        if (this.arraysAreEqual(oldEquityholderCodes, newEquityholderCodes)) return;
        this.isLoading = true;

        this.selectedGrants.forEach(g => {
            g.vestingSchedules = [];
            g.sharesToTransfer = 0;
            g.dividendsToTransfer = 0;
            g.isAccordianOpen = true;
        });

        let transferees = this.preselectedTransferees.rows.map(t => ({
            participantId: t.equityHolderCode,
            participantName: t.lastName + ', ' + t.firstName,
            sharesToTransfer: null,
            dividendsToTransfer: null,
            ...t
        }));

        let vestingScheduleIds = this.selectedGrants.map(g => g.vestingScheduleId);
        let awardIds = this.selectedGrants.map(g => g.id);

        let vestingSchedulesData = await this.getVestingSchedules(vestingScheduleIds);
        let deTransferData = await this.getDETransferVestingSchedules(awardIds);

        for (let d of vestingSchedulesData) {
            let grant = this.selectedGrants.filter(g => g.vestingScheduleId == d.id)[0];
            if (grant.vestingSchedules.length == 0) {
                d.vestingSegments.forEach(vs => {
                    vs.transferees = angular.copy(transferees);
                    vs.vsSharesToTransfer = 0;
                    vs.vsDividendTotal = 0;
                    vs.isAccordianOpen = false;
                    let deVestingSegments = deTransferData.filter(de => de.awardId == grant.id)[0].deVestingSegments ?? null;
                    if (deVestingSegments != null && deVestingSegments.length > 0) {
                        vs.totalDividends = deVestingSegments.find(x => x.vestDate == vs.vestDate).shares ?? 0;
                    }
                    else {
                        vs.totalDividends = 0;
                    }
                });
                grant.vestingSchedules.push(d);
            }
            grant.transferees = angular.copy(transferees);
        }

        this.getCancellations(this.selectedGrants);
        this.isLoading = false;
    }

    public resetTransferDetails() {
        const d = new Date();
        const today = new Date(d.getFullYear(), d.getMonth(), d.getDate());
        this.transferDetails = {
            transferDate: today,
            transferReason: null,
            fullGrantTransfer: false,
            transferorDetails: null
        }
    }

    public getVestingSchedules(vestingScheduleIds) {
        const promise = this.grantGateway.getVestingSchedules(vestingScheduleIds);
        return promise;
    }

    public getDETransferVestingSchedules(awardId) {
        const promise = this.grantGateway.getDETransferVestingSchedules(awardId);
        return promise;
    }

    public getCancellations(grants) {
        grants.map(async grant => {
            try {
                let cancelPromise;
                if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(grant.awardType) >= 0) {
                    cancelPromise = this.grantGateway.getOptionsCancellations(grant.id);
                } else if (['RSU', 'RSA', 'RSP', 'CRSU', 'PIU'].indexOf(grant.awardType) >= 0) {
                    cancelPromise = this.grantGateway.getRestrictedAwardsCancellations(grant.id);
                } else if (['PSUM', 'PSUB', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM'].indexOf(grant.awardType) >= 0) {
                    cancelPromise = this.grantGateway.getPerformanceRestrictedAwardsCancellations(grant.id);
                } else if (['PNQ'].indexOf(grant.awardType) >= 0) {
                    cancelPromise = this.grantGateway.getPerformanceOptionsCancellations(grant.id);
                }

                const response = await cancelPromise;

                if (grant.cancellations.length === 0 && response.data && response.data.length > 0) {
                    grant.cancellations = response.data;
                }
            } catch (error) {
                console.error(`Error fetching cancellations for grant ID ${grant.id}:`, error);
            }
        });
    }

    private arraysAreEqual(arr1, arr2) {
        if (arr1.length !== arr2.length) {
            return false;
        }
        const sortedArr1 = arr1.slice().sort();
        const sortedArr2 = arr2.slice().sort();
        for (let i = 0; i < sortedArr1.length; i++) {
            if (sortedArr1[i] !== sortedArr2[i]) {
                return false;
            }
        }
        return true;
    }

    // get participant list
    public getParticipantList(pageSize, pageNum, asOfDate, filters, sort) {
        const participantListPromise =
            this.grantService.getParticipantList(pageSize, pageNum, asOfDate, filters, sort);
        return participantListPromise as Promise<any>;
    }

    public expandAllSegments() {
        this.selectedGrants.forEach(g => {
            g.isAccordianOpen = true;
            g.vestingSchedules[0].vestingSegments.forEach(vestingSchedule => {
                vestingSchedule.isAccordianOpen = true;
            });
        });
    }

    public getTotalSharesTransferred(grant) {
        let totalSharesTransferred = 0;
        for (let v of grant.vestingSchedules[0].vestingSegments) {
            for (let t of v.transferees) {
                if (t.sharesToTransfer > 0) {
                    totalSharesTransferred += t.sharesToTransfer;
                }
            }
        }

        return totalSharesTransferred;
    }

    public getTotalDividendsTransferred(grant) {
        let totalDividendsTransferred = 0;
        for (let v of grant.vestingSchedules[0].vestingSegments) {
            for (let t of v.transferees) {
                if (t.dividendsToTransfer > 0) {
                    totalDividendsTransferred += t.dividendsToTransfer;
                }
            }
        }

        return totalDividendsTransferred;
    }

    public async createNewGrants() {
        let newGrants = [];
        let hash = [];
        let referenceId = this.uuidv4();
        for (let g of this.selectedGrants) {
            try {
                const transactionResponse = await this.grantService.getNewTransferTransactionId();
                if (transactionResponse.data) {
                    this.transactionId = transactionResponse.data.transactionId;
                }

            } catch (error) {
                this.uiAlertsService.createErrorAlert(error);
            }
            const totalSharesTransferred = this.getTotalSharesTransferred(g);
            const totalDividendsTransferred = this.getTotalDividendsTransferred(g);

            for (let v of g.vestingSchedules[0].vestingSegments) {
                for (let t of v.transferees) {
                    if (t.sharesToTransfer > 0 || t.dividendsToTransfer > 0) {
                        let grant = null;

                        if (!hash.includes(g.grantNumber + '-' + t.participantId + '-' + g.planId)) {
                            grant = this.constructGrant(g, t, t.sharesToTransfer, t.dividendsToTransfer, this.transactionId, totalSharesTransferred, totalDividendsTransferred, referenceId, g.equityHolder.id, t.id);
                            grant.transferData.cancellation.vestingAsOfdate = new Date(g.vestingSchedules[g.vestingSchedules.length - 1].vestingStart);
                            hash.push(g.grantNumber + '-' + t.participantId + '-' + g.planId);
                            newGrants.push(grant);
                        }
                        else {
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).sharesGranted += t.sharesToTransfer + t.dividendsToTransfer;
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.sharesTransferred += t.sharesToTransfer;
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.dividendsTransferred += t.dividendsToTransfer;
                        }

                        // Adding number of shares to be cancelled from each vesting segment
                        if (newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.cancellation.vestingSegments.find(c => c.segmentNumber == v.segmentNumber) == undefined) {
                            let cancellation = {
                                segmentNumber: v.segmentNumber,
                                shares: v.shares,
                                vestDate: v.vestDate,
                                vestFrequency: v.vestFrequency,
                                processed: v.processed,
                                cancelledShares: v.cancelledShares,
                                cancelShares: t.sharesToTransfer,
                                cancellationReason: "Transfer",
                                expenseTreatment: null
                            }
                            let dividendCancellation = {
                                segmentNumber: v.segmentNumber,
                                shares: v.totalDividends,
                                vestDate: v.vestDate,
                                vestFrequency: v.vestFrequency,
                                processed: v.processed,
                                cancelledShares: v.cancelledShares,
                                cancelShares: t.dividendsToTransfer,
                                cancellationReason: "Transfer",
                                expenseTreatment: null
                            }

                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.cancellation.vestingSegments.push(cancellation);
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.vestingSchedules.push(g.vestingSchedules[0]);
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.deuCancellationSegments.push(dividendCancellation);
                        }
                        else {
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.cancellation.vestingSegments.find(c => c.segmentNumber == v.segmentNumber).cancelShares += t.sharesToTransfer;
                            newGrants.find(gr => gr.parentGrantNumber == g.grantNumber && gr.equityHolder.participantId == t.participantId && gr.planId == g.planId).transferData.deuCancellationSegments.find(c => c.segmentNumber == v.segmentNumber).cancelShares += t.dividendsToTransfer;
                        }
                    }
                }
            }
        }
        const promises = [];
        const grantTypesTobeCreated = [];
        let nqsos = newGrants.filter(g => g.awardType == 'NQSO');
        let csar = newGrants.filter(g => g.awardType == 'CSAR');
        let ssar = newGrants.filter(g => g.awardType == 'SSAR');
        let iso = newGrants.filter(g => g.awardType == 'ISO');
        let pnq = newGrants.filter(g => g.awardType == 'PNQ');
        let rsa = newGrants.filter(g => g.awardType == 'RSA');
        let rsu = newGrants.filter(g => g.awardType == 'RSU');
        let rsp = newGrants.filter(g => g.awardType == 'RSP');
        let crsu = newGrants.filter(g => g.awardType == 'CRSU');
        let psum = newGrants.filter(g => g.awardType == 'PSUM');
        let psub = newGrants.filter(g => g.awardType == 'PSUB');
        let pssm = newGrants.filter(g => g.awardType == 'PSSM');
        let pssb = newGrants.filter(g => g.awardType == 'PSSB');
        let cpsum = newGrants.filter(g => g.awardType == 'CPSUM');
        let cpsub = newGrants.filter(g => g.awardType == 'CPSUB');
        let ppiu = newGrants.filter(g => g.awardType == 'PIU' && g.PiuVestingType == "Performance Based");
        let piu = newGrants.filter(g => g.awardType == 'PIU' && g.PiuVestingType == "Time Based");

        if (nqsos.length > 0) {
            promises.push(this.grantService.createNQSO(nqsos, false));
            grantTypesTobeCreated.push("NQSO");
        }
        if (csar.length > 0) {
            promises.push(this.grantService.createCSAR(csar, false));
            grantTypesTobeCreated.push("CSAR");
        }
        if (ssar.length > 0) {
            promises.push(this.grantService.createSSAR(ssar, false));
            grantTypesTobeCreated.push("SSAR");
        }
        if (iso.length > 0) {
            promises.push(this.grantService.createISO(iso, false, false, false));
            grantTypesTobeCreated.push("ISO");
        }
        if (pnq.length > 0) {
            promises.push(this.grantService.createPNQ(pnq, false));
            grantTypesTobeCreated.push("PNQ");
        }
        if (rsa.length > 0) {
            promises.push(this.grantService.createRSA(rsa, false));
            grantTypesTobeCreated.push("RSA");
        }
        if (rsu.length > 0) {
            promises.push(this.grantService.createRSU(rsu, false));
            grantTypesTobeCreated.push("RSU");
        }
        if (rsp.length > 0) {
            promises.push(this.grantService.createRSP(rsp, false));
            grantTypesTobeCreated.push("RSP");
        }
        if (crsu.length > 0) {
            promises.push(this.grantService.createCRSU(crsu, false));
            grantTypesTobeCreated.push("CRSU");
        }
        if (psum.length > 0) {
            promises.push(this.grantService.createPSUM(psum, false));
            grantTypesTobeCreated.push("PSU");
        }
        if (psub.length > 0) {
            promises.push(this.grantService.createPSUB(psub, false));
            grantTypesTobeCreated.push("PSU");
        }
        if (pssm.length > 0) {
            promises.push(this.grantService.createPSSM(pssm, false));
            grantTypesTobeCreated.push("PSS");
        }
        if (pssb.length > 0) {
            promises.push(this.grantService.createPSSB(pssb, false));
            grantTypesTobeCreated.push("PSS");
        }
        if (cpsum.length > 0) {
            promises.push(this.grantService.createCPSUM(cpsum, false));
            grantTypesTobeCreated.push("CPSU");
        }
        if (cpsub.length > 0) {
            promises.push(this.grantService.createCPSUB(cpsub, false));
            grantTypesTobeCreated.push("CPSU");
        }
        if (ppiu.length > 0) {
            promises.push(this.grantService.createPPIU(ppiu, false, false));
            grantTypesTobeCreated.push("PIU");
        }
        if (piu.length > 0) {
            promises.push(this.grantService.createPIU(piu, false, false));
            grantTypesTobeCreated.push("PIU");
        }

        this.uiAlertsService.clearAlerts();
        this.isLoading = true;
        let completionCount = 0;
        promises.forEach((item, index) => {
            item.then((results) => {
                let successCount = 0;
                completionCount++;
                let creatednewOptionIds = []
                let creatednewAwardIds = [];
                let options = ["ISO", "NQSO", "CSAR", "SSAR", "PNQ"];
                let awards = ["RSU", "RSA", "RSP", "PSU", "PSS", "CRSU", "CPSU", "PIU"];
                const grantType = grantTypesTobeCreated[index];
                if (options.includes(grantType)) {
                    creatednewOptionIds.push(...results.createdIds);
                } else if (awards.includes(grantType)) {
                    creatednewAwardIds.push(...results.createdIds);
                }

                let data = {
                    "OptionIds": creatednewOptionIds,
                    "AwardIds": creatednewAwardIds
                };
                this.getGrantNumbersPostTransfer(data, [], newGrants, completionCount, promises.length);
                var datas = this.selectedGrants;
            }).catch(err => {
                completionCount++;
                let result = [];
                result.push(err.data);
                let data = this.genrateAwardOptionIds(result, err.resource[0].awardType);
                this.getGrantNumbersPostTransfer(data, err.data.warnings, err.resource, completionCount, promises.length);
            }).finally(() => {

            });

        })
    }

    private genrateAwardOptionIds(results, grantTypesTobeCreated) {
        let options = ["ISO", "NQSO", "CSAR", "SSAR", "PNQ"];
        let awards = ["RSU", "RSA", "RSP", "PSU", "PSS", "CRSU", "CPSU", "PIU"];
        let creatednewOptionIds = [];
        let creatednewAwardIds = [];

        if (options.includes(grantTypesTobeCreated)) {
            creatednewOptionIds.push(...results[0].createdIds);
        } else if (awards.includes(grantTypesTobeCreated)) {
            creatednewAwardIds.push(...results[0].createdIds);
        }

        let data = {
            "OptionIds": creatednewOptionIds,
            "AwardIds": creatednewAwardIds
        };
        return data;
    }

    private getGrantNumbersPostTransfer(data, failedTranId, transferGrantData: object, completionCount, total) {

        let getChildgrantnumbersPromise = this.grantService.getGrantNumbersPostTransfer(data);
        getChildgrantnumbersPromise.then((response) => {
            if (response.data) {
                let transfererDetail = this.transferDetails.transferorDetails;
                const grantNumbers = response.data.map(grant => {
                    return `Transaction ID : ${grant.transactionId} ; New transferee grant created : ${grant.grantnumber.join(', ')}`
                }).join('\n');
                let finalMsg = [];


                response.data.forEach((successData, index) => {
                    const transferPopupData = {} as admin.grants.ITransferPopupMessage;
                    const successTransferData = Object.values(transferGrantData).filter(x => x.transferData).filter(x => x.transferData.transactionId == successData.transactionId);
                    transferPopupData.transactionId = successData.transactionId;
                    transferPopupData.status = "success";
                    transferPopupData.grantNumber = successTransferData[0].parentGrantNumber;
                    transferPopupData.transferrer = transfererDetail.lastName + ", " + transfererDetail.firstName;
                    transferPopupData.transferTo = successData.grantnumber;
                    this.transferDatas.push(transferPopupData);
                });
                failedTranId.forEach((failedId, index) => {
                    const transferPopupData = {} as admin.grants.ITransferPopupMessage;
                    const failedTransferData = Object.values(transferGrantData).filter(x => x.transferData).filter(x => x.transferData.transactionId == failedId);
                    transferPopupData.transactionId = failedId;
                    transferPopupData.grantNumber = failedTransferData[0].parentGrantNumber;
                    transferPopupData.transferrer = transfererDetail.lastName + ", " + transfererDetail.firstName;
                    transferPopupData.status = "error";
                    this.transferDatas.push(transferPopupData);
                })

                this.isLoading = false;
                if (completionCount == total) {
                    this.isLoading = false;
                    this.openUploadConfirmationModal(this.transferDatas);
                }

                //this.uiAlertsService.success(`Transfer Process Completed Successfully ; \n${grantNumbers}`);
            }
        }).catch(error => {
            this.uiAlertsService.createErrorAlert(error)
        });
    }

    public openUploadConfirmationModal(result) {
        var modalInstance = this.$uibModal.open({
            templateUrl: this.confirmUploadModal,
            controller: 'transferPopupConfirmation',
            controllerAs: 'ctrl',
            backdrop: 'static', 
            keyboard: false,
            size: '',
            resolve:
            {
                label: function () {
                    return 'Transfer Completion Status';
                },
                transferResult: function () {
                    return result;
                }
            }
        }).result.then(() => {
        });
    }

    private getAwardType(originalAwardType: string, pptRelationship: string): string {
        if (originalAwardType === "ISO" && pptRelationship === "Non-Employee") {
            return "NQSO"
        }
        else
            return originalAwardType
    }

    private constructGrant(newGrant, ppt, sharesTransferred, dividendsTransferred, transactionId, totalSharesTransferred, totalDividendsTransferred, refId, parentId, childId) {
        let grant = {} as any;
        grant.stockExchangeCurrency = newGrant.StockExchangeCurrency;
        grant.grantPriceInput = newGrant.grantPriceInput;
        grant.accountingCreateDate = newGrant.accountingCreateDate;
        grant.awardComment = '';
        grant.awardLabels = newGrant.awardLabels;
        grant.parentGrantNumber = newGrant.grantNumber;
        grant.awardNumber = null;
        grant.awardProcessingDefaults = [];
        grant.awardStatus = "Pending";
        grant.awardSuspensionType = newGrant.awardSuspensionType;
        grant.awardType = this.getAwardType(newGrant.grantType, ppt.equityHolderCompanyInfo?.relationship);
        grant.cancelledShares = 0;
        grant.deferCertificateUntilPurchase = false;
        grant.dividendEquivalentType = '';
        grant.employeeAwardAccountingMethod = newGrant.employeeAwardAccountingMethod;
        grant.equityHolder = ppt;
        grant.exerciseRequiresApproval = false;
        grant.exercisableSharesVested = 0;
        grant.expenseOverrides = newGrant.expenseOverrides;
        grant.expenseStartType = newGrant.expenseStartType;
        grant.fairValueOverrides = newGrant.fairValueOverrides;
        grant.filingDate83b = null;
        grant.fmVatGrant = 0;
        grant.forfeitureRateOverrides = newGrant.forfeitureRateOverrides;
        grant.grantActionSetup = "None";
        grant.grantActionStatus = "None";
        grant.grantDate = newGrant.grantDate;
        grant.grantPackageCode = null;
        grant.grantPrice = newGrant.grantPrice;
        if (
            (newGrant.grantType === 'ISO' ||
                newGrant.grantType === 'NQSO' ||
                newGrant.grantType === 'CSAR' ||
                newGrant.grantType === 'SSAR' ||
                newGrant.grantType === 'PNQ') &&
            newGrant.grantPriceInput != null
        ) {
            grant.grantPriceInput = newGrant.grantPriceInput;
            grant.grantPriceInput.value = newGrant.grantPrice;
            grant.grantPriceInput.exchangeRate = 1;
        }

        grant.grantStatus = "Pending";
        grant.id = 0;
        grant.grantIdModified = newGrant.grantIdModified;
        grant.incrementalShares = 0;
        grant.linkedGAAPModifiedCancelledOptions = [];
        grant.linkedCancelledGrant = "";
        grant.linkedRegrant = "";
        grant.marketPrice = 0;
        grant.marketPriceAtAward = newGrant.marketPriceAtAward;
        grant.minimumPerformanceFactor = newGrant.minimumPerformanceFactor;
        grant.maximumPerformanceFactor = newGrant.maximumPerformanceFactor;
        grant.opted83bElection = false;
        grant.optionExpirationDate = newGrant.optionExpirationDate;
        grant.performanceMetricSegments = [];
        grant.performanceSchedule = null;
        grant.PerformanceScheduleId = newGrant.performanceScheduleId;
        grant.performanceTreatmentType = newGrant.performanceTreatmentType;
        grant.planId = newGrant.planId;
        grant.planProvisionOverride = {
            allowEarlyExercise: newGrant.allowEarlyExercise,
            requireExerciseApproval: newGrant.requireExerciseApproval,
            terminationOverrides: newGrant.terminationOverrides
        };
        grant.purchasePrice = 0;
        grant.releaseAtTermination = false;
        grant.releaseDateAfterDeferral = null;
        grant.retirementEligibilityDate = null;
        grant.servicePeriodOverrides = newGrant.servicePeriodOverrides;
        grant.shareBalance = newGrant.shareBalance;
        grant.sharesCancelled = newGrant.sharesCancelled;
        grant.sharesGranted = sharesTransferred + dividendsTransferred;
        grant.sharesCancelledDueToPerformance = 0;
        grant.sharesScheduledToVest = 0;
        grant.sharesWithheldForTaxes = 0;
        grant.specialInstructions = "None";
        grant.supportsEarlyExercise = false;
        grant.suspenseEffectiveDate = null;
        grant.suspenseReleaseDate = null;
        grant.systemEntryDate = new Date();
        grant.targetSharesGranted = 0;
        grant.treatmentOfUnvestedSharesOnTerm = {};
        grant.customExpensingDates = newGrant.customExpensingDates;
        grant.doNotExpense = false;
        grant.vestingStartDate = newGrant.vestingStartDate;
        grant.vestingTemplateId = newGrant.vestingTemplateId;
        if (newGrant.grantType == 'PNQ') {
            grant.performanceAwardType = "Banking"; // for new grant
            grant.vestingScheduleId = 0;
        }
        else if (
            newGrant.grantType === 'RSA' ||
            newGrant.grantType === 'RSU' ||
            newGrant.grantType === 'RSP' ||
            newGrant.grantType === 'CRSU'
        ) {
            grant.vestingScheduleId = 0;
        }
        else if (newGrant.grantType === 'PSUM' || newGrant.grantType === 'PSUB' ||
            newGrant.grantType === 'CPSUM' || newGrant.grantType === 'CPSUB' ||
            newGrant.grantType === 'PSSM' || newGrant.grantType === 'PSSB'
        ) {
            grant.performanceAwardType = newGrant.performanceAwardType;
            grant.PerformanceSchedule = newGrant.performanceSchedule;
            grant.PerformanceScheduleId = newGrant.performanceScheduleId;
            grant.vestingScheduleId = 0;        // For Performance grant types, vesting schedule id should be given 0
        }
        else {
            grant.performanceAwardType = "";
            grant.vestingScheduleId = 0;
        }
        grant.validationMessage = "";
        grant.originalSharesGranted = newGrant.originalSharesGranted;
        grant.originalSharesAwarded = 0;
        grant.piuVestingType = "";
        grant.piuReq100PctVesting = false;
        grant.piuDistributionMethod = "";
        grant.taxationRetirementEligible = newGrant.taxationRetirementEligible;
        grant.ruleUid = null;
        grant.taxationRuleUid = null;
        if (newGrant.grantType == 'PIU') {
            grant.PiuVestingType = newGrant.piuVestingType;
            grant.PiuDistributionMethod = newGrant.PiuDistributionMethod;
            grant.PIUREQ100PCTVESTING = newGrant.piureQ100PCTVESTING;
            grant.PiuSharesRepurchased = newGrant.piuSharesRepurchased;
            grant.PiuDistributionMethod = newGrant.piuDistributionMethod;
            grant.vestingScheduleId = 0;

            grant.PerformanceAwardType = newGrant.performanceAwardType;
            grant.PerformanceSchedule = newGrant.performanceSchedule;
            grant.PerformanceScheduleId = newGrant.performanceScheduleId;
        }
        grant.transferData = {
            transactionId: transactionId,
            parentOptionId: (['ISO', 'NQSO', 'CSAR', 'SSAR', 'PNQ'].includes(grant.awardType)) ? newGrant.id : null,
            parentAwardId: (['RSA', 'RSU', 'RSP', 'CRSU', 'PSUM', 'PSUB', 'CPSUM', 'CPSUB', 'PSSM', 'PSSB', 'PIU'].includes(grant.awardType)) ? newGrant.id : null,
            sharesTransferred: sharesTransferred,
            dividendsTransferred: dividendsTransferred,
            transferDate: this.transferDetails.transferDate,
            transferReason: this.transferDetails.transferReason,
            transferType: this.transferDetails.fullGrantTransfer,
            referenceId: refId,
            cancellation: {
                cancellationDate: this.transferDetails.transferDate,
                effectiveDate: this.transferDetails.transferDate,
                deuCancellations: [],
                repurchaseLatestDate: null,
                vestingAsOfdate: newGrant.vestingSchedules[0].vestingStartDate,
                vestingSegments: []
            },
            vestingSchedules: [],
            deuCancellationSegments: [],
            totalSharesTransferred: totalSharesTransferred,
            totalDividendsTransferred: totalDividendsTransferred,
            parentId: parentId,
            childId: childId
        };


        return grant;
    }
    private uuidv4() {
        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'
            .replace(/[xy]/g, function (c) {
                const r = Math.random() * 16 | 0,
                    v = c == 'x' ? r : (r & 0x3 | 0x8);
                return v.toString(16);
            });
    }
}

angular.module('admin.grants').service('transferService', TransferService);
