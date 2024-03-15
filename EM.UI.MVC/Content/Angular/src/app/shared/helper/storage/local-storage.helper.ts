import { StorageHelper } from "./storage.helper";

export class LocalStorageHelper {
    public static get<T>(key: string): T {
        return StorageHelper.get(localStorage, key);
    }

    public static set<T>(key: string, value: T) {
        StorageHelper.set(localStorage, key, value);
    }

    public static getString(key: string): string {
        return StorageHelper.getString(localStorage, key);
    }

    public static setString(key: string, value: string) {
        StorageHelper.setString(localStorage, key, value);
    }
}
