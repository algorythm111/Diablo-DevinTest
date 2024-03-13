import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app-component/app.component';
import { UpgradeModule } from '@angular/upgrade/static';
import { LocationUpgradeModule } from '@angular/common/upgrade';
import { EmptyComponent } from './empty/empty.component';
import { UiModule } from '../modules/angular/ui-module/ui.module';
import { ApiInterceptor } from '../shared/interceptors/api.interceptor';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { AuthInterceptor } from '../shared/interceptors/auth.interceptor';
import { AngularJsLazyLoadModule } from '../modules/upgrade/angular-js-upgrade/angular-js-lazy-load/angular-js-lazy-load.module';
import { APP_BASE_HREF } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';

@NgModule({
  declarations: [
    AppComponent,
    EmptyComponent,
  ],
  imports: [
    // uncomment in case of ngUpgradeUsage; and store upgraded modules there;
    // AngularJsUpgradeModule,
    AngularJsLazyLoadModule,
    BrowserModule,
    AppRoutingModule,
    UiModule,
    UpgradeModule,
    HttpClientModule,
    LocationUpgradeModule.config({
      useHash: false,
      hashPrefix: ''
    })
  ],
  providers: [
    {
      provide: '$scope',
      useExisting: '$rootScope',
    },
    {
      provide: HTTP_INTERCEPTORS, useClass: ApiInterceptor, multi: true
    },
    {
      provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true
    },
    {
      provide: APP_BASE_HREF, useValue: '/'
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
