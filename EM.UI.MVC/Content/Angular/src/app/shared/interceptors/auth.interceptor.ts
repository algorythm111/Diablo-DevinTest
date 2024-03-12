import { Injectable } from "@angular/core";
import {
    HttpEvent,
    HttpInterceptor,
    HttpHandler,
    HttpRequest,
    HttpResponse,
  } from '@angular/common/http';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

    constructor() { }

    intercept(req: HttpRequest<any>, next: HttpHandler) {
        console.log('AuthInterceptor');
        // // Get the auth token from the service.
        // const authToken = this.auth.getAuthorizationToken();

        // // Clone the request and replace the original headers with
        // // cloned headers, updated with the authorization.
        // const authReq = req.clone({
        //     headers: req.headers.set('Authorization', authToken)
        // });

        // send cloned request with header to the next handler.
        return next.handle(req);
    }
}