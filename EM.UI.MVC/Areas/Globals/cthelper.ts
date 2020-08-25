// This method works similarly to nameof(...) in C#
namespace cthelper {
    // This helper class was refernced from https://stackoverflow.com/a/56751156
    // Some example outputs are
    // console.log(new nameHelper<SampleClass>().prop("Prop").prop("Inner").prop("num").name); => "Prop.Inner.num"
    // console.log(new nameHelper<SampleClass>().prop("Arr").prop(2).prop("Inner").prop("num").name); => "Arr[2].Inner.num"
    // console.log(new nameHelper<SampleClass>().prop("Prop").prop("Other").name); => compilation error here
    export class nameHelper<T> {
        private trace: PropertyKey[];

        // Take 0 or more parameters detailing the property to add to chain
        constructor(...trace: PropertyKey[]) {
            this.trace = trace;
        }

        // Add the provided property to chain of properties
        public chain<K extends keyof T>(name: K & PropertyKey) {
            this.trace.push(name);
            return new nameHelper<T[K]>(...this.trace);
        }

        // Reset chain and start with provided property
        public prop<K extends keyof T>(name: K & PropertyKey) {
            return new nameHelper<T[K]>(...[name]);
        }

        public get name() { return this.trace.join(".").replace(/\.(\d+)\./g, "[$1]."); }
    }
}

function nameof<T>(name: string & keyof T, instance?: T) { return name; }

function nameOfChain<T>(instance?: T) {
    return new cthelper.nameHelper<T>();
}
