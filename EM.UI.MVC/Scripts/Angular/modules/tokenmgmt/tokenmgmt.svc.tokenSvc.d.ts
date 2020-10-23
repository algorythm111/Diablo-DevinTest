interface ITokenService {
  getToken(): string;
  getRefreshToken(): string;
  setCookieToken(accessToken: string, refreshToken: string): void;
  refreshTokenPrms(): IPromise<any>
}
