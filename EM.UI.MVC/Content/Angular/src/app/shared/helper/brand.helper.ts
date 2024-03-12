import { StyleEnum } from "src/environments/base/environment";
import { environment } from "src/environments/environment";
import { BrandingModel } from "../models/branding/branding.model";

export class BrandHelper {
    // TODO: use brand agnostic names
    private static readonly classMapping = {
        [StyleEnum.scheme1]: 'certent',
        [StyleEnum.scheme2]: 'baml',
        [StyleEnum.scheme3]: 'tda',
    };

    public static getBrandingModel(): BrandingModel {
        const colorScheme = this.getColorScheme();
        const brandClass = this.getBrandClass();
        return new BrandingModel(colorScheme, brandClass, environment.style);
    }

    public static getBrandClass(): string {
        return BrandHelper.classMapping[environment.style];
    }

    // public static getBrandClass(): string {
    //     return StyleEnum[environment.style];
    // }

    public static getColorScheme(): string {
        return environment.isProduction ? 'prod' : 'non-prod';
    }
}
