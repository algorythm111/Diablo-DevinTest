import { BaseEnvironment, Environment, StyleEnum } from "./base/environment";

export const environment = {
    ...BaseEnvironment,
    webApiEndpoint: 'http://localhost/em/api',
    style: StyleEnum.type4
} as Environment;
