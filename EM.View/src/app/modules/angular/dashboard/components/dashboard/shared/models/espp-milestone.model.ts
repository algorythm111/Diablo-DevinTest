export class EsppMilestoneModel {

    constructor(
        category: string,
        name: string,
        offeringPeriodId: number,
        pPEPId?: number,
        milestoneDate?: Date
    ) {
        this.category = category;
        this.name = name;
        this.offeringPeriodId = offeringPeriodId;
        this.ppepId = pPEPId;
        this.milestoneDate = milestoneDate;
    }

    public category: string;
    public name: string;
    public offeringPeriodId: number;
    public ppepId?: number;
    public milestoneDate?: Date;
}
