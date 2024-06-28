import { DefaultUrlSerializer, UrlTree } from '@angular/router';

import { RouterConst } from "../consts/router.const";

export class LowerCaseUrlSerializer extends DefaultUrlSerializer {
    /* matches the URL segment /EM/ /Em/ and /eM/ */
    private readonly _emUrlRouteSegmentRegex = /\/(EM|eM|Em)\//;

    override parse(url: string): UrlTree {
      return super.parse(url.replace(this._emUrlRouteSegmentRegex, `/${RouterConst.Portal}/`));
    }
}
