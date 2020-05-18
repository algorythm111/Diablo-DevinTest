declare namespace uic.interfaces {
    // Solution for now to allow angular two way binding for primitives
    export interface IBindable<T> {
        value: T;
    }
}