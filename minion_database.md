## Minion Database

**Target: TBD**

| Minion Name    | HP | Passive Effect                                 |          Upgrade | Implemented (Y/N) |
|----------------|----|--------------------------------------------------------------|--|-------------------|
| Bulwark Slime  | 6  | At the start of your turn, gain a Slime Guard.                  | -| Y                 |
| Ravager Slime  | 4  | At the start of your turn, gain a Slime Strike.                 | -| Y                 |
| Red Louse| 6| At the start of your turn, gain a Louse Strike.| 6 -> 8 HP| Y|
| Cultist| 8| At the start of your turn, gain 1 Ritual.| 8 -> 10 HP| N|
| Jaw Worm| 10| At the start of your turn, gain a Thrash.| 10 -> 13 HP| N |
| Shield Gremlin| 8 | At the start of your turn, gain 5 Block.| 8 -> 10 HP | N|
| Illusion| 1| Whenever an enemy is attacked, Illusion attacks it again for 50% of the damage dealt. Disappears after 2 turns.| 50 -> 75% damage. | N|

### Minion Mechanics

| Mechanic       | Description                                                        |
|----------------|--------------------------------------------------------------------|
| Summoning      | Summon a minion onto the battlefield.                              |
| Passive Effect | An effect that activates automatically under specified conditions. |
| Sacrifice      | Remove a minion to activate its sacrifice effect.                  |
| Minion Death   | A minion reaching 0 HP and being removed from the battlefield.     |
| Minion Limit   | TBD                                                                |

### Minion Implementation

| Feature                  | Implemented (Y/N) |
|--------------------------|-------------------|
| Summoning system         | Y                 |
| Minion battlefield slots | N                 |
| Minion HP system         | Y                 |
| Passive effects          | Y                 |
| Sacrifice system         | Y                 |
| Minion death handling    | Y                 |
