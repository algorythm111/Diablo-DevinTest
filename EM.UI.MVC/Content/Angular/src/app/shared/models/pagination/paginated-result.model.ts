export class PaginatedResultModel<T> {

    public constructor(
        page: number,
        pageSize: number,
        totalResults: number,
        returnedResults: number,
        data: T[]
    ) {
        this.page = page;
        this.pageSize = pageSize;
        this.totalResults = totalResults;
        this.returnedResults = returnedResults;
        this.data = data;
    }

    public page: number;
    public pageSize: number;
    public totalResults: number;
    public returnedResults: number;
    public data: T[];
}
