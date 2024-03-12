export interface Environment {
    webApiEndpoint: string;
    style: StyleEnum;
    isProduction: boolean;
    Environment: string;
}

export enum StyleEnum {
    scheme1 = 1,
    scheme2 = 2,
    scheme3 = 3
}

export const BaseEnvironment = {
    style: StyleEnum.scheme1
} as Environment;
