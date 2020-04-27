namespace devops.tfsdashboard {

    export interface ITfsItem {
        id: any;
        name: string;
        url: string;
    }

    export interface ITfsPromises {
        closed: ng.IPromise<any>;
        new: ng.IPromise<any>;
        active: ng.IPromise<any>;
    }

    export interface ITfsStatusObject {
        key: string;
        y: number;
    }

    export interface ITfsChangeset {
        changesetId: any;
        author: {
            displayName: string;
            imageUrl: string;
        };
        createdDate: any; // should be moment.Moment but we're missing a constructor for new Date(moment.Moment)
        time: Date;
        comment: string;
    }
}