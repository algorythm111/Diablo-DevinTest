import { StorageHelper } from "./storage.helper";

export class LocalStorageHelper {
    public static get<T>(key: string): T {
        return StorageHelper.get(localStorage, key);
    }
}
