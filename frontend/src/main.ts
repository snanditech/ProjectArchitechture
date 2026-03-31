import { bootstrapApplication } from '@angular/platform-browser';
import { App } from './app/app';
import { buildAppConfig } from './app/app.config';
import { APP_CONFIG, AppConfig } from './app/core/config/app-config';

async function bootstrap(): Promise<void> {
  const response = await fetch('/assets/config/app-config.json', {
    cache: 'no-store'
  });

  if (!response.ok) {
    throw new Error('Unable to load runtime application configuration.');
  }

  const runtimeConfig = (await response.json()) as AppConfig;
  const appConfig = buildAppConfig();

  await bootstrapApplication(App, {
    ...appConfig,
    providers: [...appConfig.providers, { provide: APP_CONFIG, useValue: runtimeConfig }]
  });
}

void bootstrap().catch((error) => console.error(error));
