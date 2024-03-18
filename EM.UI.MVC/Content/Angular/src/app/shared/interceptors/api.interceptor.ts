import { Injectable } from "@angular/core";
import {
    HttpInterceptor,
    HttpHandler,
    HttpRequest
} from '@angular/common/http';
import { AppConst } from "../consts/app.const";

@Injectable()
export class ApiInterceptor implements HttpInterceptor {

    /* eslint-disable  @typescript-eslint/no-explicit-any */
    intercept(req: HttpRequest<any>, next: HttpHandler) {
        const dupReq = req.clone({ url: AppConst.webApiEndpoint + req.url });
        return next.handle(dupReq);
    }
}