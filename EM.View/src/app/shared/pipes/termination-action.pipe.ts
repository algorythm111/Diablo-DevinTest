import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'terminationActionLabel'
})
export class TerminationActionLabelPipe implements PipeTransform {
  private static readonly labels: { [key: string]: string } = {
    'A': 'Accelerate Options and Awards',
    'F': 'Cancel Unvested',
    'C': 'Cancel Unvested and Vested Unreleased (as of Effective Date)',
    'V': 'Do Nothing',
    '7': 'Prorate Unvested and Cancel Balance'
  };

  transform(value: string | null | undefined): string {
    if (!value) {
      return '';
    }
    return TerminationActionLabelPipe.labels[value] || value;
  }
}