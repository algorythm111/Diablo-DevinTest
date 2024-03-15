import { SessionStorageHelper } from "../session-storage.helper";

export class UserSessionStorageHelper {
    private static readonly key = "ngStorage-userSession";

    public static get(): string {
        return SessionStorageHelper.getString(UserSessionStorageHelper.key);
    }
}