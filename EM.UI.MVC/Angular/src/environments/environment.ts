import { BaseEnvironment, Environment } from "./base/environment";

export const environment = {
    ...BaseEnvironment,
    webApiEndpoint: 'http://localhost/em/api',
} as Environment;
