import { bootstrapApplication } from '@angular/platform-browser';
import { environment } from './environments/environment';

// app.config.ts and app.routes.ts both read `environment` at module scope, so an
// APP_INITIALIZER would run too late. config.json is applied first, then those modules
// are imported dynamically — that is what lets one image serve every environment.
async function main(): Promise<void> {
  try {
    const response = await fetch('config.json', { cache: 'no-cache' });
    if (response.ok) {
      Object.assign(environment, await response.json());
    } else {
      console.warn(`config.json returned ${response.status}; using built-in defaults.`);
    }
  } catch (error) {
    console.warn('config.json could not be loaded; using built-in defaults.', error);
  }

  const [{ appConfig }, { AppComponent }] = await Promise.all([
    import('./app/app.config'),
    import('./app/app.component'),
  ]);

  await bootstrapApplication(AppComponent, appConfig);
}

main().catch((err) => console.error(err));
