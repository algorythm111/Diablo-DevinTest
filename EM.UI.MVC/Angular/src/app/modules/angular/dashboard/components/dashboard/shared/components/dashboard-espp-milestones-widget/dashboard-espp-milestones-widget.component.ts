import { Component, OnInit } from '@angular/core';
import { DashboardService } from '../../dashboard.service';
import { EsppMilestoneModel } from '../../models/espp-milestone.model';
import { RouterConst } from 'src/app/shared/consts/router.const';

@Component({
  selector: 'app-dashboard-espp-milestones-widget',
  templateUrl: './dashboard-espp-milestones-widget.component.html',
  styleUrls: ['./dashboard-espp-milestones-widget.component.scss', '../../dashboard-base.scss']
})
export class DashboardEsppMilestonesWidgetComponent implements OnInit {

  public data: EsppMilestoneModel[] = [];
  public RouterConst = RouterConst;

  public constructor(private dashboardService: DashboardService) { }

  public ngOnInit(): void {
    this.dashboardService.getEsppMilestones()
      .subscribe(result => this.data = result.data);
  }
}
