import { InjectionToken } from '@angular/core';

export interface AppConfig {
  api: {
    baseUrl: string;
  };
  auth: {
    clientId: string;
    authority: string;
    redirectUri: string;
    postLogoutRedirectUri: string;
    apiScope: string;
    loginScopes: string[];
  };
}

export const APP_CONFIG = new InjectionToken<AppConfig>('APP_CONFIG');
