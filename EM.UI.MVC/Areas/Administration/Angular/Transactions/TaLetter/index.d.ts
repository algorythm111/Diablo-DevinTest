interface TaLetterTemplate {
    $$file: File;
    $$sfdt: string;
    controlNumber: number;
    controlNumberPrefix?: string;
    id: number;
    schedule: 'N' | 'T17' | 'T19' | 'T22' | 'F';
    letterName: string;
    isRunning: boolean;
    isDirty: boolean;
}