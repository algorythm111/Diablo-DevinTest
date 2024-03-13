import { LocalStorageHelper } from "../local-storage.helper";
import { UserSession } from "src/app/shared/models/user/user-session.model";

export class UserSessionStorageHelper {
    private static readonly key = "ngStorage-userSession";

    public static get(): UserSession {
        return LocalStorageHelper.get<UserSession>(UserSessionStorageHelper.key);
    }
}