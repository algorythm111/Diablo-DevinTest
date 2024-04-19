export class UserProfileModel {

    constructor(
        companyName: string,
        roleId: number,
        roleName: string,
        companyId: number,
        sharePrecision: number,
        lastload: Date
    ) {
        this.companyName = companyName;
        this.roleId = roleId;
        this.roleName = roleName;
        this.companyId = companyId;
        this.sharePrecision = sharePrecision;
        this.lastload = lastload;
    }

    public companyName: string;
    public roleId: number; // RoleEnum
    public roleName: string;
    public companyId: number;
    public sharePrecision: number;
    public lastload: Date;
    public companyCity?: string;
    public companyState?: string;
}
