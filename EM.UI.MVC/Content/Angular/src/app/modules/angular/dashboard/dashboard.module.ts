import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { DashboardRoutingModule } from './dashboard-routing.module';
import { DashboardAnnouncementsComponent } from './components/dashboard/shared/components/dashboard-announcements/dashboard-announcements.component';
import { DashboardTextWidgetComponent } from './components/dashboard/shared/components/dashboard-text-widget/dashboard-text-widget.component';
import { DashboardNewsWidgetComponent } from './components/dashboard/shared/components/dashboard-news-widget/dashboard-news-widget.component';
import { DashboardShareBalanceWidgetComponent } from './components/dashboard/shared/components/dashboard-share-balance-widget/dashboard-share-balance-widget.component';
import { DashboardEsppMilestonesWidgetComponent } from './components/dashboard/shared/components/dashboard-espp-milestones-widget/dashboard-espp-milestones-widget.component';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { DecimalNumberPipe } from 'src/app/shared/pipes/decimal-number.pipe';
import {DecimalPipe} from '@angular/common';
import { UiModule } from '../ui-module/ui.module';

@NgModule({
  declarations: [
    DashboardComponent,
    DashboardAnnouncementsComponent,
    DashboardTextWidgetComponent,
    DashboardNewsWidgetComponent,
    DashboardShareBalanceWidgetComponent,
    DashboardEsppMilestonesWidgetComponent,
    DecimalNumberPipe
  ],
  imports: [
    CommonModule,
    DashboardRoutingModule,
    MatProgressSpinnerModule,
    UiModule
  ],
  providers: [
    DecimalPipe,
    DecimalNumberPipe
  ]
})
export class DashboardModule { }
