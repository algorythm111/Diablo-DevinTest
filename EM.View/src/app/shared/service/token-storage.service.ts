import { Injectable } from '@angular/core';
import { TokenStorageHelper } from '../helper/storage/components/token-storage.helper';

@Injectable({
  providedIn: 'root'
})
export class TokenStorageService {

  private static readonly Regex = /AccessToken=(.*?)&/;

  public get(): string | undefined {
    const tokenRegex = document.cookie.match(TokenStorageService.Regex);

    if (tokenRegex !== null && tokenRegex !== undefined) {
      const token = tokenRegex[1];
      // if the cookie is populated, assume MVC did it right and store it as a backup
      // to support angularJs logic
      TokenStorageHelper.set(`"${token}"`);
      return token;
    }

    // if cookie failed, try to grab the last token from storage.
    const saved = TokenStorageHelper.get();
    return saved?.substring(1, saved.length - 1);
  }

  public getCsrfToken(): string  {
    const csrfToken = document.querySelector('meta[name="csrf-token"]')?.getAttribute('content');
    return csrfToken as string;
  }
}
