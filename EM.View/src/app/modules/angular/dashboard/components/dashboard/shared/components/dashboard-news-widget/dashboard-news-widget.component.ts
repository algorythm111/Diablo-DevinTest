import { Component, Input } from '@angular/core';
import { DashboardMessageModel } from '../../models/dashboard-message.model';

@Component({
  selector: 'app-dashboard-news-widget',
  templateUrl: './dashboard-news-widget.component.html',
  styleUrls: ['./dashboard-news-widget.component.scss']
})
export class DashboardNewsWidgetComponent {
  @Input() messages: DashboardMessageModel[] = [];
}
