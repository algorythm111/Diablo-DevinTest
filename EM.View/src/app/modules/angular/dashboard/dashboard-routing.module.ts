import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { RouterConst } from 'src/app/shared/consts/router.const';

const routes: Routes = [
  {
    path: '',
    redirectTo: RouterConst.Dashboard.Index,
    pathMatch: 'full',
  },
  {
    path: RouterConst.Dashboard.Index,
    component: DashboardComponent,
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DashboardRoutingModule { }
