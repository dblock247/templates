/**
 * @publicApi
 * @
 */
export interface Team {
  id: string;
  referenceId: number;
  city: string;
  code: string;
  mascot: string;
  logo: string;
  score: number;
}

export interface Pick {
  id: string;
  playerId: number;
  gameId: number;
  selection?: number;
  result?: number,
  points: number;
  home: Team,
  away: Team,
}

export type Picks = Pick[];

export interface WeeklyPicks {
  morning?: Pick;
  afternoon?: Pick;
  evening?: Pick;
  night?: Pick;
}
