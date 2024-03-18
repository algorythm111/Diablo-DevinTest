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
  public profile: UserProfileModel;

  public dashboardMessages: DashboardMessageModel[];
  public announcements: DashboardMessageModel[] = [];
  public news: DashboardMessageModel[] = [];
  public alerts: DashboardMessageModel[] = [];

  public RouterConst = RouterConst;
  public RoleEnum = RoleEnum;

  private destroyed$: Subject<void> = new Subject<void>();
  private readonly showShareBalanceRoleIds = [22, 31, 32, 301, 601];

  public get showShareBalance(): boolean {
    return this.showShareBalanceRoleIds.some(i => i === this.profile?.roleId);
  }

  constructor(
    private dashboardService: DashboardService,
    private profileStateService: ProfileStateService,
    private titleService: Title
  ) { }

  private filterMessagesByType(models: DashboardMessageModel[], type: DashboardWidgetEnum): DashboardMessageModel[] {
    return models.filter(i => DashboardWidgetEnum[i.widget] === type);
  }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }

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
}
