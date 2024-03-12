import { Directive, ElementRef, Injector, OnInit } from '@angular/core';
import { UpgradeComponent } from '@angular/upgrade/static';

@Directive({
  selector: 'app-angular-js-ui-upgrade'
})
export class AngularJSUiComponentUpgradeDirective extends UpgradeComponent implements OnInit {

  constructor(elementRef: ElementRef, injector: Injector) {
    super('angularJsComponentWrapper', elementRef, injector);
  }
}