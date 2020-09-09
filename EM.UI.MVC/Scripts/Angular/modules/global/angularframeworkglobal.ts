interface ICustomComponentOptions extends ng.IComponentOptions {
    selector?: string;
}

const Component = (moduleOrName: string | ng.IModule, options: ICustomComponentOptions): Function => (controller: Function) => {
    const module = typeof moduleOrName === 'string' ? angular.module(moduleOrName) : moduleOrName;
    const component = angular.extend(options, { controller: controller }) as ng.IComponentOptions;
    module.component(options.selector, component);
}

const Inject = (...injections: string[]): Function => (target: Function) => {
    target.$inject = injections;
    return target;
};