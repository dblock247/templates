import {Component, input} from '@angular/core';

@Component({
  selector: 'button[appCommandButton]',
  imports: [],
  templateUrl: './command-button.component.html',
  styleUrl: './command-button.component.scss'
})
export class CommandButtonComponent {
  checkEnabled = input.required<boolean>();

}
