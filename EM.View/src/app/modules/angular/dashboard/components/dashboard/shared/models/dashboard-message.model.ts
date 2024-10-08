export class DashboardMessageModel {

    constructor(
        id: number,
        roleId: number,
        messageTitle: string,
        message: string,
        widget: string,
        firstDisplayDate: Date,
        lastDisplayDate: Date
    ) {
        this.id = id;
        this.roleId = roleId;
        this.messageTitle = messageTitle;
        this.message = message;
        this.widget = widget;
        this.firstDisplayDate = firstDisplayDate;
        this.lastDisplayDate = lastDisplayDate;
    }

    public id: number;
    public roleId: number; // RoleEnum
    public messageTitle: string;
    public message: string;
    public widget: string; // DashboardWidgetEnum
    public firstDisplayDate: Date;
    public lastDisplayDate: Date;
}