export class PaginatedResultModel<T> {
    public page: number;
    public pageSize: number;
    public totalResults: number;
    public returnedResults: number;
    public data: T[];
}
