import { StyleEnum } from "src/environments/base/environment";

export class BrandingModel {
    public colorScheme: string;
    public brandClass: string;
    public styleEnum: StyleEnum;

    public get isType1() {
        return this.styleEnum === StyleEnum.type1;
    }

    public get isType2() {
        return this.styleEnum === StyleEnum.type2;
    }

    public get isType3() {
        return this.styleEnum === StyleEnum.type3;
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
