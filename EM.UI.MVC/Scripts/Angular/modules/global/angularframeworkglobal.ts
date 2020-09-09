const Component = (moduleOrName: string | ng.IModule, options: any): Function => (controller: Function) => {
    const module = typeof moduleOrName === 'string' ? angular.module(moduleOrName) : moduleOrName;
    const component = angular.extend(options, { controller: controller }) as ng.IComponentOptions;
    module.component(options.selector, component);
}

const Inject = (...injections: string[]): Function => (target: Function) => {
    target.$inject = injections;
    return target;
};