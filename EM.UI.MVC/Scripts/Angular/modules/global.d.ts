interface Date {
    toZonelessString(): string;
}

declare type Moment = any;

declare function ContivioSetLogoUrl(...args: any[]);
declare function ContivioCustomizeEmailButton(...args: any[]);
declare function ContivioCustomizeCustomerNameField(...args: any[]);
declare function ContivioCustomizeCustomerEmailField(...args: any[]);
declare function ContivioCustomizeCustomerPhoneField(...args: any[]);
declare function ContivioAddAdditionalFields(...args: any[]);
declare function ContivioStartChat(...args: any[]);

declare function GetAvailableAgents(...args: any[]);

interface KeyValuePair<TKey = string, TValue = any> {
    key: TKey;
    value: TValue;
}

interface Date {
    /** Given a {@link Date} object, reutrns a string in the date format of 'MMDDYYYY' */
    formatMMDDYYYY: () => string;
}

interface Document {
    [key: string]: any;
    getElementById: (elementId: string) => HTMLElement;
}


interface Window {
    [key: string]: any;
    pendo: any;
    totango: TotangoContext;
}


declare namespace ngStorage {
    interface StorageService {
        /**
         * @return true if the storage service is supported by the browser.
         */
        $supported(): boolean;

        /**
         * Adds default values to the store.
         * Copies all properties of the default items to the store.
         * If the store already has one of these properties it will skip it.
         *
         * @param items object holding the default values.
         * @return the modified storage service.
         */
        $default<T>(items: T): StorageService & T;

        /**
         * Removes all properties from the store.
         *
         * @param items optional object holding the default values to initialize the store after reset.
         * @return the modified storage service.
         */
        $reset<T>(items?: T): StorageService & T;

        $apply(): void;
        $sync(): void;

        /**
         * Access to the properties of the store.
         */
        [key: string]: any;
    }

    interface StorageProvider extends angular.IServiceProvider {
        get<T>(key: string): T | boolean;
        set<T>(key: string, value: T): T | boolean;
        remove(key: string): void;

        supported(): boolean;
        setKeyPrefix(prefix: string): void;
        setSerializer(serializer: (value: any) => string): void;
        setDeserializer(deserializer: (value: string) => any): void;
    }
}
