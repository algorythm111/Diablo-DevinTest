"use strict";
(self["webpackChunkDiabloAngular"] = self["webpackChunkDiabloAngular"] || []).push([["src_app_modules_angular_dashboard_dashboard_module_ts"],{

/***/ 305:
/*!***************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/dashboard.component.ts ***!
  \***************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardComponent: () => (/* binding */ DashboardComponent)
/* harmony export */ });
/* harmony import */ var src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! src/app/shared/consts/router.const */ 6858);
/* harmony import */ var _shared_dashboard_widget_enum__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./shared/dashboard-widget.enum */ 7670);
/* harmony import */ var rxjs__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! rxjs */ 2513);
/* harmony import */ var rxjs__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(/*! rxjs */ 274);
/* harmony import */ var src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! src/app/shared/enums/role.enum */ 1695);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _shared_dashboard_service__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ./shared/dashboard.service */ 5953);
/* harmony import */ var src_app_shared_service_profile_state_service__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! src/app/shared/service/profile-state.service */ 3450);
/* harmony import */ var _angular_platform_browser__WEBPACK_IMPORTED_MODULE_13__ = __webpack_require__(/*! @angular/platform-browser */ 6480);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_14__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_15__ = __webpack_require__(/*! @angular/router */ 7947);
/* harmony import */ var _shared_components_dashboard_announcements_dashboard_announcements_component__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ./shared/components/dashboard-announcements/dashboard-announcements.component */ 1884);
/* harmony import */ var _shared_components_dashboard_text_widget_dashboard_text_widget_component__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ./shared/components/dashboard-text-widget/dashboard-text-widget.component */ 6537);
/* harmony import */ var _shared_components_dashboard_news_widget_dashboard_news_widget_component__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! ./shared/components/dashboard-news-widget/dashboard-news-widget.component */ 6695);
/* harmony import */ var _shared_components_dashboard_share_balance_widget_dashboard_share_balance_widget_component__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ./shared/components/dashboard-share-balance-widget/dashboard-share-balance-widget.component */ 4585);
/* harmony import */ var _shared_components_dashboard_espp_milestones_widget_dashboard_espp_milestones_widget_component__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! ./shared/components/dashboard-espp-milestones-widget/dashboard-espp-milestones-widget.component */ 1484);















function DashboardComponent_div_10_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](0, "div", 9);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelement"](1, "app-dashboard-announcements", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]();
  }
  if (rf & 2) {
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("messages", ctx_r0.announcements);
  }
}
function DashboardComponent_div_11_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](0, "div", 9);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelement"](1, "app-dashboard-espp-milestones-widget");
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]();
  }
}
function DashboardComponent_div_12_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](0, "div", 9);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelement"](1, "app-dashboard-share-balance-widget");
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]();
  }
}
function DashboardComponent_div_13_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](0, "div", 9)(1, "app-dashboard-text-widget", 11)(2, "div", 12);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelement"](3, "app-dashboard-news-widget", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]()()();
  }
  if (rf & 2) {
    const ctx_r3 = _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("messages", ctx_r3.news);
  }
}
function DashboardComponent_div_14_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](0, "div", 9)(1, "app-dashboard-text-widget", 13)(2, "div", 12);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelement"](3, "app-dashboard-news-widget", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]()()();
  }
  if (rf & 2) {
    const ctx_r4 = _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("messages", ctx_r4.alerts);
  }
}
const _c0 = function (a1, a2, a3) {
  return ["/", a1, a2, a3];
};
class DashboardComponent {
  get showShareBalance() {
    return this.showShareBalanceRoleIds.some(i => i === this.profile?.roleId);
  }
  get showMilestones() {
    const roleId = this.profile?.roleId;
    if (!roleId) return false;
    return src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum[roleId] === src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum[src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum.ESPP_Plan_Admin] || src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum[roleId] === src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum[src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum.ESPP_ACCOUNTING_ADMIN];
  }
  constructor(dashboardService, profileStateService, titleService) {
    this.dashboardService = dashboardService;
    this.profileStateService = profileStateService;
    this.titleService = titleService;
    this.profile = null;
    this.dashboardMessages = null;
    this.announcements = null;
    this.news = null;
    this.alerts = null;
    this.RouterConst = src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_0__.RouterConst;
    this.RoleEnum = src_app_shared_enums_role_enum__WEBPACK_IMPORTED_MODULE_2__.RoleEnum;
    this.destroyed$ = new rxjs__WEBPACK_IMPORTED_MODULE_11__.Subject();
    this.showShareBalanceRoleIds = [22, 31, 32, 301, 601];
    this.titleService.setTitle('Dashboard');
    this.profileStateService.reloadProfile();
    this.dashboardService.getMessages().subscribe(result => {
      this.dashboardMessages = result.data;
      this.news = this.filterMessagesByType(this.dashboardMessages, _shared_dashboard_widget_enum__WEBPACK_IMPORTED_MODULE_1__.DashboardWidgetEnum.News);
      this.announcements = this.filterMessagesByType(this.dashboardMessages, _shared_dashboard_widget_enum__WEBPACK_IMPORTED_MODULE_1__.DashboardWidgetEnum.Announcement);
      this.alerts = this.filterMessagesByType(this.dashboardMessages, _shared_dashboard_widget_enum__WEBPACK_IMPORTED_MODULE_1__.DashboardWidgetEnum.Alert);
    });
    this.profileStateService.userProfile.pipe((0,rxjs__WEBPACK_IMPORTED_MODULE_12__.takeUntil)(this.destroyed$)).subscribe(result => {
      this.profile = result;
    });
  }
  filterMessagesByType(models, type) {
    return models.filter(i => i.widget === _shared_dashboard_widget_enum__WEBPACK_IMPORTED_MODULE_1__.DashboardWidgetEnum[type]);
  }
  ngOnDestroy() {
    this.destroyed$.next();
    this.destroyed$.complete();
  }
  static #_ = this.ɵfac = function DashboardComponent_Factory(t) {
    return new (t || DashboardComponent)(_angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵdirectiveInject"](_shared_dashboard_service__WEBPACK_IMPORTED_MODULE_3__.DashboardService), _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵdirectiveInject"](src_app_shared_service_profile_state_service__WEBPACK_IMPORTED_MODULE_4__.ProfileStateService), _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵdirectiveInject"](_angular_platform_browser__WEBPACK_IMPORTED_MODULE_13__.Title));
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵdefineComponent"]({
    type: DashboardComponent,
    selectors: [["app-dashboard"]],
    decls: 15,
    vars: 13,
    consts: [[1, "container-fluid", "title-bar-container"], [1, "row", "title-bar"], [1, "col-sm-5", "pull-left"], [1, "company-name", "ng-binding", 3, "routerLink"], [1, "row-spacer"], [1, "container"], [1, "row"], [1, "col-sm-12", 3, "hidden"], ["class", "col-sm-6", 4, "ngIf"], [1, "col-sm-6"], [3, "messages"], ["iconClass", "ri-newspaper-line ri-lg", "headerText", "Resources"], [1, "card-body", "widget-card"], ["iconClass", "ri-alert-line ri-lg", "headerText", "Alerts"]],
    template: function DashboardComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](0, "div", 0)(1, "div", 1)(2, "div", 2)(3, "h1")(4, "a", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtext"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]()()()()();
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelement"](6, "div", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementStart"](7, "div", 5)(8, "div", 6)(9, "div", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtemplate"](10, DashboardComponent_div_10_Template, 2, 1, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtemplate"](11, DashboardComponent_div_11_Template, 2, 0, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtemplate"](12, DashboardComponent_div_12_Template, 2, 0, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtemplate"](13, DashboardComponent_div_13_Template, 4, 1, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtemplate"](14, DashboardComponent_div_14_Template, 4, 1, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵelementEnd"]()()();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("routerLink", _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵpureFunction3"](9, _c0, ctx.RouterConst.Portal, ctx.RouterConst.Dashboard.Root, ctx.RouterConst.Dashboard.Index));
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵtextInterpolate2"](" Dashboard ", (ctx.profile == null ? null : ctx.profile.companyName) ? "-" : "", " ", ctx.profile == null ? null : ctx.profile.companyName, " ");
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("hidden", !ctx.dashboardMessages);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("ngIf", ctx.announcements && ctx.announcements.length > 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("ngIf", ctx.showMilestones);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("ngIf", ctx.showShareBalance);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("ngIf", ctx.news && ctx.news.length > 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_10__["ɵɵproperty"]("ngIf", ctx.alerts && ctx.alerts.length > 0);
      }
    },
    dependencies: [_angular_common__WEBPACK_IMPORTED_MODULE_14__.NgIf, _angular_router__WEBPACK_IMPORTED_MODULE_15__.RouterLink, _shared_components_dashboard_announcements_dashboard_announcements_component__WEBPACK_IMPORTED_MODULE_5__.DashboardAnnouncementsComponent, _shared_components_dashboard_text_widget_dashboard_text_widget_component__WEBPACK_IMPORTED_MODULE_6__.DashboardTextWidgetComponent, _shared_components_dashboard_news_widget_dashboard_news_widget_component__WEBPACK_IMPORTED_MODULE_7__.DashboardNewsWidgetComponent, _shared_components_dashboard_share_balance_widget_dashboard_share_balance_widget_component__WEBPACK_IMPORTED_MODULE_8__.DashboardShareBalanceWidgetComponent, _shared_components_dashboard_espp_milestones_widget_dashboard_espp_milestones_widget_component__WEBPACK_IMPORTED_MODULE_9__.DashboardEsppMilestonesWidgetComponent],
    styles: [".company-name[_ngcontent-%COMP%] {\n  color: #37474F;\n  font-size: 1.2em;\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL2Rhc2hib2FyZC9jb21wb25lbnRzL2Rhc2hib2FyZC9kYXNoYm9hcmQuY29tcG9uZW50LnNjc3MiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDSSxjQUFBO0VBQ0EsZ0JBQUE7QUFDSiIsInNvdXJjZXNDb250ZW50IjpbIi5jb21wYW55LW5hbWUge1xyXG4gICAgY29sb3I6ICMzNzQ3NEY7XHJcbiAgICBmb250LXNpemU6IDEuMmVtO1xyXG59XHJcblxyXG4iXSwic291cmNlUm9vdCI6IiJ9 */", ".widget-card[_ngcontent-%COMP%] {\n  height: 260px;\n  overflow-x: hidden;\n  overflow-y: auto;\n  line-height: 16px;\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL2Rhc2hib2FyZC9jb21wb25lbnRzL2Rhc2hib2FyZC9zaGFyZWQvZGFzaGJvYXJkLWJhc2Uuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNJLGFBQUE7RUFDQSxrQkFBQTtFQUNBLGdCQUFBO0VBQ0EsaUJBQUE7QUFDSiIsInNvdXJjZXNDb250ZW50IjpbIi53aWRnZXQtY2FyZCB7XHJcbiAgICBoZWlnaHQ6IDI2MHB4O1xyXG4gICAgb3ZlcmZsb3cteDogaGlkZGVuO1xyXG4gICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgIGxpbmUtaGVpZ2h0OiAxNnB4O1xyXG59Il0sInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 1884:
/*!***********************************************************************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/components/dashboard-announcements/dashboard-announcements.component.ts ***!
  \***********************************************************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardAnnouncementsComponent: () => (/* binding */ DashboardAnnouncementsComponent)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common */ 6575);


function DashboardAnnouncementsComponent_div_8_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](1, "div", 8);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
  }
  if (rf & 2) {
    const item_r1 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("innerHTML", item_r1.message, _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵsanitizeHtml"]);
  }
}
class DashboardAnnouncementsComponent {
  constructor() {
    this.messages = [];
  }
  static #_ = this.ɵfac = function DashboardAnnouncementsComponent_Factory(t) {
    return new (t || DashboardAnnouncementsComponent)();
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({
    type: DashboardAnnouncementsComponent,
    selectors: [["app-dashboard-announcements"]],
    inputs: {
      messages: "messages"
    },
    decls: 10,
    vars: 1,
    consts: [[1, "card", "card-default"], [1, "card-heading", "widget-heading"], [1, "ri-notification-4-line", "ri-lg"], [1, "card-body", "widget-card"], [1, "row"], [1, "col-sm-12"], [4, "ngFor", "ngForOf"], [1, "col-sm-1"], [3, "innerHTML"]],
    template: function DashboardAnnouncementsComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div")(1, "div", 0)(2, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](3, "i", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](4, " Announcements ");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "div", 3)(6, "div", 4)(7, "div", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](8, DashboardAnnouncementsComponent_div_8_Template, 2, 1, "div", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](9, "div", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]()()()();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", ctx.messages);
      }
    },
    dependencies: [_angular_common__WEBPACK_IMPORTED_MODULE_1__.NgForOf],
    styles: ["/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsInNvdXJjZVJvb3QiOiIifQ== */", ".widget-card[_ngcontent-%COMP%] {\n  height: 260px;\n  overflow-x: hidden;\n  overflow-y: auto;\n  line-height: 16px;\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL2Rhc2hib2FyZC9jb21wb25lbnRzL2Rhc2hib2FyZC9zaGFyZWQvZGFzaGJvYXJkLWJhc2Uuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNJLGFBQUE7RUFDQSxrQkFBQTtFQUNBLGdCQUFBO0VBQ0EsaUJBQUE7QUFDSiIsInNvdXJjZXNDb250ZW50IjpbIi53aWRnZXQtY2FyZCB7XHJcbiAgICBoZWlnaHQ6IDI2MHB4O1xyXG4gICAgb3ZlcmZsb3cteDogaGlkZGVuO1xyXG4gICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgIGxpbmUtaGVpZ2h0OiAxNnB4O1xyXG59Il0sInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 1484:
/*!*****************************************************************************************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/components/dashboard-espp-milestones-widget/dashboard-espp-milestones-widget.component.ts ***!
  \*****************************************************************************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardEsppMilestonesWidgetComponent: () => (/* binding */ DashboardEsppMilestonesWidgetComponent)
/* harmony export */ });
/* harmony import */ var src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! src/app/shared/consts/router.const */ 6858);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _dashboard_service__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../dashboard.service */ 5953);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @angular/router */ 7947);
/* harmony import */ var _ui_module_components_loader_loader_component__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../../../../../../ui-module/components/loader/loader.component */ 8458);






const _c0 = function (a1, a2, a3, a4, a5, a6) {
  return ["/", a1, a2, a3, a4, a5, a6];
};
function DashboardEsppMilestonesWidgetComponent_tr_9_a_2_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](0, "a", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]();
  }
  if (rf & 2) {
    const item_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵnextContext"]().$implicit;
    const ctx_r2 = _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("routerLink", _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵpureFunction6"](2, _c0, ctx_r2.RouterConst.Portal, ctx_r2.RouterConst.Administration.Root, ctx_r2.RouterConst.Administration.ESPPOfferingPeriods.Root, ctx_r2.RouterConst.Administration.ESPPOfferingPeriods.Detail.Root, item_r1.offeringPeriodId + "#", ctx_r2.RouterConst.Administration.ESPPOfferingPeriods.Detail.Profile));
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtextInterpolate1"](" ", item_r1.milestoneDate, " ");
  }
}
const _c1 = function (a1, a2, a3, a4, a5, a6, a7) {
  return ["/", a1, a2, a3, a4, a5, a6, a7];
};
function DashboardEsppMilestonesWidgetComponent_tr_9_a_3_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](0, "a", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]();
  }
  if (rf & 2) {
    const item_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵnextContext"]().$implicit;
    const ctx_r3 = _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("routerLink", _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵpureFunction7"](2, _c1, ctx_r3.RouterConst.Portal, ctx_r3.RouterConst.Administration.Root, ctx_r3.RouterConst.Administration.ESPPOfferingPeriods.Root, ctx_r3.RouterConst.Administration.ESPPOfferingPeriods.Detail.Root, item_r1.offeringPeriodId + "#", ctx_r3.RouterConst.Administration.ESPPOfferingPeriods.Detail.PurchasePeriods.Root, ctx_r3.RouterConst.Administration.ESPPOfferingPeriods.Detail.PurchasePeriods.Profile));
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtextInterpolate1"](" ", item_r1.milestoneDate, " ");
  }
}
function DashboardEsppMilestonesWidgetComponent_tr_9_a_4_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](0, "a", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]();
  }
  if (rf & 2) {
    const item_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵnextContext"]().$implicit;
    const ctx_r4 = _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("routerLink", _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵpureFunction6"](2, _c0, ctx_r4.RouterConst.Portal, ctx_r4.RouterConst.Administration.Root, ctx_r4.RouterConst.Administration.ESPPOfferingPeriods.Root, ctx_r4.RouterConst.Administration.ESPPOfferingPeriods.Detail.Root, item_r1.offeringPeriodId + "#", ctx_r4.RouterConst.Administration.ESPPOfferingPeriods.Detail.EnrollmentPeriods));
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtextInterpolate1"](" ", item_r1.milestoneDate, " ");
  }
}
function DashboardEsppMilestonesWidgetComponent_tr_9_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](0, "tr")(1, "td", 7);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtemplate"](2, DashboardEsppMilestonesWidgetComponent_tr_9_a_2_Template, 2, 9, "a", 8);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtemplate"](3, DashboardEsppMilestonesWidgetComponent_tr_9_a_3_Template, 2, 10, "a", 8);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtemplate"](4, DashboardEsppMilestonesWidgetComponent_tr_9_a_4_Template, 2, 9, "a", 8);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](5, "td", 9);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtext"](6);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]()();
  }
  if (rf & 2) {
    const item_r1 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("ngIf", item_r1.category === "O");
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("ngIf", item_r1.category === "P");
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("ngIf", item_r1.category === "E");
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtextInterpolate1"](" ", item_r1.name, " ");
  }
}
class DashboardEsppMilestonesWidgetComponent {
  constructor(dashboardService) {
    this.dashboardService = dashboardService;
    this.data = [];
    this.RouterConst = src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_0__.RouterConst;
    this.dashboardService.getEsppMilestones().subscribe(result => this.data = result.data);
  }
  static #_ = this.ɵfac = function DashboardEsppMilestonesWidgetComponent_Factory(t) {
    return new (t || DashboardEsppMilestonesWidgetComponent)(_angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵdirectiveInject"](_dashboard_service__WEBPACK_IMPORTED_MODULE_1__.DashboardService));
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵdefineComponent"]({
    type: DashboardEsppMilestonesWidgetComponent,
    selectors: [["app-dashboard-espp-milestones-widget"]],
    decls: 10,
    vars: 2,
    consts: [[1, "card", "card-default"], [3, "loaded"], [1, "card-heading", "widget-heading"], ["aria-hidden", "true", 1, "ri-flag-fill", "ri-lg"], [1, "card-body", "widget-card"], [1, "table"], [4, "ngFor", "ngForOf"], [1, "widget-item-link"], [3, "routerLink", 4, "ngIf"], [1, "widget-item-name", "text-left"], [3, "routerLink"]],
    template: function DashboardEsppMilestonesWidgetComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](0, "div")(1, "div", 0)(2, "app-loader", 1)(3, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelement"](4, "i", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtext"](5, " Milestones ");
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementStart"](6, "div", 4)(7, "table", 5)(8, "tbody");
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵtemplate"](9, DashboardEsppMilestonesWidgetComponent_tr_9_Template, 7, 4, "tr", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵelementEnd"]()()()()()();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("loaded", !!ctx.data);
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵadvance"](7);
        _angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵproperty"]("ngForOf", ctx.data);
      }
    },
    dependencies: [_angular_common__WEBPACK_IMPORTED_MODULE_4__.NgForOf, _angular_common__WEBPACK_IMPORTED_MODULE_4__.NgIf, _angular_router__WEBPACK_IMPORTED_MODULE_5__.RouterLink, _ui_module_components_loader_loader_component__WEBPACK_IMPORTED_MODULE_2__.LoaderComponent],
    styles: [".widget-item-link[_ngcontent-%COMP%] {\n  width: \"20%\";\n  border: none;\n  align: center;\n}\n\n.widget-item-name[_ngcontent-%COMP%] {\n  width: 80%;\n  border: none;\n  vertical-align: middle;\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL2Rhc2hib2FyZC9jb21wb25lbnRzL2Rhc2hib2FyZC9zaGFyZWQvY29tcG9uZW50cy9kYXNoYm9hcmQtZXNwcC1taWxlc3RvbmVzLXdpZGdldC9kYXNoYm9hcmQtZXNwcC1taWxlc3RvbmVzLXdpZGdldC5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNJLFlBQUE7RUFDQSxZQUFBO0VBQ0EsYUFBQTtBQUNKOztBQUVBO0VBQ0ksVUFBQTtFQUNBLFlBQUE7RUFDQSxzQkFBQTtBQUNKIiwic291cmNlc0NvbnRlbnQiOlsiLndpZGdldC1pdGVtLWxpbmsge1xyXG4gICAgd2lkdGg6IFwiMjAlXCI7XHJcbiAgICBib3JkZXI6IG5vbmU7XHJcbiAgICBhbGlnbjogY2VudGVyO1xyXG59XHJcblxyXG4ud2lkZ2V0LWl0ZW0tbmFtZSB7XHJcbiAgICB3aWR0aDogODAlO1xyXG4gICAgYm9yZGVyOiBub25lO1xyXG4gICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxufSJdLCJzb3VyY2VSb290IjoiIn0= */", ".widget-card[_ngcontent-%COMP%] {\n  height: 260px;\n  overflow-x: hidden;\n  overflow-y: auto;\n  line-height: 16px;\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL2Rhc2hib2FyZC9jb21wb25lbnRzL2Rhc2hib2FyZC9zaGFyZWQvZGFzaGJvYXJkLWJhc2Uuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNJLGFBQUE7RUFDQSxrQkFBQTtFQUNBLGdCQUFBO0VBQ0EsaUJBQUE7QUFDSiIsInNvdXJjZXNDb250ZW50IjpbIi53aWRnZXQtY2FyZCB7XHJcbiAgICBoZWlnaHQ6IDI2MHB4O1xyXG4gICAgb3ZlcmZsb3cteDogaGlkZGVuO1xyXG4gICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgIGxpbmUtaGVpZ2h0OiAxNnB4O1xyXG59Il0sInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 6695:
/*!*******************************************************************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/components/dashboard-news-widget/dashboard-news-widget.component.ts ***!
  \*******************************************************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardNewsWidgetComponent: () => (/* binding */ DashboardNewsWidgetComponent)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common */ 6575);


function DashboardNewsWidgetComponent_div_2_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](1, "div", 3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
  }
  if (rf & 2) {
    const item_r1 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("innerHTML", item_r1.message, _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵsanitizeHtml"]);
  }
}
class DashboardNewsWidgetComponent {
  constructor() {
    this.messages = [];
  }
  static #_ = this.ɵfac = function DashboardNewsWidgetComponent_Factory(t) {
    return new (t || DashboardNewsWidgetComponent)();
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({
    type: DashboardNewsWidgetComponent,
    selectors: [["app-dashboard-news-widget"]],
    inputs: {
      messages: "messages"
    },
    decls: 3,
    vars: 1,
    consts: [[1, "row"], [1, "col-sm-12"], [4, "ngFor", "ngForOf"], [1, "col-sm-12", 3, "innerHTML"]],
    template: function DashboardNewsWidgetComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0)(1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](2, DashboardNewsWidgetComponent_div_2_Template, 2, 1, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]()();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", ctx.messages);
      }
    },
    dependencies: [_angular_common__WEBPACK_IMPORTED_MODULE_1__.NgForOf],
    styles: ["/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 4585:
/*!*************************************************************************************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/components/dashboard-share-balance-widget/dashboard-share-balance-widget.component.ts ***!
  \*************************************************************************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardShareBalanceWidgetComponent: () => (/* binding */ DashboardShareBalanceWidgetComponent)
/* harmony export */ });
/* harmony import */ var rxjs__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! rxjs */ 2513);
/* harmony import */ var src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! src/app/shared/consts/router.const */ 6858);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var src_app_shared_service_http_service_plan_service__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! src/app/shared/service/http-service/plan.service */ 8040);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! @angular/router */ 7947);
/* harmony import */ var _ui_module_components_loader_loader_component__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../../../../../../ui-module/components/loader/loader.component */ 8458);
/* harmony import */ var src_app_shared_pipes_decimal_number_pipe__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! src/app/shared/pipes/decimal-number.pipe */ 8760);








const _c0 = function (a1, a2, a3, a4, a5) {
  return ["/", a1, a2, a3, a4, a5];
};
function DashboardShareBalanceWidgetComponent_tr_15_Template(rf, ctx) {
  if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementStart"](0, "tr")(1, "td")(2, "a", 8);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtext"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementEnd"]()();
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementStart"](4, "td", 6);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtext"](5);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵpipe"](6, "decimalNumber");
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementEnd"]()();
  }
  if (rf & 2) {
    const item_r1 = ctx.$implicit;
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵproperty"]("routerLink", _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵpureFunction5"](5, _c0, ctx_r0.RouterConst.Portal, ctx_r0.RouterConst.Settings.Root, ctx_r0.RouterConst.Settings.Plan.Root, ctx_r0.RouterConst.Settings.Plan.Detail, item_r1.id));
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtextInterpolate1"](" ", item_r1.planName, " ");
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtextInterpolate1"](" ", _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵpipeBind1"](6, 3, item_r1.currentReserveShares), " ");
  }
}
class DashboardShareBalanceWidgetComponent {
  constructor(planService) {
    this.planService = planService;
    this.data = null;
    this.RouterConst = src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_0__.RouterConst;
    this.destroyed$ = new rxjs__WEBPACK_IMPORTED_MODULE_5__.Subject();
    this.planService.getPlans().subscribe(result => this.data = result.data);
  }
  ngOnDestroy() {
    this.destroyed$.next();
    this.destroyed$.complete();
  }
  static #_ = this.ɵfac = function DashboardShareBalanceWidgetComponent_Factory(t) {
    return new (t || DashboardShareBalanceWidgetComponent)(_angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵdirectiveInject"](src_app_shared_service_http_service_plan_service__WEBPACK_IMPORTED_MODULE_1__.PlanService));
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵdefineComponent"]({
    type: DashboardShareBalanceWidgetComponent,
    selectors: [["app-dashboard-share-balance-widget"]],
    decls: 16,
    vars: 2,
    consts: [[1, "card", "card-default"], [3, "loaded"], [1, "card-heading", "widget-heading"], [1, "ri-bar-chart-grouped-line", "ri-lg"], [1, "card-body", "widget-card"], [1, "table"], [1, "text-right"], [4, "ngFor", "ngForOf"], [3, "routerLink"]],
    template: function DashboardShareBalanceWidgetComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementStart"](0, "div")(1, "div", 0)(2, "app-loader", 1)(3, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelement"](4, "i", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtext"](5, " Shares Allocated ");
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementStart"](6, "div", 4)(7, "table", 5)(8, "thead")(9, "tr")(10, "th");
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtext"](11, "Plan");
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementStart"](12, "th", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtext"](13, "Approved Shares");
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementEnd"]()()();
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementStart"](14, "tbody");
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵtemplate"](15, DashboardShareBalanceWidgetComponent_tr_15_Template, 7, 11, "tr", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵelementEnd"]()()()()()();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵproperty"]("loaded", !!ctx.data);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵadvance"](13);
        _angular_core__WEBPACK_IMPORTED_MODULE_4__["ɵɵproperty"]("ngForOf", ctx.data);
      }
    },
    dependencies: [_angular_common__WEBPACK_IMPORTED_MODULE_6__.NgForOf, _angular_router__WEBPACK_IMPORTED_MODULE_7__.RouterLink, _ui_module_components_loader_loader_component__WEBPACK_IMPORTED_MODULE_2__.LoaderComponent, src_app_shared_pipes_decimal_number_pipe__WEBPACK_IMPORTED_MODULE_3__.DecimalNumberPipe],
    styles: ["/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsInNvdXJjZVJvb3QiOiIifQ== */", ".widget-card[_ngcontent-%COMP%] {\n  height: 260px;\n  overflow-x: hidden;\n  overflow-y: auto;\n  line-height: 16px;\n}\n/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8uL3NyYy9hcHAvbW9kdWxlcy9hbmd1bGFyL2Rhc2hib2FyZC9jb21wb25lbnRzL2Rhc2hib2FyZC9zaGFyZWQvZGFzaGJvYXJkLWJhc2Uuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNJLGFBQUE7RUFDQSxrQkFBQTtFQUNBLGdCQUFBO0VBQ0EsaUJBQUE7QUFDSiIsInNvdXJjZXNDb250ZW50IjpbIi53aWRnZXQtY2FyZCB7XHJcbiAgICBoZWlnaHQ6IDI2MHB4O1xyXG4gICAgb3ZlcmZsb3cteDogaGlkZGVuO1xyXG4gICAgb3ZlcmZsb3cteTogYXV0bztcclxuICAgIGxpbmUtaGVpZ2h0OiAxNnB4O1xyXG59Il0sInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 6537:
/*!*******************************************************************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/components/dashboard-text-widget/dashboard-text-widget.component.ts ***!
  \*******************************************************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardTextWidgetComponent: () => (/* binding */ DashboardTextWidgetComponent)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);

const _c0 = ["*"];
class DashboardTextWidgetComponent {
  constructor() {
    this.iconClass = '';
    this.headerText = '';
  }
  static #_ = this.ɵfac = function DashboardTextWidgetComponent_Factory(t) {
    return new (t || DashboardTextWidgetComponent)();
  };
  static #_2 = this.ɵcmp = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({
    type: DashboardTextWidgetComponent,
    selectors: [["app-dashboard-text-widget"]],
    inputs: {
      iconClass: "iconClass",
      headerText: "headerText"
    },
    ngContentSelectors: _c0,
    decls: 6,
    vars: 4,
    consts: [[1, "card", "card-default"], [1, "card-heading", "widget-heading"]],
    template: function DashboardTextWidgetComponent_Template(rf, ctx) {
      if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵprojectionDef"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div")(1, "div", 0)(2, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](3, "i");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵprojection"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]()();
      }
      if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵclassMap"](ctx.iconClass);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate1"](" ", ctx.headerText, " ");
      }
    },
    styles: ["/*# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsInNvdXJjZVJvb3QiOiIifQ== */"]
  });
}

/***/ }),

/***/ 7670:
/*!************************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/dashboard-widget.enum.ts ***!
  \************************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardWidgetEnum: () => (/* binding */ DashboardWidgetEnum)
/* harmony export */ });
var DashboardWidgetEnum;
(function (DashboardWidgetEnum) {
  DashboardWidgetEnum[DashboardWidgetEnum["Alert"] = 0] = "Alert";
  DashboardWidgetEnum[DashboardWidgetEnum["News"] = 1] = "News";
  DashboardWidgetEnum[DashboardWidgetEnum["Announcement"] = 2] = "Announcement";
})(DashboardWidgetEnum || (DashboardWidgetEnum = {}));

/***/ }),

/***/ 5953:
/*!********************************************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/components/dashboard/shared/dashboard.service.ts ***!
  \********************************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardService: () => (/* binding */ DashboardService)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_common_http__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common/http */ 4860);


class DashboardService {
  constructor(httpClient) {
    this.httpClient = httpClient;
    this.endpoint = '/home';
  }
  getMessages() {
    return this.httpClient.get(`${this.endpoint}/messages`);
  }
  getEsppMilestones() {
    return this.httpClient.get(`${this.endpoint}/esppmilestone`);
  }
  static #_ = this.ɵfac = function DashboardService_Factory(t) {
    return new (t || DashboardService)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵinject"](_angular_common_http__WEBPACK_IMPORTED_MODULE_1__.HttpClient));
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjectable"]({
    token: DashboardService,
    factory: DashboardService.ɵfac,
    providedIn: 'root'
  });
}

/***/ }),

/***/ 2691:
/*!***********************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/dashboard-routing.module.ts ***!
  \***********************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardRoutingModule: () => (/* binding */ DashboardRoutingModule)
/* harmony export */ });
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/router */ 7947);
/* harmony import */ var _components_dashboard_dashboard_component__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./components/dashboard/dashboard.component */ 305);
/* harmony import */ var src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! src/app/shared/consts/router.const */ 6858);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/core */ 1699);





const routes = [{
  path: '',
  redirectTo: src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Dashboard.Index,
  pathMatch: 'full'
}, {
  path: src_app_shared_consts_router_const__WEBPACK_IMPORTED_MODULE_1__.RouterConst.Dashboard.Index,
  component: _components_dashboard_dashboard_component__WEBPACK_IMPORTED_MODULE_0__.DashboardComponent
}];
class DashboardRoutingModule {
  static #_ = this.ɵfac = function DashboardRoutingModule_Factory(t) {
    return new (t || DashboardRoutingModule)();
  };
  static #_2 = this.ɵmod = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_2__["ɵɵdefineNgModule"]({
    type: DashboardRoutingModule
  });
  static #_3 = this.ɵinj = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_2__["ɵɵdefineInjector"]({
    imports: [_angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule.forChild(routes), _angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule]
  });
}
(function () {
  (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_2__["ɵɵsetNgModuleScope"](DashboardRoutingModule, {
    imports: [_angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule],
    exports: [_angular_router__WEBPACK_IMPORTED_MODULE_3__.RouterModule]
  });
})();

/***/ }),

/***/ 9080:
/*!***************************************************************!*\
  !*** ./src/app/modules/angular/dashboard/dashboard.module.ts ***!
  \***************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DashboardModule: () => (/* binding */ DashboardModule)
/* harmony export */ });
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! @angular/common */ 6575);
/* harmony import */ var _components_dashboard_dashboard_component__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./components/dashboard/dashboard.component */ 305);
/* harmony import */ var _dashboard_routing_module__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./dashboard-routing.module */ 2691);
/* harmony import */ var _components_dashboard_shared_components_dashboard_announcements_dashboard_announcements_component__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./components/dashboard/shared/components/dashboard-announcements/dashboard-announcements.component */ 1884);
/* harmony import */ var _components_dashboard_shared_components_dashboard_text_widget_dashboard_text_widget_component__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ./components/dashboard/shared/components/dashboard-text-widget/dashboard-text-widget.component */ 6537);
/* harmony import */ var _components_dashboard_shared_components_dashboard_news_widget_dashboard_news_widget_component__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ./components/dashboard/shared/components/dashboard-news-widget/dashboard-news-widget.component */ 6695);
/* harmony import */ var _components_dashboard_shared_components_dashboard_share_balance_widget_dashboard_share_balance_widget_component__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ./components/dashboard/shared/components/dashboard-share-balance-widget/dashboard-share-balance-widget.component */ 4585);
/* harmony import */ var _components_dashboard_shared_components_dashboard_espp_milestones_widget_dashboard_espp_milestones_widget_component__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ./components/dashboard/shared/components/dashboard-espp-milestones-widget/dashboard-espp-milestones-widget.component */ 1484);
/* harmony import */ var _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! @angular/material/progress-spinner */ 3910);
/* harmony import */ var src_app_shared_pipes_decimal_number_pipe__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! src/app/shared/pipes/decimal-number.pipe */ 8760);
/* harmony import */ var _ui_module_ui_module__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ../ui-module/ui.module */ 6314);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! @angular/core */ 1699);













class DashboardModule {
  static #_ = this.ɵfac = function DashboardModule_Factory(t) {
    return new (t || DashboardModule)();
  };
  static #_2 = this.ɵmod = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_9__["ɵɵdefineNgModule"]({
    type: DashboardModule
  });
  static #_3 = this.ɵinj = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_9__["ɵɵdefineInjector"]({
    providers: [_angular_common__WEBPACK_IMPORTED_MODULE_10__.DecimalPipe, src_app_shared_pipes_decimal_number_pipe__WEBPACK_IMPORTED_MODULE_7__.DecimalNumberPipe],
    imports: [_angular_common__WEBPACK_IMPORTED_MODULE_10__.CommonModule, _dashboard_routing_module__WEBPACK_IMPORTED_MODULE_1__.DashboardRoutingModule, _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_11__.MatProgressSpinnerModule, _ui_module_ui_module__WEBPACK_IMPORTED_MODULE_8__.UiModule]
  });
}
(function () {
  (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_9__["ɵɵsetNgModuleScope"](DashboardModule, {
    declarations: [_components_dashboard_dashboard_component__WEBPACK_IMPORTED_MODULE_0__.DashboardComponent, _components_dashboard_shared_components_dashboard_announcements_dashboard_announcements_component__WEBPACK_IMPORTED_MODULE_2__.DashboardAnnouncementsComponent, _components_dashboard_shared_components_dashboard_text_widget_dashboard_text_widget_component__WEBPACK_IMPORTED_MODULE_3__.DashboardTextWidgetComponent, _components_dashboard_shared_components_dashboard_news_widget_dashboard_news_widget_component__WEBPACK_IMPORTED_MODULE_4__.DashboardNewsWidgetComponent, _components_dashboard_shared_components_dashboard_share_balance_widget_dashboard_share_balance_widget_component__WEBPACK_IMPORTED_MODULE_5__.DashboardShareBalanceWidgetComponent, _components_dashboard_shared_components_dashboard_espp_milestones_widget_dashboard_espp_milestones_widget_component__WEBPACK_IMPORTED_MODULE_6__.DashboardEsppMilestonesWidgetComponent, src_app_shared_pipes_decimal_number_pipe__WEBPACK_IMPORTED_MODULE_7__.DecimalNumberPipe],
    imports: [_angular_common__WEBPACK_IMPORTED_MODULE_10__.CommonModule, _dashboard_routing_module__WEBPACK_IMPORTED_MODULE_1__.DashboardRoutingModule, _angular_material_progress_spinner__WEBPACK_IMPORTED_MODULE_11__.MatProgressSpinnerModule, _ui_module_ui_module__WEBPACK_IMPORTED_MODULE_8__.UiModule]
  });
})();

/***/ }),

/***/ 1695:
/*!*******************************************!*\
  !*** ./src/app/shared/enums/role.enum.ts ***!
  \*******************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   RoleEnum: () => (/* binding */ RoleEnum)
/* harmony export */ });
// duplicated from RoleEnum angularJs file; in case of changes change both;
var RoleEnum;
(function (RoleEnum) {
  RoleEnum[RoleEnum["AAA"] = 100] = "AAA";
  RoleEnum[RoleEnum["Accounting_Anonymous"] = 205] = "Accounting_Anonymous";
  RoleEnum[RoleEnum["Accounting_C"] = 601] = "Accounting_C";
  RoleEnum[RoleEnum["Activity_And_Acctg_Reports"] = 203] = "Activity_And_Acctg_Reports";
  RoleEnum[RoleEnum["Advisor"] = 6] = "Advisor";
  RoleEnum[RoleEnum["AIAP_Admin"] = 600] = "AIAP_Admin";
  RoleEnum[RoleEnum["Attorney"] = 27] = "Attorney";
  RoleEnum[RoleEnum["Auto_Ex_Demo"] = 181] = "Auto_Ex_Demo";
  RoleEnum[RoleEnum["Banker"] = 141] = "Banker";
  RoleEnum[RoleEnum["Batch_Reporting_Only"] = 521] = "Batch_Reporting_Only";
  RoleEnum[RoleEnum["Broker"] = 561] = "Broker";
  RoleEnum[RoleEnum["Broker_CSR"] = 240] = "Broker_CSR";
  RoleEnum[RoleEnum["Brokerage_Operations"] = 10] = "Brokerage_Operations";
  RoleEnum[RoleEnum["Centerline_Reporting"] = 204] = "Centerline_Reporting";
  RoleEnum[RoleEnum["Citi_Cust"] = 261] = "Citi_Cust";
  RoleEnum[RoleEnum["Citi_Cust_Rept"] = 244] = "Citi_Cust_Rept";
  RoleEnum[RoleEnum["Citi_System_Admin"] = 200] = "Citi_System_Admin";
  RoleEnum[RoleEnum["CPA"] = 26] = "CPA";
  RoleEnum[RoleEnum["CSR_Read_Only"] = 230] = "CSR_Read_Only";
  RoleEnum[RoleEnum["Demo_Account_Setup"] = 99] = "Demo_Account_Setup";
  RoleEnum[RoleEnum["DEVELOPER_OPERATIONS"] = 30722] = "DEVELOPER_OPERATIONS";
  RoleEnum[RoleEnum["EASi_Integration_Manager"] = 110] = "EASi_Integration_Manager";
  RoleEnum[RoleEnum["EASi_Mgt"] = 15] = "EASi_Mgt";
  RoleEnum[RoleEnum["EM_TEST_DRIVE"] = 30701] = "EM_TEST_DRIVE";
  RoleEnum[RoleEnum["Employee"] = 2] = "Employee";
  RoleEnum[RoleEnum["ESPP_ACCOUNTING_ADMIN"] = 550794] = "ESPP_ACCOUNTING_ADMIN";
  RoleEnum[RoleEnum["ESPP_ACCOUNTING_ANONYMOUS"] = 550793] = "ESPP_ACCOUNTING_ANONYMOUS";
  RoleEnum[RoleEnum["ESPP_Employee"] = 221] = "ESPP_Employee";
  RoleEnum[RoleEnum["ESPP_INTEGRATOR"] = 30762] = "ESPP_INTEGRATOR";
  RoleEnum[RoleEnum["ESPP_Plan_Admin"] = 23] = "ESPP_Plan_Admin";
  RoleEnum[RoleEnum["ESPP_Plan_Admin_AS"] = 30741] = "ESPP_Plan_Admin_AS";
  RoleEnum[RoleEnum["ESPP_REPORTS_ONLY"] = 550792] = "ESPP_REPORTS_ONLY";
  RoleEnum[RoleEnum["FAS_123_Setup"] = 481] = "FAS_123_Setup";
  RoleEnum[RoleEnum["Group_Administrator"] = 3] = "Group_Administrator";
  RoleEnum[RoleEnum["HR_Admin"] = 321] = "HR_Admin";
  RoleEnum[RoleEnum["HR_with_Exercises"] = 322] = "HR_with_Exercises";
  RoleEnum[RoleEnum["Implementation_Admin"] = 4] = "Implementation_Admin";
  RoleEnum[RoleEnum["Limited_SA"] = 5] = "Limited_SA";
  RoleEnum[RoleEnum["LTEIP_HR_Admin"] = 24] = "LTEIP_HR_Admin";
  RoleEnum[RoleEnum["LTEIP_SA_Admin"] = 25] = "LTEIP_SA_Admin";
  RoleEnum[RoleEnum["Maintenance_And_Reports"] = 301] = "Maintenance_And_Reports";
  RoleEnum[RoleEnum["Modeling"] = 250] = "Modeling";
  RoleEnum[RoleEnum["New_CE_Only"] = 701] = "New_CE_Only";
  RoleEnum[RoleEnum["NewAdvisor"] = 800] = "NewAdvisor";
  RoleEnum[RoleEnum["Orion_Employee"] = 97] = "Orion_Employee";
  RoleEnum[RoleEnum["Payroll"] = 707] = "Payroll";
  RoleEnum[RoleEnum["Price_Update"] = 120] = "Price_Update";
  RoleEnum[RoleEnum["RAI_Employee"] = 708] = "RAI_Employee";
  RoleEnum[RoleEnum["RAI_LTIP"] = 709] = "RAI_LTIP";
  RoleEnum[RoleEnum["REPORT_BUILDER"] = 30721] = "REPORT_BUILDER";
  RoleEnum[RoleEnum["Report_Demo"] = 161] = "Report_Demo";
  RoleEnum[RoleEnum["Reports_And_Transactions"] = 202] = "Reports_And_Transactions";
  RoleEnum[RoleEnum["Reports_Only"] = 201] = "Reports_Only";
  RoleEnum[RoleEnum["RMS_Employee"] = 98] = "RMS_Employee";
  RoleEnum[RoleEnum["SA_FOR_USER_MANAGEMENT"] = 30761] = "SA_FOR_USER_MANAGEMENT";
  RoleEnum[RoleEnum["Section_16_Admin"] = 16] = "Section_16_Admin";
  RoleEnum[RoleEnum["Section_16_Filer"] = 17] = "Section_16_Filer";
  RoleEnum[RoleEnum["Section_16_Setup"] = 18] = "Section_16_Setup";
  RoleEnum[RoleEnum["Security_Admin"] = 9] = "Security_Admin";
  RoleEnum[RoleEnum["Security_Transactions"] = 140] = "Security_Transactions";
  RoleEnum[RoleEnum["Stock_Option_Admin"] = 22] = "Stock_Option_Admin";
  RoleEnum[RoleEnum["System_Administrator"] = 1] = "System_Administrator";
  RoleEnum[RoleEnum["Trader"] = 7] = "Trader";
  RoleEnum[RoleEnum["Transfer_Agent"] = 8] = "Transfer_Agent";
  RoleEnum[RoleEnum["UBS_Manual_Download"] = 96] = "UBS_Manual_Download";
  RoleEnum[RoleEnum["Undefined"] = 0] = "Undefined";
  RoleEnum[RoleEnum["VC"] = 28] = "VC";
  RoleEnum[RoleEnum["ZZZ"] = 121] = "ZZZ";
})(RoleEnum || (RoleEnum = {}));

/***/ }),

/***/ 3593:
/*!*********************************************************************************!*\
  !*** ./src/app/shared/helper/storage/components/user-profile-storage.helper.ts ***!
  \*********************************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   UserProfileStorageHelper: () => (/* binding */ UserProfileStorageHelper)
/* harmony export */ });
/* harmony import */ var _local_storage_helper__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../local-storage.helper */ 9809);

class UserProfileStorageHelper {
  static #_ = this.key = "ngStorage-userProfileLocal";
  static get() {
    return _local_storage_helper__WEBPACK_IMPORTED_MODULE_0__.LocalStorageHelper.get(UserProfileStorageHelper.key);
  }
  static set(value) {
    _local_storage_helper__WEBPACK_IMPORTED_MODULE_0__.LocalStorageHelper.set(UserProfileStorageHelper.key, value);
  }
}

/***/ }),

/***/ 9809:
/*!***************************************************************!*\
  !*** ./src/app/shared/helper/storage/local-storage.helper.ts ***!
  \***************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   LocalStorageHelper: () => (/* binding */ LocalStorageHelper)
/* harmony export */ });
/* harmony import */ var _storage_helper__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./storage.helper */ 9331);

class LocalStorageHelper {
  static get(key) {
    return _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.get(localStorage, key);
  }
  static set(key, value) {
    _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.set(localStorage, key, value);
  }
  static getString(key) {
    return _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.getString(localStorage, key);
  }
  static setString(key, value) {
    _storage_helper__WEBPACK_IMPORTED_MODULE_0__.StorageHelper.setString(localStorage, key, value);
  }
}

/***/ }),

/***/ 8760:
/*!*****************************************************!*\
  !*** ./src/app/shared/pipes/decimal-number.pipe.ts ***!
  \*****************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   DecimalNumberPipe: () => (/* binding */ DecimalNumberPipe)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _service_profile_state_service__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../service/profile-state.service */ 3450);
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/common */ 6575);



class DecimalNumberPipe {
  constructor(profileStateService, decimalPipe) {
    this.profileStateService = profileStateService;
    this.decimalPipe = decimalPipe;
  }
  transform(value) {
    const sharePrecision = this.profileStateService.userProfile?.value?.sharePrecision;
    const maxShare = sharePrecision?.toString() ?? '3';
    return this.decimalPipe.transform(value, `1.0-${maxShare}`);
  }
  static #_ = this.ɵfac = function DecimalNumberPipe_Factory(t) {
    return new (t || DecimalNumberPipe)(_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdirectiveInject"](_service_profile_state_service__WEBPACK_IMPORTED_MODULE_0__.ProfileStateService, 16), _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdirectiveInject"](_angular_common__WEBPACK_IMPORTED_MODULE_2__.DecimalPipe, 16));
  };
  static #_2 = this.ɵpipe = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefinePipe"]({
    name: "decimalNumber",
    type: DecimalNumberPipe,
    pure: true
  });
}

/***/ }),

/***/ 6440:
/*!****************************************************************!*\
  !*** ./src/app/shared/service/http-service/account.service.ts ***!
  \****************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   AccountService: () => (/* binding */ AccountService)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_common_http__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common/http */ 4860);


class AccountService {
  constructor(httpClient) {
    this.httpClient = httpClient;
    this.endpoint = '/account';
  }
  getProfile() {
    return this.httpClient.get(`${this.endpoint}/profile`);
  }
  static #_ = this.ɵfac = function AccountService_Factory(t) {
    return new (t || AccountService)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵinject"](_angular_common_http__WEBPACK_IMPORTED_MODULE_1__.HttpClient));
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjectable"]({
    token: AccountService,
    factory: AccountService.ɵfac,
    providedIn: 'root'
  });
}

/***/ }),

/***/ 8040:
/*!*************************************************************!*\
  !*** ./src/app/shared/service/http-service/plan.service.ts ***!
  \*************************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   PlanService: () => (/* binding */ PlanService)
/* harmony export */ });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _angular_common_http__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common/http */ 4860);


class PlanService {
  constructor(httpClient) {
    this.httpClient = httpClient;
    this.endpoint = '/plan';
  }
  getPlans() {
    return this.httpClient.get(`${this.endpoint}`);
  }
  static #_ = this.ɵfac = function PlanService_Factory(t) {
    return new (t || PlanService)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵinject"](_angular_common_http__WEBPACK_IMPORTED_MODULE_1__.HttpClient));
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjectable"]({
    token: PlanService,
    factory: PlanService.ɵfac,
    providedIn: 'root'
  });
}

/***/ }),

/***/ 3450:
/*!*********************************************************!*\
  !*** ./src/app/shared/service/profile-state.service.ts ***!
  \*********************************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   ProfileStateService: () => (/* binding */ ProfileStateService)
/* harmony export */ });
/* harmony import */ var rxjs__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! rxjs */ 8071);
/* harmony import */ var _helper_storage_components_user_profile_storage_helper__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../helper/storage/components/user-profile-storage.helper */ 3593);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/core */ 1699);
/* harmony import */ var _http_service_account_service__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./http-service/account.service */ 6440);




class ProfileStateService {
  constructor(accountService) {
    this.accountService = accountService;
    this.userProfile = new rxjs__WEBPACK_IMPORTED_MODULE_2__.BehaviorSubject(null);
    this.reload();
  }
  reload(forceReload = false) {
    this.reloadProfile(forceReload);
  }
  reloadProfile(forceReload = false) {
    const cacheProfile = _helper_storage_components_user_profile_storage_helper__WEBPACK_IMPORTED_MODULE_0__.UserProfileStorageHelper.get();
    const reloadRequired = forceReload || !cacheProfile || this.isCacheExpired(new Date(cacheProfile.lastload));
    if (!this.userProfile.value && !reloadRequired) {
      this.userProfile.next(cacheProfile);
      return;
    }
    if (!reloadRequired) return;
    this.accountService.getProfile().subscribe(result => {
      _helper_storage_components_user_profile_storage_helper__WEBPACK_IMPORTED_MODULE_0__.UserProfileStorageHelper.set(result);
      this.userProfile.next(result);
    });
  }
  isCacheExpired(lastLoad) {
    const lastLoadMs = lastLoad.getTime(); // gets time in milliseconds since 1/1/1970
    const nowDate = new Date();
    const nowDateMs = nowDate.getTime();
    return lastLoadMs + 7200000 < nowDateMs;
  }
  static #_ = this.ɵfac = function ProfileStateService_Factory(t) {
    return new (t || ProfileStateService)(_angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵinject"](_http_service_account_service__WEBPACK_IMPORTED_MODULE_1__.AccountService));
  };
  static #_2 = this.ɵprov = /*@__PURE__*/_angular_core__WEBPACK_IMPORTED_MODULE_3__["ɵɵdefineInjectable"]({
    token: ProfileStateService,
    factory: ProfileStateService.ɵfac,
    providedIn: 'root'
  });
}

/***/ })

}]);
//# sourceMappingURL=src_app_modules_angular_dashboard_dashboard_module_ts.js.map