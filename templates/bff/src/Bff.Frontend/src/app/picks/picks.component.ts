import {Component, DestroyRef, effect, inject, input, OnInit, signal, Signal} from '@angular/core';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';
import {KeyValuePipe, TitleCasePipe} from '@angular/common';
import {PickService} from '@services/picks/pick.service';
import {Pick} from '@services/picks/models';
import {Player, players} from '@shared/data/data';
import {PickComponent} from './pick/pick.component';
import {AuthService} from '@services/auth/auth.service';

@Component({
  selector: 'app-picks',
  imports: [
    PickComponent,
    KeyValuePipe,
    TitleCasePipe
  ],
  templateUrl: './picks.component.html',
  styleUrl: './picks.component.scss',
  host: {
    class: 'week'
  }
})
export class PicksComponent implements OnInit {
  id = input.required<number>();
  client = inject(PickService)
  destroyRef = inject(DestroyRef);

  player!: Player;
  players: Player[] = players;
  slots = signal<Map<string, Pick[]>>(new Map<string, Pick[]>);

  ngOnInit(): void {
    this.player = this.players
      .find(x => x.id == this.id())!

    console.log(this.player);
    this.client.getPicks()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => this.slots.set(response),
        error: error => console.error(error),
        complete: () => console.log(this.slots())
      });
  }
}
