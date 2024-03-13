import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { UserProfileModel } from '../models/user/user-profile.model';
import { UserProfileStorageHelper } from '../helper/storage/components/user-profile-storage.helper';
import { UserSessionStorageHelper } from '../helper/storage/components/user-session-storate.helper';
import { UserSession } from '../models/user/user-session.model';

@Injectable({
  providedIn: 'root'
})
export class ProfileStateService {

  public userProfile: BehaviorSubject<UserProfileModel>;
  public userSession: BehaviorSubject<UserSession>;

  constructor() {
    const storedProfile = UserProfileStorageHelper.get();
    this.userProfile = new BehaviorSubject<UserProfileModel>(storedProfile);

    const storedSession = UserSessionStorageHelper.get();
    this.userSession = new BehaviorSubject<UserSession>(storedSession);
  }

  public loadFromCache() {
    const storedProfile = UserProfileStorageHelper.get();
    this.userProfile.next(storedProfile);

    const storedSession = UserSessionStorageHelper.get();
    this.userSession.next(storedSession);
  }

  public reload(forceReload: boolean = false) {
    this.reloadProfile(forceReload);
    this.reloadSession(forceReload);
  }

  public reloadProfile(forceReload: boolean = false) {

  }

  public reloadSession(forceReload: boolean = false) {

  }

  public setStateAccessToken(token: string) {

  }

  // private encodeUserSession(userSession: UserSession) {
  //   const json = JSON.stringify(userSession);
  //   this.$sessionStorage[ProfileState.userSession] = window.btoa(unescape(encodeURIComponent(json)));
  // }

  // private decodeUserSession() {
  //   const json = this.$sessionStorage[ProfileState.userSession];
  //   if (json) {
  //     return JSON.parse(decodeURIComponent(escape(window.atob(json)))) as UserSession
  //   }
  //   return null;
  // }
}
