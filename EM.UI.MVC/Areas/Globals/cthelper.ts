// This method works similarly to nameof(...) in C#
let nameof: <T>(name: keyof T) => any = n => n;