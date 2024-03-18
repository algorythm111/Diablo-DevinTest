export class StorageHelper {
    public static get<T>(storage: Storage, key: string): T | null {
        const localValue = storage.getItem(key);

        if (!localValue)
            return null;

        if (typeof localValue === 'string')
            return JSON.parse(localValue) as T;

        return localValue as T;
    }

    public static getString(storage: Storage, key: string): string | null {
        const localValue = storage.getItem(key);

        if (!localValue)
            return null;

        return localValue;
    }

    public static set<T>(storage: Storage, key: string, value: T) {
        storage.setItem(key, JSON.stringify(value));
    }

    public static setString(storage: Storage, key: string, value: string) {
        storage.setItem(key, value);
    }
}
