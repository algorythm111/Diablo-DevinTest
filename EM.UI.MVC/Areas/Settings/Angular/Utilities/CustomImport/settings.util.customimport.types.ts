declare namespace settings.utilities {

    export enum Action {
        ValidateForError = 1,
        ImportNoError = 2,
        ImportSkipError = 3,
    }
    export interface FileType {
        type: string;
        fileName: string;
    }

}