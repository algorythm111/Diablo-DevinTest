import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { UserProfileModel } from '../models/user/user-profile.model';
import { UserProfileStorageHelper } from '../helper/storage/components/user-profile-storage.helper';
import { AccountService } from './http-service/account.service';

@Injectable({
  providedIn: 'root'
})
export class ProfileStateService {

  public userProfile: BehaviorSubject<UserProfileModel | null>;

  constructor(private accountService: AccountService) {
    this.userProfile = new BehaviorSubject<UserProfileModel | null>(null);

    this.reload();
  }

  public reload(forceReload: boolean = false) {
    this.reloadProfile(forceReload);
  }

  public reloadProfile(forceReload: boolean = false) {
    const cacheProfile = UserProfileStorageHelper.get();
    const reloadRequired = forceReload || !cacheProfile || this.isCacheExpired(new Date(cacheProfile.lastload));

    if (!this.userProfile.value && !reloadRequired) {
      this.userProfile.next(cacheProfile);
      return;
    }

    if (!reloadRequired)
      return;

    this.accountService.getProfile()
      .subscribe(result => {
        UserProfileStorageHelper.set(result);
        this.userProfile.next(result)
      });
  }

  private isCacheExpired(lastLoad: Date): boolean {
    const lastLoadMs = lastLoad.getTime(); // gets time in milliseconds since 1/1/1970
    const nowDate = new Date();
    const nowDateMs = nowDate.getTime();
    return (lastLoadMs + 7200000 < nowDateMs);
  }
}
