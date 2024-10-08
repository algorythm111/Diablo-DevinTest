import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';

import { AppModule } from './app/app/app.module';


platformBrowserDynamic().bootstrapModule(AppModule)
  // uncomment and bootstrap angularJs in case of ngUpgrade usage
  // .then(platformRef => {
  //   setAngularJSGlobal(angular);
  //   const upgrade = platformRef.injector.get(UpgradeModule) as UpgradeModule;
  //   const bootElement = document.body.querySelectorAll('[angular-js]')[0] as HTMLElement;
  //   upgrade.bootstrap(bootElement, [module.name]);
  // })
  .catch(err => console.error(err));
