export class PlanModel {

    constructor(
        id: number,
        planName: string,
        currentReserveShares: number
    ) {
        this.id = id;
        this.planName = planName;
        this.currentReserveShares = currentReserveShares;
    }

    public id: number;
    public planName: string;
    public currentReserveShares: number;

    // frontend fields;
    public url: string = "";
}