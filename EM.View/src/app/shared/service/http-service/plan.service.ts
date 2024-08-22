import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResultModel } from '../../models/pagination/paginated-result.model';
import { PlanModel } from '../../models/plan/plan.model';

@Injectable({
  providedIn: 'root'
})
export class PlanService {
  private readonly endpoint: string = '/plan';

  constructor(private httpClient: HttpClient) { }

  public getPlans(): Observable<PaginatedResultModel<PlanModel>> {
    return this.httpClient.get<PaginatedResultModel<PlanModel>>(`${this.endpoint}`);
  }
}
