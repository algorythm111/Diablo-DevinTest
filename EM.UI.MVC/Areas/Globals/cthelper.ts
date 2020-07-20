// This method works similarly to nameof(...) in C#
function nameof<T>(name: string & keyof T, instance?: T) { return name; }