"use strict";
(self["webpackChunkDiabloAngular"] = self["webpackChunkDiabloAngular"] || []).push([["main"],{

/***/ 4393:
/*!****************************************************!*\
  !*** ./src/app/app/app-component/app.component.ts ***!
  \****************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AppComponent: () => (/* binding */ AppComponent)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/router */ 7947);


class AppComponent {
  static #_ = this.ɵfac = function AppComponent_Factory(t) {
    return new (t || AppComponent)();
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({
    type: AppComponent,
    selectors: [["app-root"]],
    decls: 1,
    vars: 0,
    template: function AppComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](0, "router-outlet");
      }
    },
    dependencies: [_angular_router__WEBPACK_IMPORTED_MODULE_1__.RouterOutlet],
    styles: ["/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 5286:
/*!*******************************************!*\
  !*** ./src/app/app/app-routing.module.ts ***!
  \*******************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AppRoutingModule: () => (/* binding */ AppRoutingModule)
/* harmony export */ });
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/router */ 7947);
/* harmony import */ var _empty_empty_component__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./empty/empty.component */ 2698);
/* harmony import */ var _shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../shared/consts/router.const */ 6858);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/core */ 1699);





const routes = [{
  path: '',
  redirectTo: _shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Portal,
  pathMatch: 'full'
}, {
  path: _shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Portal,
  children: [{
    path: '',
    pathMatch: 'full',
    redirectTo: `${_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Dashboard.Root}/${_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Dashboard.Index}`
  }, {
    path: _shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Dashboard.Root,
    loadChildren: () => __webpack_require__.e(/*! import() */ "src_app_modules_angular_dashboard_dashboard_module_ts").then(__webpack_require__.bind(__webpack_require__, /*! ../modules/angular/dashboard/dashboard.module */ 9080)).then(m => m.DashboardModule)
  }]
}, {
  path: '**',
  component: _empty_empty_component__WEBPACK_IMPORTED_MODULE_0__.EmptyComponent
}];
class AppRoutingModule {
  static #_ = this.ɵfac = function AppRoutingModule_Factory(t) {
    return new (t || AppRoutingModule)();
  };
  static #_2 = this.ɵmod = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_2__["ɵɵdefineNgModule"]({
    type: AppRoutingModule
  });
  static #_3 = this.ɵinj = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_2__["ɵɵdefineInjector"]({
    imports: [_angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule.forRoot(routes), _angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule]
  });
}
(function () {
  (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_2__["ɵɵsetNgModuleScope"](AppRoutingModule, {
    imports: [_angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule],
    exports: [_angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule]
  });
})();

/***/ }),

/***/ 8746:
/*!***********************************!*\
  !*** ./src/app/app/app.module.ts ***!
  \***********************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AppModule: () => (/* binding */ AppModule)
/* harmony export */ });
/* harmony import */ var _angular_platform_browser__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! @angular/platform-browser */ 6480);
/* harmony import */ var _app_routing_module__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./app-routing.module */ 5286);
/* harmony import */ var _app_component_app_component__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./app-component/app.component */ 4393);
/* harmony import */ var _angular_common_upgrade__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! @angular/common/upgrade */ 4857);
/* harmony import */ var _empty_empty_component__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./empty/empty.component */ 2698);
/* harmony import */ var _modules_angular_ui_module_ui_module__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../modules/angular/ui-module/ui.module */ 6314);
/* harmony import */ var _shared_interceptors_api_interceptor__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ../shared/interceptors/api.interceptor */ 5768);
/* harmony import */ var _angular_common_http__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! @angular/common/http */ 4860);
/* harmony import */ var _shared_interceptors_auth_interceptor__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../shared/interceptors/auth.interceptor */ 1286);
/* harmony import */ var _modules_upgrade_angular_js_upgrade_angular_js_lazy_load_angular_js_lazy_load_module__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ../modules/upgrade/angular-js-upgrade/angular-js-lazy-load/angular-js-lazy-load.module */ 1644);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! @angular/core */ 1699);














class AppModule {
  static #_ = this.ɵfac = function AppModule_Factory(t) {
    return new (t || AppModule)();
  };
  static #_2 = this.ɵmod = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_7__["ɵɵdefineNgModule"]({
    type: AppModule,
    bootstrap: [_app_component_app_component__WEBPACK_IMPORTED_MODULE_1__.AppComponent]
  });
  static #_3 = this.ɵinj = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_7__["ɵɵdefineInjector"]({
    providers: [{
      provide: '$scope',
      useExisting: '$rootScope'
    }, {
      provide: _angular_common_http__WEBPACK_IMPORTED_MODULE_8__.HTTP_INTERCEPTORS,
      useClass: _shared_interceptors_api_interceptor__WEBPACK_IMPORTED_MODULE_4__.ApiInterceptor,
      multi: true
    }, {
      provide: _angular_common_http__WEBPACK_IMPORTED_MODULE_8__.HTTP_INTERCEPTORS,
      useClass: _shared_interceptors_auth_interceptor__WEBPACK_IMPORTED_MODULE_5__.AuthInterceptor,
      multi: true
    }, {
      provide: _angular_common__WEBPACK_IMPORTED_MODULE_9__.APP_BASE_HREF,
      useValue: '/'
    }],
    imports: [
    // uncomment in case of ngUpgradeUsage; and store upgraded modules there;
    // AngularJsUpgradeModule,
    _modules_upgrade_angular_js_upgrade_angular_js_lazy_load_angular_js_lazy_load_module__WEBPACK_IMPORTED_MODULE_6__.AngularJsLazyLoadModule, _angular_platform_browser__WEBPACK_IMPORTED_MODULE_10__.BrowserModule, _app_routing_module__WEBPACK_IMPORTED_MODULE_0__.AppRoutingModule, _modules_angular_ui_module_ui_module__WEBPACK_IMPORTED_MODULE_3__.UiModule,
    // UpgradeModule,
    _angular_common_http__WEBPACK_IMPORTED_MODULE_8__.HttpClientModule, _angular_common_upgrade__WEBPACK_IMPORTED_MODULE_11__.LocationUpgradeModule.config({
      useHash: false,
      hashPrefix: ''
    })]
  });
}
(function () {
  (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_7__["ɵɵsetNgModuleScope"](AppModule, {
    declarations: [_app_component_app_component__WEBPACK_IMPORTED_MODULE_1__.AppComponent, _empty_empty_component__WEBPACK_IMPORTED_MODULE_2__.EmptyComponent],
    imports: [
    // uncomment in case of ngUpgradeUsage; and store upgraded modules there;
    // AngularJsUpgradeModule,
    _modules_upgrade_angular_js_upgrade_angular_js_lazy_load_angular_js_lazy_load_module__WEBPACK_IMPORTED_MODULE_6__.AngularJsLazyLoadModule, _angular_platform_browser__WEBPACK_IMPORTED_MODULE_10__.BrowserModule, _app_routing_module__WEBPACK_IMPORTED_MODULE_0__.AppRoutingModule, _modules_angular_ui_module_ui_module__WEBPACK_IMPORTED_MODULE_3__.UiModule,
    // UpgradeModule,
    _angular_common_http__WEBPACK_IMPORTED_MODULE_8__.HttpClientModule, _angular_common_upgrade__WEBPACK_IMPORTED_MODULE_11__.LocationUpgradeModule]
  });
})();

/***/ }),

/***/ 2698:
/*!**********************************************!*\
  !*** ./src/app/app/empty/empty.component.ts ***!
  \**********************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   EmptyComponent: () => (/* binding */ EmptyComponent)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);

class EmptyComponent {
  constructor() {
    // to initialize mvc route; remove after full angular migration;
    window.location.reload();
  }
  static #_ = this.ɵfac = function EmptyComponent_Factory(t) {
    return new (t || EmptyComponent)();
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({
    type: EmptyComponent,
    selectors: [["app-empty"]],
    decls: 0,
    vars: 0,
    template: function EmptyComponent_Template(rf, ctx) {},
    styles: ["/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 8458:
/*!*********************************************************************************!*\
  !*** ./src/app/modules/angular/ui-module/components/loader/loader.component.ts ***!
  \*********************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   LoaderComponent: () => (/* binding */ LoaderComponent)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/material/progress-spinner */ 3910);



function LoaderComponent_div_1_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](1, "mat-spinner", 3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
  }
}
const _c0 = ["*"];
class LoaderComponent {
  constructor() {
    this.loaded = false;
  }
  static #_ = this.ɵfac = function LoaderComponent_Factory(t) {
    return new (t || LoaderComponent)();
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({
    type: LoaderComponent,
    selectors: [["app-loader"]],
    inputs: {
      loaded: "loaded"
    },
    ngContentSelectors: _c0,
    decls: 3,
    vars: 1,
    consts: [[1, "loader-container"], ["class", "loader-overlay", 4, "ngIf"], [1, "loader-overlay"], ["strokeWidth", "4", "diameter", "30", 1, "loader-spinner"]],
    template: function LoaderComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵprojectionDef"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](1, LoaderComponent_div_1_Template, 2, 0, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵprojection"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", !ctx.loaded);
      }
    },
    dependencies: [_angular_common__WEBPACK_IMPORTED_MODULE_1__.NgIf, _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_2__.MatProgressSpinner],
    styles: [".loader-container[_ngcontent-%COMP%] {\n  position: relative;\n  width: 100%;\n  height: 100%;\n}\n.loader-container[_ngcontent-%COMP%]   .loader-overlay[_ngcontent-%COMP%] {\n  position: absolute;\n  width: 100%;\n  height: 100%;\n  background-color: rgba(69, 90, 100, 0.35);\n}\n.loader-container[_ngcontent-%COMP%]   .loader-overlay[_ngcontent-%COMP%]   .loader-spinner[_ngcontent-%COMP%] {\n  left: 50%;\n  top: 50%;\n  transform: translate(-50%, -50%);\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL3VpLW1vZHVsZS9jb21wb25lbnRzL2xvYWRlci9sb2FkZXIuY29tcG9uZW50LnNjc3MiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDSSxrQkFBQTtFQUNBLFdBQUE7RUFDQSxZQUFBO0FBQ0o7QUFDSTtFQUNJLGtCQUFBO0VBQ0EsV0FBQTtFQUNBLFlBQUE7RUFDQSx5Q0FBQTtBQUNSO0FBQ1E7RUFDSSxTQUFBO0VBQ0EsUUFBQTtFQUNBLGdDQUFBO0FBQ1oiLCJzb3VyY2VzQ29udGVudCI6WyIubG9hZGVyLWNvbnRhaW5lciB7XHJcbiAgICBwb3NpdGlvbjogcmVsYXRpdmU7XHJcbiAgICB3aWR0aDogMTAwJTtcclxuICAgIGhlaWdodDogMTAwJTtcclxuXHJcbiAgICAubG9hZGVyLW92ZXJsYXkge1xyXG4gICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogcmdiYSg2OSwgOTAsIDEwMCwgLjM1KTtcclxuXHJcbiAgICAgICAgLmxvYWRlci1zcGlubmVyIHtcclxuICAgICAgICAgICAgbGVmdDogNTAlO1xyXG4gICAgICAgICAgICB0b3A6IDUwJTtcclxuICAgICAgICAgICAgdHJhbnNmb3JtOiB0cmFuc2xhdGUoLTUwJSwgLTUwJSk7XHJcbiAgICAgICAgfVxyXG4gICAgfVxyXG59Il0sInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 6314:
/*!********************************************************!*\
  !*** ./src/app/modules/angular/ui-module/ui.module.ts ***!
  \********************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   UiModule: () => (/* binding */ UiModule)
/* harmony export */ });
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_material_toolbar__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/material/toolbar */ 2484);
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @angular/router */ 7947);
/* harmony import */ var _angular_material_button__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @angular/material/button */ 895);
/* harmony import */ var _components_loader_loader_component__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./components/loader/loader.component */ 8458);
/* harmony import */ var _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! @angular/material/progress-spinner */ 3910);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ 1699);







class UiModule {
  static #_ = this.ɵfac = function UiModule_Factory(t) {
    return new (t || UiModule)();
  };
  static #_2 = this.ɵmod = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineNgModule"]({
    type: UiModule
  });
  static #_3 = this.ɵinj = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineInjector"]({
    imports: [_angular_common__WEBPACK_IMPORTED_MODULE_2__.CommonModule, _angular_material_toolbar__WEBPACK_IMPORTED_MODULE_3__.MatToolbarModule, _angular_router__WEBPACK_IMPORTED_MODULE_4__.RouterModule, _angular_material_button__WEBPACK_IMPORTED_MODULE_5__.MatButtonModule, _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_6__.MatProgressSpinnerModule]
  });
}
(function () {
  (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵsetNgModuleScope"](UiModule, {
    declarations: [_components_loader_loader_component__WEBPACK_IMPORTED_MODULE_0__.LoaderComponent],
    imports: [_angular_common__WEBPACK_IMPORTED_MODULE_2__.CommonModule, _angular_material_toolbar__WEBPACK_IMPORTED_MODULE_3__.MatToolbarModule, _angular_router__WEBPACK_IMPORTED_MODULE_4__.RouterModule, _angular_material_button__WEBPACK_IMPORTED_MODULE_5__.MatButtonModule, _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_6__.MatProgressSpinnerModule],
    exports: [_components_loader_loader_component__WEBPACK_IMPORTED_MODULE_0__.LoaderComponent]
  });
})();

/***/ }),

/***/ 1644:
/*!********************************************************************************************************!*\
  !*** ./src/app/modules/upgrade/angular-js-upgrade/angular-js-lazy-load/angular-js-lazy-load.module.ts ***!
  \********************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AngularJsLazyLoadModule: () => (/* binding */ AngularJsLazyLoadModule)
/* harmony export */ });
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);


class AngularJsLazyLoadModule {
  static #_ = this.ɵfac = function AngularJsLazyLoadModule_Factory(t) {
    return new (t || AngularJsLazyLoadModule)();
  };
  static #_2 = this.ɵmod = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineNgModule"]({
    type: AngularJsLazyLoadModule
  });
  static #_3 = this.ɵinj = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjector"]({
    imports: [_angular_common__WEBPACK_IMPORTED_MODULE_1__.CommonModule]
  });
}
(function () {
  (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵsetNgModuleScope"](AngularJsLazyLoadModule, {
    imports: [_angular_common__WEBPACK_IMPORTED_MODULE_1__.CommonModule]
  });
})();

/***/ }),

/***/ 6275:
/*!********************************************!*\
  !*** ./src/app/shared/consts/app.const.ts ***!
  \********************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AppConst: () => (/* binding */ AppConst)
/* harmony export */ });
/* harmony import */ var src_environments_environment__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! src/environments/environment */ 553);

const AppConst = {
  ...src_environments_environment__WEBPACK_IMPORTED_MODULE_0__.environment
};

/***/ }),

/***/ 6858:
/*!***********************************************!*\
  !*** ./src/app/shared/consts/router.const.ts ***!
  \***********************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   RouterConst: () => (/* binding */ RouterConst)
/* harmony export */ });
const RouterConst = {
  Portal: 'em',
  Dashboard: {
    Root: 'Dashboard',
    Index: 'Index'
  },
  Settings: {
    Root: 'Settings',
    Plan: {
      Root: 'Plan',
      Detail: 'Detail'
    }
  },
  Administration: {
    Root: 'Administration',
    ESPPOfferingPeriods: {
      Root: 'ESPPOfferingPeriods',
      Detail: {
        Root: 'Detail',
        Profile: 'Profile',
        EnrollmentPeriods: 'EnrollmentPeriods',
        PurchasePeriods: {
          Root: 'PurchasePeriods',
          Profile: 'Profile'
        }
      }
    }
  }
};

/***/ }),

/***/ 3746:
/*!**************************************************************************!*\
  !*** ./src/app/shared/helper/storage/components/token-storage.helper.ts ***!
  \**************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   TokenStorageHelper: () => (/* binding */ TokenStorageHelper)
/* harmony export */ });
/* harmony import */ var _session_storage_helper__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../session-storage.helper */ 3402);

class TokenStorageHelper {
  static #_ = this.key = "ngStorage-accessToken";
  static get() {
    return _session_storage_helper__WEBPACK_IMPORTED_MODULE_0__.SessionStorageHelper.getString(TokenStorageHelper.key);
  }
  static set(value) {
    _session_storage_helper__WEBPACK_IMPORTED_MODULE_0__.SessionStorageHelper.setString(TokenStorageHelper.key, value);
  }
}

/***/ }),

/***/ 3402:
/*!*****************************************************************!*\
  !*** ./src/app/shared/helper/storage/session-storage.helper.ts ***!
  \*****************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   SessionStorageHelper: () => (/* binding */ SessionStorageHelper)
/* harmony export */ });
/* harmony import */ var _storage_helper__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./storage.helper */ 9331);

class SessionStorageHelper {
  static get(key) {
    return _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.get(sessionStorage, key);
  }
  static getString(key) {
    return _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.getString(sessionStorage, key);
  }
  static setString(key, value) {
    _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.setString(sessionStorage, key, value);
  }
}

/***/ }),

/***/ 9331:
/*!*********************************************************!*\
  !*** ./src/app/shared/helper/storage/storage.helper.ts ***!
  \*********************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   StorageHelper: () => (/* binding */ StorageHelper)
/* harmony export */ });
class StorageHelper {
  static get(storage, key) {
    const localValue = storage.getItem(key);
    if (!localValue) return null;
    if (typeof localValue === 'string') return JSON.parse(localValue);
    return localValue;
  }
  static getString(storage, key) {
    const localValue = storage.getItem(key);
    if (!localValue) return null;
    return localValue;
  }
  static set(storage, key, value) {
    storage.setItem(key, JSON.stringify(value));
  }
  static setString(storage, key, value) {
    storage.setItem(key, value);
  }
}

/***/ }),

/***/ 5768:
/*!********************************************************!*\
  !*** ./src/app/shared/interceptors/api.interceptor.ts ***!
  \********************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   ApiInterceptor: () => (/* binding */ ApiInterceptor)
/* harmony export */ });
/* harmony import */ var _consts_app_const__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../consts/app.const */ 6275);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ 1699);


class ApiInterceptor {
  /* eslint-disable  @typescript-eslint/no-explicit-any */
  intercept(req, next) {
    const dupReq = req.clone({
      url: _consts_app_const__WEBPACK_IMPORTED_MODULE_0__.AppConst.webApiEndpoint + req.url
    });
    return next.handle(dupReq);
  }
  static #_ = this.ɵfac = function ApiInterceptor_Factory(t) {
    return new (t || ApiInterceptor)();
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineInjectable"]({
    token: ApiInterceptor,
    factory: ApiInterceptor.ɵfac
  });
}

/***/ }),

/***/ 1286:
/*!*********************************************************!*\
  !*** ./src/app/shared/interceptors/auth.interceptor.ts ***!
  \*********************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AuthInterceptor: () => (/* binding */ AuthInterceptor)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _service_token_storage_service__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../service/token-storage.service */ 5996);


class AuthInterceptor {
  constructor(tokenStorageService) {
    this.tokenStorageService = tokenStorageService;
  }
  /* eslint-disable  @typescript-eslint/no-explicit-any */
  intercept(req, next) {
    const authToken = this.tokenStorageService.get();
    const authReq = req.clone({
      headers: req.headers.set('Authorization', "Bearer " + authToken)
    });
    // send cloned request with header to the next handler.
    return next.handle(authReq);
  }
  static #_ = this.ɵfac = function AuthInterceptor_Factory(t) {
    return new (t || AuthInterceptor)(_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵinject"](_service_token_storage_service__WEBPACK_IMPORTED_MODULE_0__.TokenStorageService));
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineInjectable"]({
    token: AuthInterceptor,
    factory: AuthInterceptor.ɵfac
  });
}

/***/ }),

/***/ 5996:
/*!*********************************************************!*\
  !*** ./src/app/shared/service/token-storage.service.ts ***!
  \*********************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   TokenStorageService: () => (/* binding */ TokenStorageService)
/* harmony export */ });
/* harmony import */ var _helper_storage_components_token_storage_helper__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../helper/storage/components/token-storage.helper */ 3746);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ 1699);


class TokenStorageService {
  get() {
    const tokens = document.cookie.split(";");
    const key = "Access=AccessToken=";
    let token = tokens.find(i => i.startsWith(key));
    if (token !== undefined && token !== null) {
      token = token.replace(key, "");
      token = token.split('&')[0];
      // if the cookie is populated, assume MVC did it right and store it as a backup
      // to support angularJs logic
      _helper_storage_components_token_storage_helper__WEBPACK_IMPORTED_MODULE_0__.TokenStorageHelper.set(`"${token}"`);
    } else {
      // if cookie failed, try to grab the last token from storage.
      const saved = _helper_storage_components_token_storage_helper__WEBPACK_IMPORTED_MODULE_0__.TokenStorageHelper.get();
      token = saved?.substring(1, saved.length - 1);
    }
    return token;
  }
  static #_ = this.ɵfac = function TokenStorageService_Factory(t) {
    return new (t || TokenStorageService)();
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineInjectable"]({
    token: TokenStorageService,
    factory: TokenStorageService.ɵfac,
    providedIn: 'root'
  });
}

/***/ }),

/***/ 7631:
/*!**********************************************!*\
  !*** ./src/environments/base/environment.ts ***!
  \**********************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   BaseEnvironment: () => (/* binding */ BaseEnvironment),
/* harmony export */   StyleEnum: () => (/* binding */ StyleEnum)
/* harmony export */ });
var StyleEnum;
(function (StyleEnum) {
  StyleEnum[StyleEnum["type1"] = 1] = "type1";
  StyleEnum[StyleEnum["type2"] = 2] = "type2";
  StyleEnum[StyleEnum["type3"] = 3] = "type3";
  StyleEnum[StyleEnum["type4"] = 4] = "type4";
  StyleEnum[StyleEnum["type5"] = 5] = "type5";
})(StyleEnum || (StyleEnum = {}));
const BaseEnvironment = {
  style: StyleEnum.type1
};

/***/ }),

/***/ 553:
/*!*****************************************!*\
  !*** ./src/environments/environment.ts ***!
  \*****************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   environment: () => (/* binding */ environment)
/* harmony export */ });
/* harmony import */ var _base_environment__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./base/environment */ 7631);

const environment = {
  ..._base_environment__WEBPACK_IMPORTED_MODULE_0__.BaseEnvironment,
  webApiEndpoint: 'http://localhost/em/api',
  style: _base_environment__WEBPACK_IMPORTED_MODULE_0__.StyleEnum.type4
};

/***/ }),

/***/ 4913:
/*!*********************!*\
  !*** ./src/main.ts ***!
  \*********************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _angular_platform_browser__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/platform-browser */ 6480);
/* harmony import */ var _app_app_app_module__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./app/app/app.module */ 8746);


_angular_platform_browser__WEBPACK_IMPORTED_MODULE_1__.platformBrowser().bootstrapModule(_app_app_app_module__WEBPACK_IMPORTED_MODULE_0__.AppModule)
// uncomment and bootstrap angularJs in case of ngUpgrade usage
// .then(platformRef => {
//   setAngularJSGlobal(angular);
//   const upgrade = platformRef.injector.get(UpgradeModule) as UpgradeModule;
//   const bootElement = document.body.querySelectorAll('[angular-js]')[0] as HTMLElement;
//   upgrade.bootstrap(bootElement, [module.name]);
// })
.catch(err => console.error(err));

/***/ })

},
/******/ __webpack_require__ => { // webpackRuntimeModules
/******/ var __webpack_exec__ = (moduleId) => (__webpack_require__(__webpack_require__.s = moduleId))
/******/ __webpack_require__.O(0, ["vendor"], () => (__webpack_exec__(4913)));
/******/ var __webpack_exports__ = __webpack_require__.O();
/******/ }
]);
//# sourceMappingURL=main.js.map