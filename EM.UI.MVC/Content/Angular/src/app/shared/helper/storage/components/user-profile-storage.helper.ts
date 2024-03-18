import { UserProfileModel } from "src/app/shared/models/user/user-profile.model";
import { LocalStorageHelper } from "../local-storage.helper";

export class UserProfileStorageHelper {
    private static readonly key = "ngStorage-userProfileLocal";

    public static get(): UserProfileModel | null {
        return LocalStorageHelper.get<UserProfileModel>(UserProfileStorageHelper.key);
    }

    public static set(value: UserProfileModel): void {
        LocalStorageHelper.set<UserProfileModel>(UserProfileStorageHelper.key, value);
    }
}