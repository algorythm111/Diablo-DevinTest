import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResultModel } from 'src/app/shared/models/pagination/paginated-result.model';
import { DashboardMessageModel } from './models/dashboard-message.model';
import { EsppMilestoneModel } from './models/espp-milestone.model';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private readonly endpoint: string = '/home';

  constructor(private httpClient: HttpClient) { }

  public getMessages(): Observable<PaginatedResultModel<DashboardMessageModel>> {
    return this.httpClient.get<PaginatedResultModel<DashboardMessageModel>>(`${this.endpoint}/messages`);
  }

  public getEsppMilestones(): Observable<PaginatedResultModel<EsppMilestoneModel>> {
    return this.httpClient.get<PaginatedResultModel<EsppMilestoneModel>>(`${this.endpoint}/esppmilestone`);
  }
}
