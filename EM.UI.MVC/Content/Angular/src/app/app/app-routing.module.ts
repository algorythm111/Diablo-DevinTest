import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { EmptyComponent } from './empty/empty.component';
import { RouterConst } from '../shared/consts/router.const';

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

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
