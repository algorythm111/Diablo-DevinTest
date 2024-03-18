import { StorageHelper } from "./storage.helper";

export class SessionStorageHelper {
    public static get<T>(key: string): T | null {
        return StorageHelper.get(sessionStorage, key);
    }

    public static getString(key: string): string | null {
        return StorageHelper.getString(sessionStorage, key);
    }

    public static setString(key: string, value: string) {
        StorageHelper.setString(sessionStorage, key, value);
    }
}
