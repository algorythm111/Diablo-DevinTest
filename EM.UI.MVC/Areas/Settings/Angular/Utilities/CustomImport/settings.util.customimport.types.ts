namespace settings.utilities {
    export enum Action {
        ValidateForError = 1,
        ImportNoError = 2,
        ImportSkipError = 3,
    }

    export interface FileType {
        type: string;
        fileName: string;
    }

    export interface LoadedFileNameElement extends Element {
        title: string;
    }

    export enum InputFileType {
        Binary = 0,
        Text = 1,
    }
}