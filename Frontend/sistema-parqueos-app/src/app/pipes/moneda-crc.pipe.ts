import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'monedaCrc',
  standalone: true
})
export class MonedaCrcPipe implements PipeTransform {
  transform(valor: number | null | undefined): string {
    if (valor === null || valor === undefined) {
      return '₡ 0.00';
    }
    return '₡ ' + valor.toLocaleString('es-CR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }
}
