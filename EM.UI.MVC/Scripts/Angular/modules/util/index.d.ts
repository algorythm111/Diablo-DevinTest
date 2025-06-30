/**
 * Extended filters are used for formatting data displayed to the user.
 */
interface IAppFilterService extends ng.IFilterService {
    (name: 'companyDate'): IFilterCompanyDate;
    (name: 'companyDateTime'): IFilterCompanyDateTime;
    (name: 'companyDeu'): IFilterCompanyDeu;
    (name: 'companyShare'): IFilterCompanyShare;
    (name: 'customCurrency'): IFilterCustomCurrency;
    (name: 'customNumberFilter'): IFilterNumber;
    (name: 'floorNumber'): IFilterFloorNumber;
    (name: 'formatNumberLocale'): IFilterNumberLocale;
    (name: 'join'): IFilterJoin;
    (name: 'percentage'): IFilterPercentage;
    (name: 'pluck'): IFilterPluck;
    (name: 'removeHTMLTags'): IFilterRemoveHTMLTags;
    (name: 'sanitizeHtml'): IFilterSanitizeHtml;
    (name: 'suffix'): IFilterSuffix;
    (name: 'telephone'): IFilterTelephone;
    (name: 'trustHtml'): IFilterTrustHtml;
    (name: 'yesNo'): IFilterYesNo;
    (name: 'formatAttributesArraytoString'): IFilterFormatAttributesArraytoString;
}

interface IFilterNumberLocale {
    /**
     * Formats number to a string with given fraction digits.
     *
     * @param input Number to format.
     * @param dec Number of digits after the decimal point.
     * @return Formatted string or the input if input is undefined.
     */
    (input: number, dec?: number | undefined): string;
}

interface IFilterCustomCurrency {
    (input: number, dec?: number | undefined): string;
}

interface IFilterCompanyDate {
    /**
     * Formats given Date as a date string based on current company setting, 'MM/dd/yyyy' or 'dd/MM/yyyy'.
     * @param input A date to format.
     */
    (input: Date | number | string): string;
}

interface IFilterCompanyDateTime {
    /**
    * Formats given Date as a date with time string based on current company setting, 'MM/dd/yyyy h:mm:ss a' or 'dd/MM/yyyy h:mm:ss a'.
    * @param input A date to format.
    */
    (input: Date | number | string): string;
}

interface IFilterCompanyDeu {
    /**
    * Formats given Number based on DEU precision setting of current company.
    * @param input A number of DEU shares to format.
    */
    (input: number | string): string;
}

interface IFilterCompanyShare {
    /**
    * Formats given Number based on the Share precision, that is a maximum plan share precision setting of the current company.
    * @param input A number of shares to format.
    */
    (input: number | string): string;
}

interface IFilterNumber {
    (input: number, dec?: number | undefined): string;
}

interface IFilterFloorNumber {
    (input: number | string): string;
}

interface IFilterJoin {
    /**
     * Joins an array of objects into a string separated by the given separator.
     * @param {Array} input The source array to join from.
     * @param separator A string used to separate one element of the array from the next in the resulting string. If omitted, the array elements are separated with a comma followed by a space.
     */
    (input: Array<any>, separator?: string): string;
}

interface IFilterPercentage {
    (input: number | string, precision?: number | undefined): string;
}

interface IFilterPluck {
    /** 
     * Pluck filter. Extracts a property from each object in an array.
     * @param {Array} input The array to pluck from.
     * @param {string} propertyName The property to pluck.
     * @returns {Array} The plucked array.
     * @example
     * <div ng-init="data = [{name: 'John'}, {name: 'Jane'}]"></div>
     * <div>{{ data | pluck:'name' | join }}</div> <!-- Output: 'John,Jane' -->
     */
    (input: Array<any>, propertyName: string | number): Array<any>;
}

interface IFilterRemoveHTMLTags {
    (input: string): string;
}

interface IFilterSanitizeHtml {
    /**
    * Sanitizes an HTML string by stripping scripts and forces all links to open in a new window.
    * @param htmlString An HTML string to process.
    */
    (htmlString: string): string;
}

interface IFilterSuffix {
    /**
    * Appends the given suffix to the given string, separated by a specified separator.
    * Useful as a cellFilter in ui-grid.
    * @param input An input string to process.
    * @param suffix The suffix to append to the input string. If omitted, no suffix is added.
    * @param separator Separator to use between the input string and the suffix. If omitted, they are separated with a space.
    * @returns The processed string with the suffix appended.
    */
    (input: string, suffix?: string | undefined, separator?: string | undefined): string;
}

/**
 * @interface IFilterLookup
 * @description
 * Defines the contract for a lookup filter function.
 */
interface IFilterLookup {
    /**
     * @method
     * Formats a lookup value as 'value - description'.
     * @param input An object containing the lookup value and an optional description.
     * @returns The formatted string, or an empty string if the value is missing.
     */
    (input: { value: string, description?: string | undefined }): string;
}

interface IFilterTelephone {
    /**
     * Formats US phone number.
     */
    (tel: string | undefined): string;
}

interface IFilterYesNo {
    (input: string, unknownVal?: any): 'Yes' | 'No' | '' | any;
}

interface IFilterTrustHtml {
    /**
     * see https://docs.angularjs.org/api/ng/service/$sce#trustAsHtml
     * @param input The value to mark as trusted for $sce.HTML context.
     */
    (input: any): any;
}

interface IFilterFormatAttributesArraytoString {
    (input: any): string;
}