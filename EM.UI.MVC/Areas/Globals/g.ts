namespace cthelper {
    // This method works similarly to nameof(...) in C#
    export var nameof: <T>(name: keyof T) => any;
    nameof = <T>(name: keyof T) => name;
}