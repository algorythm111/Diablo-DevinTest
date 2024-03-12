import { BaseEnvironment, Environment, StyleEnum } from "./base/environment";

export const environment = {
    ...BaseEnvironment,
    webApiEndpoint: 'http://localhost/',
    style: StyleEnum.scheme1,
    isProduction: false,
    Environment: 'engpls4'
} as Environment;
