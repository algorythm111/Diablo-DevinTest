export class DashboardMessageModel {
    public id: number;
    public roleId: number; // RoleEnum
    public messageTitle: string;
    public message: string;
    public widget: string; // DashboardWidgetEnum
    public firstDisplayDate: Date;
    public lastDisplayDate: Date;
}