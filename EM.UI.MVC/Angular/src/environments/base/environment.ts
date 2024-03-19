export interface Environment {
    webApiEndpoint: string;
    style: StyleEnum;
    isProduction: boolean;
    Environment: string;
}

export enum StyleEnum {
    type1 = 1,
    type2 = 2,
    type3 = 3,
    type4 = 4,
    type5 = 5,
}

export const BaseEnvironment = {
    style: StyleEnum.type1
} as Environment;
