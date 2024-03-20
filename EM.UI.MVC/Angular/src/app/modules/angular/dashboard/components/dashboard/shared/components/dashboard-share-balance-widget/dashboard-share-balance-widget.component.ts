import { Component, OnDestroy } from '@angular/core';
import { Subject } from 'rxjs';
import { RouterConst } from 'src/app/shared/consts/router.const';
import { PlanModel } from 'src/app/shared/models/plan/plan.model';
import { PlanService } from 'src/app/shared/service/http-service/plan.service';

@Component({
  selector: 'app-dashboard-share-balance-widget',
  templateUrl: './dashboard-share-balance-widget.component.html',
  styleUrls: ['./dashboard-share-balance-widget.component.scss', '../../dashboard-base.scss']
})
export class DashboardShareBalanceWidgetComponent implements OnDestroy, OnInit {

  public data: PlanModel[] | null = null;
  public RouterConst = RouterConst;

  private destroyed$: Subject<void> = new Subject<void>();

  constructor(
    private planService: PlanService,
    private profileStateService: ProfileStateService
  ) { }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }

  ngOnInit(): void {
    this.planService.getPlans()
      .subscribe(result => this.data = result.data);
  }
}
