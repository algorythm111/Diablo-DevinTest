

# Angular Diablo

Angular part of Diablo project.\
Old pages working with AngularJs.\
New pages should be done with Angular.\
Old pages should be redone one by one to use Angular.



## Concept Description

Hybrid application that managed by MVC.\
MVC router manage what application should be initialized.\
We have 1 Angular application and basically a lot of small angularJs applications that bootstrapped per page.
## Run local version
Install all npm packages under "\EM.UI.MVC\Content\Angular"\
Run "npm run watch" to build project\
Reload page
## Deploy

Our deploy strategy looks like Build -> Deploy\
It's 2 separate stages. Build file same for all environments and all configuration done by App.config file.\
That's means that we can't build our project for specific environment.\
We can build our application for every environment by calling: "npm run build-all". It will build folder for every environment type and we can pick and bundle right one during startup. 

## Add new page.

To Add new page:
1. Configure MVC router with name "Angular" to allow this route.
2. Add Angular application page and route. 
\
In case of old page rewrite:
1. Remove old controller, views, AngularJs code.