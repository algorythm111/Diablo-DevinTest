import { Component, Input } from '@angular/core';
import { DashboardMessageModel } from '../../models/dashboard-message.model';

@Component({
  selector: 'app-dashboard-announcements',
  templateUrl: './dashboard-announcements.component.html',
  styleUrls: ['./dashboard-announcements.component.scss', '../../dashboard-base.scss']
})
export class DashboardAnnouncementsComponent {
  @Input() messages: DashboardMessageModel[] = [];
}
