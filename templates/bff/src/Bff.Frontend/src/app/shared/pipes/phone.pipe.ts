import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'phone'
})
export class PhonePipe implements PipeTransform {

  transform(value: string | number): string {

    let result = `${value}`
      .replace(/[^0-9.]/g, '');

    if (result.length !== 10) {
      return `${value}`;
    }

    return `(${result.slice(0, 3)}) ${result.slice(3, 6)}-${result.slice(6, 10)}`;
  }

}
