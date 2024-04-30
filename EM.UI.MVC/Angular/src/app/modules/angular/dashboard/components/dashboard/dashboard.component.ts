import { Component, OnDestroy, OnInit } from '@angular/core';
import { RouterConst } from 'src/app/shared/consts/router.const';
import { DashboardService } from './shared/dashboard.service';
import { DashboardMessageModel } from './shared/models/dashboard-message.model';
import { DashboardWidgetEnum } from './shared/dashboard-widget.enum';
import { ProfileStateService } from 'src/app/shared/service/profile-state.service';
import { Subject, takeUntil } from 'rxjs';
import { UserProfileModel } from 'src/app/shared/models/user/user-profile.model';
import { RoleEnum } from 'src/app/shared/enums/role.enum';
import { Title } from "@angular/platform-browser";
@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss', './shared/dashboard-base.scss']
})
export class DashboardComponent implements OnDestroy, OnInit {
  public profile: UserProfileModel | null = null;

  public dashboardMessages: DashboardMessageModel[] | null = null;
  public announcements: DashboardMessageModel[] | null = null;
  public news: DashboardMessageModel[] | null = null;
  public alerts: DashboardMessageModel[] | null = null;

  public RouterConst = RouterConst;
  public RoleEnum = RoleEnum;

  private destroyed$: Subject<void> = new Subject<void>();
  private readonly showShareBalanceRoleIds = [22, 31, 32, 301, 601];

  public get showShareBalance(): boolean {
    return this.showShareBalanceRoleIds.some(i => i === this.profile?.roleId);
  }

  public get showMilestones(): boolean {
    const roleId = this.profile?.roleId;

    if (!roleId)
      return false;

    return (
      RoleEnum[roleId] === RoleEnum[RoleEnum.ESPP_Plan_Admin] ||
      RoleEnum[roleId] === RoleEnum[RoleEnum.ESPP_ACCOUNTING_ADMIN]
    );
  }

  constructor(
    private dashboardService: DashboardService,
    private profileStateService: ProfileStateService,
    private titleService: Title) { }

  ngOnInit(): void {
    this.titleService.setTitle('Dashboard');
    this.profileStateService.reloadProfile();

    this.dashboardService.getMessages()
      .subscribe(result => {
        this.dashboardMessages = result.data;

        this.news = this.filterMessagesByType(this.dashboardMessages, DashboardWidgetEnum.News);
        this.announcements = this.filterMessagesByType(this.dashboardMessages, DashboardWidgetEnum.Announcement);
        this.alerts = this.filterMessagesByType(this.dashboardMessages, DashboardWidgetEnum.Alert);
      });

    this.profileStateService.userProfile
      .pipe(takeUntil(this.destroyed$))
      .subscribe(result => {
        this.profile = result;
      });
  }

  private filterMessagesByType(models: DashboardMessageModel[], type: DashboardWidgetEnum): DashboardMessageModel[] {
    return models.filter(i => i.widget === DashboardWidgetEnum[type]).sort((i, ii) => i.id - ii.id);
  }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }
}
