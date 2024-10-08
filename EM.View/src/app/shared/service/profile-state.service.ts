import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { UserProfileModel } from '../models/user/user-profile.model';
import { UserProfileStorageHelper } from '../helper/storage/components/user-profile-storage.helper';
import { AccountService } from './http-service/account.service';
import { ObjectHelper } from '../helper/object.helper';

@Injectable({
  providedIn: 'root'
})
export class ProfileStateService {

  public userProfile: BehaviorSubject<UserProfileModel | null>;

  constructor(private accountService: AccountService) {
    this.userProfile = new BehaviorSubject<UserProfileModel | null>(null);
  }

  public reload(forceReload = false) {
    this.reloadProfile(forceReload);
  }

  public reloadProfile(forceReload = false) {
    const cacheProfile = UserProfileStorageHelper.get();
    const reloadRequired = forceReload || (!cacheProfile || ObjectHelper.isEmpty(cacheProfile)) || this.isCacheExpired(new Date(cacheProfile.lastload));

    if (!this.userProfile.value && !reloadRequired) {
      this.userProfile.next(cacheProfile);
      return;
    }

    if (!reloadRequired)
      return;

    this.accountService.getProfile()
      .subscribe(result => {
        const mappedResult = ProfileStateService.mapObject(result);
        UserProfileStorageHelper.set(mappedResult);
        this.userProfile.next(mappedResult)
      });
  }

  private static mapObject(requestResult: any): UserProfileModel {

    // must not save sensitive information to local storage!
    requestResult.suid = undefined;
    requestResult.userEmail = undefined;
    requestResult.userId = undefined;
    requestResult.userName = undefined;

    const returnResult = {
      ...requestResult,
      companyName: requestResult.company.companyName,
      companyDateFormat: requestResult.company.dateFormat,
      companyCurrencySettings: requestResult.company.currencySettings,
      isCapTableAnalyticsCompany: requestResult.company.isCapTableAnalyticsCompany,
      hasBoxApiKey: requestResult.company.hasBoxApiKey,
      participantPortalChoice: requestResult.company.participantPortalChoice,
      clientCompanyId: requestResult.company.clientCompanyId,
      connectorTypes: requestResult.company.connectorTypes,
      legacyHRPC: requestResult.company.legacyHRPC,
      showBrokerJurisdiction: requestResult.company.showBrokerJurisdiction,
      deuPrecision: requestResult.company.deuPrecision,
      hideEqhCode: requestResult.company.hideEquityholderCode,
      publiclyTradedFlag: requestResult.company.publiclyTradedFlag,
      channelPartnerId: requestResult.company.channelPartnerId,
      showChat: requestResult.company.showChat,
      netsuiteInternalId: requestResult.company.netsuiteInternalId,
      enablePGV: requestResult.company.enablePGV,
      hideInteractive: requestResult.company.hideInteractive,
      hideInteractiveV1: requestResult.company.hideInteractiveV1,
      enableLongShares: requestResult.company.enableLongShares,
    } as UserProfileModel;

    if (requestResult.company.companyAddress) {
      returnResult.companyCity = requestResult.company.companyAddress.city;
      returnResult.companyState = requestResult.company.companyAddress.state;
    }

    return returnResult;
  }

  private isCacheExpired(lastLoad: Date): boolean {
    const lastLoadMs = lastLoad.getTime(); // gets time in milliseconds since 1/1/1970
    const nowDate = new Date();
    const nowDateMs = nowDate.getTime();
    return (lastLoadMs + 7200000 < nowDateMs);
  }
}
