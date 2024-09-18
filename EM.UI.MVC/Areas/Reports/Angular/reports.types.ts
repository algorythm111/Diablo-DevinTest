interface LogiReport {
    reportId : number,
    reportCode : string,
    logiReportId: string,
    category: string,
    categoryId? : number,
    subCategory: string,
    subCategoryId? : number,
    name: string,
    description: string,
    storedProcedureName: string,
    tempTable: string,
    companySpecific: boolean,
    companyId? : number,
    isFavorite: boolean,
    isDeleted: boolean,
    isSystemGenerated: boolean,
    isAdhocReport: boolean,
    isCustomizable: boolean,

    role : number,
    userId: number,

}
