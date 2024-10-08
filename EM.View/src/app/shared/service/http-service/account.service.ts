import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserProfileModel } from '../../models/user/user-profile.model';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private readonly endpoint: string = '/account';

  constructor(private httpClient: HttpClient) { }

  public getProfile(): Observable<UserProfileModel> {
    return this.httpClient.get<UserProfileModel>(`${this.endpoint}/profile`);
  }
}
