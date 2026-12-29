import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'ssn'
})
export class SsnPipe implements PipeTransform {

  transform(value: string | number): string {

    let result = `${value}`
      .replace(/[^0-9.]/g, '');

    if (result.length !== 9) {
      return `${value}`;
    }

    return `${result.slice(0, 3)}-${result.slice(3, 5)}-${result.slice(5, 9)}`;
  }

}
