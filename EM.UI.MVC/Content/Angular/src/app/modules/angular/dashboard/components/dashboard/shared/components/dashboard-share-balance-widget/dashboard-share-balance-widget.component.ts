import { Component, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { RouterConst } from 'src/app/shared/consts/router.const';
import { PlanModel } from 'src/app/shared/models/plan/plan.model';
import { PlanService } from 'src/app/shared/service/http-service/plan.service';
import { ProfileStateService } from 'src/app/shared/service/profile-state.service';

@Component({
  selector: 'app-dashboard-share-balance-widget',
  templateUrl: './dashboard-share-balance-widget.component.html',
  styleUrls: ['./dashboard-share-balance-widget.component.scss', '../../dashboard-base.scss']
})
export class DashboardShareBalanceWidgetComponent implements OnDestroy {

  public data: PlanModel[] | null = null;
  public RouterConst = RouterConst;

  private destroyed$: Subject<void> = new Subject<void>();

  constructor(
    private planService: PlanService
  ) {

    this.planService.getPlans()
      .subscribe(result => this.data = result.data);
  }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }
}
