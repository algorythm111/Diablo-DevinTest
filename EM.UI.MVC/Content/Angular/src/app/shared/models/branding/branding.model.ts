import { StyleEnum } from "src/environments/base/environment";

export class BrandingModel {
    public colorScheme: string;
    public brandClass: string;
    public styleEnum: StyleEnum;

    public get isScheme1() {
        return this.styleEnum === StyleEnum.scheme1;
    }

    public get isScheme2() {
        return this.styleEnum === StyleEnum.scheme2;
    }

    public get isScheme3() {
        return this.styleEnum === StyleEnum.scheme3;
    }

    constructor(
        colorScheme: string,
        brandClass: string,
        styleEnum: StyleEnum
    ) {
        this.colorScheme = colorScheme;
        this.brandClass = brandClass;
        this.styleEnum = styleEnum;
    }
}
