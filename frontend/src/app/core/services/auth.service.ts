import { computed, inject, Injectable, signal } from '@angular/core';
import {
  AccountInfo,
  BrowserCacheLocation,
  LogLevel,
  PublicClientApplication
} from '@azure/msal-browser';
import { APP_CONFIG } from '../config/app-config';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly config = inject(APP_CONFIG);
  private readonly msal = new PublicClientApplication({
    auth: {
      clientId: this.config.auth.clientId,
      authority: this.config.auth.authority,
      redirectUri: this.config.auth.redirectUri,
      postLogoutRedirectUri: this.config.auth.postLogoutRedirectUri
    },
    cache: {
      cacheLocation: BrowserCacheLocation.SessionStorage
    },
    system: {
      loggerOptions: {
        logLevel: LogLevel.Warning,
        piiLoggingEnabled: false,
        loggerCallback: () => undefined
      }
    }
  });

  private readonly activeAccountSignal = signal<AccountInfo | null>(null);
  private readonly initializedSignal = signal(false);
  private readonly initializationPromise: Promise<void>;

  readonly activeAccount = this.activeAccountSignal.asReadonly();
  readonly initialized = this.initializedSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.activeAccountSignal() !== null);
  readonly displayName = computed(
    () =>
      this.activeAccountSignal()?.name ??
      this.activeAccountSignal()?.username ??
      'Authenticated User'
  );

  constructor() {
    this.initializationPromise = this.initialize();
  }

  async waitUntilReady(): Promise<void> {
    await this.initializationPromise;
  }

  async login(): Promise<void> {
    await this.waitUntilReady();

    await this.msal.loginRedirect({
      scopes: this.config.auth.loginScopes
    });
  }

  async logout(): Promise<void> {
    await this.waitUntilReady();

    await this.msal.logoutRedirect({
      account: this.activeAccountSignal() ?? undefined
    });
  }

  async acquireApiAccessToken(): Promise<string | null> {
    await this.waitUntilReady();

    const account = this.activeAccountSignal();
    if (!account) {
      return null;
    }

    try {
      const response = await this.msal.acquireTokenSilent({
        account,
        scopes: [this.config.auth.apiScope]
      });

      return response.accessToken;
    } catch {
      await this.msal.acquireTokenRedirect({
        account,
        scopes: [this.config.auth.apiScope]
      });

      return null;
    }
  }

  private async initialize(): Promise<void> {
    await this.msal.initialize();

    const redirectResponse = await this.msal.handleRedirectPromise();
    const account =
      redirectResponse?.account ??
      this.msal.getActiveAccount() ??
      this.msal.getAllAccounts().at(0) ??
      null;

    if (account) {
      this.msal.setActiveAccount(account);
    }

    this.activeAccountSignal.set(account);
    this.initializedSignal.set(true);
  }
}
