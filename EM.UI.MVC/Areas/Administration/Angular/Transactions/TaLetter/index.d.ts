interface TaLetterTemplate {
    $$file: File;
    $$hashKey: string;
    $$sfdt: string;
    controlNumber: number;
    controlNumberPrefix?: string;
    id: number;
    isDirty: boolean;
    isRunning: boolean;
    letterName: string;
    schedule: 'N' | 'T17' | 'T19' | 'T22' | 'F';
    editorWindow?: Window;
}