namespace settings.utilities {

    export class MainUtilitiesService implements IMainUtilitiesService {
		isInitialized: ISpinnerStatus;
		constructor() {
            this.isInitialized = { intialized: true };
        }
	}
	angular.module('settings.util').service('utilitiesMainSvc', MainUtilitiesService);
}