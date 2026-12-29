import {Component, computed, effect, input, OnInit, signal} from '@angular/core';
import {NgOptimizedImage} from '@angular/common';
// import {Pick} from 'src/app/shared/services/picks/models';
import {Pick} from '../../shared/services/picks/models';

@Component({
  selector: 'app-pick',
  imports: [
    NgOptimizedImage
  ],
  templateUrl: './pick.component.html',
  styleUrl: './pick.component.scss',
  host: {
    class: 'game',
  }
})
export class PickComponent implements OnInit {
  id = input<number | null>(null);
  pick = input.required<Pick>();
  selection = signal<number | undefined>(undefined);

  ngOnInit(): void {

  }

  onSelected(selection: number): void {
    this.selection() !== selection
      ? this.selection.set(selection)
      : this.selection.set(-1)

    this.pick().selection = this.selection();
  }
}
