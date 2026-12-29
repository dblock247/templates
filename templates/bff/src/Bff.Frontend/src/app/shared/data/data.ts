export interface Player {
  id: number,
  firstName: string,
  lastName: string,
}

export interface Team {
  id: number,
  city: string,
  mascot: string
  code: string
}

export interface Game {
  id: number,
  home: Team,
  away: Team,
}

export const players: Player[] = [
  {
    id: 1,
    firstName: "Londre",
    lastName: "Blocker",
  }
]

export const games = new Map<string, Game[]>([
  ["morning", []],
  ["afternoon", [
    {
      id: 2,
      home: {
        id : 3,
        city: 'Washington',
        code: "WSH",
        mascot: 'Commanders'

      },
      away: {
        id : 4,
        city: 'Dallas',
        code: "DAL",
        mascot: 'Cowboys'
      },
    },
    {
      id: 3,
      home: {
        id : 3,
        city: 'Washington',
        code: "WSH",
        mascot: 'Commanders'

      },
      away: {
        id : 4,
        city: 'Dallas',
        code: "DAL",
        mascot: 'Cowboys'
      },
    },
    {
      id: 4,
      home: {
        id : 3,
        city: 'Washington',
        code: "WSH",
        mascot: 'Commanders'

      },
      away: {
        id : 4,
        city: 'Dallas',
        code: "DAL",
        mascot: 'Cowboys'
      },
    }
  ]],
  ["evening", []],
  ["night", [
   {
      id: 1,
      home: {
        id : 1,
        city: 'Philadelphia',
        code: "PHI",
        mascot: 'Eagles'

      },
      away: {
        id : 2,
        city: 'New York',
        code: "NYG",
        mascot: 'Giants'
      },
    }
  ]],
])
