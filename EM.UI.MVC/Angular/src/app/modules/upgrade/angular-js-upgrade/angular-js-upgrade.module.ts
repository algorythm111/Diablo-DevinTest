import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AngularJSUiComponentUpgradeDirective } from './components/angular-js-ui-upgrade.directive';
import { AppNavUpgradeDirective } from './components/header-upgrade.directive';



@NgModule({
  declarations: [
    AngularJSUiComponentUpgradeDirective,
    AppNavUpgradeDirective
  ],
  imports: [
    CommonModule,
  ],
  exports: [
    AngularJSUiComponentUpgradeDirective,
    AppNavUpgradeDirective
  ]
})
export class AngularJsUpgradeModule { }
