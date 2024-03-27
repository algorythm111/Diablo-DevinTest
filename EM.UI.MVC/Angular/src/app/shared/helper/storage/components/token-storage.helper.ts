import { SessionStorageHelper } from "../session-storage.helper";

export class TokenStorageHelper {
    private static readonly key = "ngStorage-accessToken";

    public static get(): string | null {
        return SessionStorageHelper.getString(TokenStorageHelper.key);
    }

    public static set(value: string): void {
        SessionStorageHelper.setString(TokenStorageHelper.key, value);
    }
}