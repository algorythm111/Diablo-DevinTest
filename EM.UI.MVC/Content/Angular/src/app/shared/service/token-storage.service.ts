import { Injectable } from '@angular/core';
import { ProfileStateService } from './profile-state.service';
import { TokenStorageHelper } from '../helper/storage/components/token-storage.helper';

@Injectable({
  providedIn: 'root'
})
export class TokenStorageService {

  public get(): string | undefined {
    const tokens = document.cookie.split(";");
    const key = "Access=AccessToken=";
    let token = tokens.find(i => i.startsWith(key));

    if (token !== undefined && token !== null) {
      token = token.replace(key, "");
      token = (token.split('&'))[0];

      // if the cookie is populated, assume MVC did it right and store it as a backup
      // to support angularJs logic
      TokenStorageHelper.set(`"${token}"`);
    } else {
      // if cookie failed, try to grab the last token from storage.
      const saved = TokenStorageHelper.get();
      token = saved?.substring(1, saved.length - 1);
    }

    return token;
  }
}
