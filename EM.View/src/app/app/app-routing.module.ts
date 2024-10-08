import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { EmptyComponent } from './empty/empty.component';
import { RouterConst } from '../shared/consts/router.const';
import { DashboardModule } from '../modules/angular/dashboard/dashboard.module';

// Do not use lazy loading until upgrade to angular 17
// We deploying Angular application as part of MVC application
// And route different from actual bundle location
// we can fix it by specifying base href, but it mess with old angularJs pages/header
// and relative links that we received as string and injecting to some html content
// after upgrade we can use --deploy-url that should fix all this problems
// working on it

const routes: Routes = [
  {
    path: '',
    redirectTo: RouterConst.Portal,
    pathMatch: 'full',
  },
  {
    path: RouterConst.Portal,
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: `${RouterConst.Dashboard.Root}/${RouterConst.Dashboard.Index}`
      },
      {
        path: RouterConst.Dashboard.Root,
        loadChildren: () => DashboardModule,
        // loadChildren: () => import('../modules/angular/dashboard/dashboard.module')
        //   .then(m => m.DashboardModule)
      }
    ],
  },
  {
    path: '**',
    component: EmptyComponent,
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
