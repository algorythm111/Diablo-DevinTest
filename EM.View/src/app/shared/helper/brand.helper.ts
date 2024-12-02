import { StyleEnum } from "src/environments/base/environment";
import { environment } from "src/environments/environment";
import { BrandingModel } from "../models/branding/branding.model";

export class BrandHelper {
    private static readonly classMapping = {
        [StyleEnum.type1]: 'type-1',
        [StyleEnum.type2]: 'type-2',
        [StyleEnum.type3]: 'type-3',
        [StyleEnum.type4]: 'type-4',
        [StyleEnum.type5]: 'type-5',
        [StyleEnum.type6]: 'type-6'
    };

    public static getBrandingModel(): BrandingModel {
        const colorScheme = this.getColorScheme();
        const brandClass = this.getBrandClass();
        return new BrandingModel(colorScheme, brandClass, environment.style);
    }

    public static getBrandClass(): string {
        return BrandHelper.classMapping[environment.style];
    }

    public static getColorScheme(): string {
        return environment.isProduction ? 'prod' : 'non-prod';
    }
}
