import { Injectable } from "@angular/core";
import {
    HttpInterceptor,
    HttpHandler,
    HttpRequest
} from '@angular/common/http';
import { AppConst } from "../consts/app.const";

@Injectable()
export class ApiInterceptor implements HttpInterceptor {

    constructor() { }

    intercept(req: HttpRequest<any>, next: HttpHandler) {
        console.log('ApiInterceptor');

        const dupReq = req.clone({ url: AppConst.webApiEndpoint });
        return next.handle(dupReq);
    }
}