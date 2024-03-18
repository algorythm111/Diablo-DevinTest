import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-dashboard-text-widget',
  templateUrl: './dashboard-text-widget.component.html',
  styleUrls: ['./dashboard-text-widget.component.scss']
})
export class DashboardTextWidgetComponent {
  @Input() iconClass: string = '';
  @Input() headerText: string= '';
}
