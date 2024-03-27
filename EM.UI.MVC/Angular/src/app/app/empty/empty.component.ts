import { Component } from '@angular/core';

@Component({
  selector: 'app-empty',
  templateUrl: './empty.component.html',
  styleUrls: ['./empty.component.scss']
})
export class EmptyComponent {
  constructor() {
    // to initialize mvc route; remove after full angular migration;
    window.location.reload();
  }
}
