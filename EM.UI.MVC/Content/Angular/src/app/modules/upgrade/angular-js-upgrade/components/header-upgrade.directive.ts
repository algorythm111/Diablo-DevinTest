

import { Directive, ElementRef, Injector, OnInit } from '@angular/core';
import { UpgradeComponent } from '@angular/upgrade/static';

@Directive({
  selector: 'app-nav-component'
})
export class AppNavUpgradeDirective extends UpgradeComponent implements OnInit {

  constructor(elementRef: ElementRef, injector: Injector) {
    super('navComponent', elementRef, injector);
  }
}