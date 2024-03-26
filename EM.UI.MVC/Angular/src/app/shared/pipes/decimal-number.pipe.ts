import { Pipe, PipeTransform } from '@angular/core';
import { ProfileStateService } from '../service/profile-state.service';
import { DecimalPipe } from '@angular/common';

@Pipe({
  name: 'decimalNumber'
})
export class DecimalNumberPipe implements PipeTransform {

  constructor(
    private profileStateService: ProfileStateService,
    private decimalPipe: DecimalPipe
  ) { }

  public transform(value: number): string | null {
    const sharePrecision = this.profileStateService.userProfile?.value?.sharePrecision;
    const maxShare = sharePrecision?.toString() ?? '3';
    return this.decimalPipe.transform(value, `1.0-${maxShare}`);
  }

}
