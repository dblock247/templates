import {Component, input, OnInit} from '@angular/core';
import {Game, games, Player, players} from '@data/data';

@Component({
  selector: 'app-week',
  imports: [],
  templateUrl: './week.component.html',
  styleUrl: './week.component.scss',
  host: {
    class: 'week'
  }
})
export class WeekComponent implements OnInit {
  id = input.required<number>();

  player!: Player;
  players: Player[] = players;
  games: Map<string, Game[]> = games;

  ngOnInit() {

  }
}
