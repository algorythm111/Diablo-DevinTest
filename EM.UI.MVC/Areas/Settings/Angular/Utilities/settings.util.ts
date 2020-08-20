namespace settings.utilities {

    export interface ISpinnerStatus {
        intialized: boolean;
    }

    export interface IMainUtilitiesService {
        isInitialized: ISpinnerStatus;
    }
}