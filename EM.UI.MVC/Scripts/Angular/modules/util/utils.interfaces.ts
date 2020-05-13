namespace util.interfaces {
	export interface IDeletableScope {
		reloadData: () => void;
	}

	export interface IDeleteServiceInterface {
		confirmAndDelete: (message: string,
			size: string,
			items: { id: number }[],
			caption: string,
			scope: IDeletableScope,
			initialized: boolean,
			uiAlertsSvc: any,
			actions: (id: number) => ng.IHttpPromise<void>,
			params?: any,
			callback?: (bool) => void) => void;
	}
}