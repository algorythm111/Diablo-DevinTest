// This method works similarly to nameof(...) in C#
function nameof<T>(name: keyof T, instance?: T) { return name; }