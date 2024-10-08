export class ObjectHelper {
    public static isEmpty(obj: object) {
        return Object.keys(obj).length === 0;
    }
}