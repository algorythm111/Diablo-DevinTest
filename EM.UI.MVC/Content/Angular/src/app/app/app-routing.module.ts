import { NgModule } from '@angular/core';
import { RouterModule, Routes, UrlHandlingStrategy, UrlSegment } from '@angular/router';
import { EmptyComponent } from './empty/empty.component';

const angularJsRoutes = [
  'Dashboard'
];

const routes: Routes = [
  {
    path: '',
    redirectTo: 'em',
    pathMatch: 'full',
  },
  {
    path: 'em',
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'Dashboard/Index'
      },
      {
        path: 'Dashboard',
        loadChildren: () => import('../modules/angular/dashboard/dashboard.module')
          .then(m => m.DashboardModule)
      },
      {
        path: '**',
        component: EmptyComponent,
      },
    ],
  },
  {
    path: '**',
    component: EmptyComponent,
  },
];

export function isAngularJSUrl(url: UrlSegment[]) {
  return url.length === 0 ||
    angularJsRoutes.some(x => url[0].path.startsWith(x)) ? ({ consumed: url }) : null;
}

export class CustomHandlingStrategy implements UrlHandlingStrategy {
  shouldProcessUrl(url: any) { return url.toString().startsWith("/angular") || url.toString() === "/"; }
  extract(url: any) { return url; }
  merge(url: any, whole: any) { return url; }
}

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
