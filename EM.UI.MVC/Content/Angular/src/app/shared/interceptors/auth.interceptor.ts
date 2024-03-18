import { Injectable } from "@angular/core";
import {
    HttpInterceptor,
    HttpHandler,
    HttpRequest,
} from '@angular/common/http';
import { TokenStorageService } from "../service/token-storage.service";

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

    constructor(private tokenStorageService: TokenStorageService) { }

    /* eslint-disable  @typescript-eslint/no-explicit-any */
    intercept(req: HttpRequest<any>, next: HttpHandler) {
        const authToken = this.tokenStorageService.get();

        const authReq = req.clone({
            headers: req.headers.set('Authorization', "Bearer " + authToken)
        });

        // send cloned request with header to the next handler.
        return next.handle(authReq);
    }
}