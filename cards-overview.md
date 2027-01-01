# The Chosen One — Card Database

TODO: Make every implemented class sealed.

**Target: 96 cards**

Progress: 4 / 96

## Basic Cards (3)

| Name    | Cost | Type   | Rarity | Target    | Description                                 | Upgraded | Implemented (Y/N) |
|---------|------|--------|--------|-----------|---------------------------------------------|----------|-------------------|
| Defend  | 1    | Skill  | Basic  | Self      | Gain 5 Block.                               | 5 -> 8.  | Y                 |
| Strike  | 1    | Attack | Basic  | Any enemy | Deal 6 damage.                              | 6 -> 9.  | Y                 |
| Harvest | 2    | Attack | Basic  | Any enemy | Deal 8 damage. If this kills gain 3 Ritual. | 8 -> 11. | Y                 |

## Ancient Cards (2)

| Name          | Cost | Type  | Rarity  | Target | Description                                                                       | Upgraded      | Implemented (Y/N) |
|---------------|------|-------|---------|--------|-----------------------------------------------------------------------------------|---------------|-------------------|
| Transcendence | 2    | Skill | Ancient | Self   | Deal 10 damage to yourself. Transform into Awakened. Exhaust.                     | 10 -> 5.      | Y                 |
| Recognition   | 3    | Skill | Ancient | Self   | Heal 1 HP for every 5 HP lost. Gain 10 Plating. Gain 2 Ritual. Ethereal. Exhaust. | 1 HP -> 2 HP. | Y                 |

## Common Cards (20)

*Target distribution: 14 Ritual / 5 Minion / 1 Awakened*

| Name                   | Cost | Type              | Rarity | Target    | Description                                                                        | Upgraded                         | Implemented (Y/N) |
|------------------------|------|-------------------|--------|-----------|------------------------------------------------------------------------------------|----------------------------------|-------------------|
| Sacrifial Dagger       | 1    | Attack - Ritual   | Common | Any enemy | Deal 4 damage. Apply 2 Bleeding.                                                   | 4 -> 7.                          | Y                 |
| Secrecy                | 1    | Skill - Ritual    | Common | Self      | Gain 7 Block. Add Retain to a random card in Hand.                                 | 7 -> 10.                         | Y                 |
| Fortification          | 2    | Skill - Ritual    | Common | Self      | Gain 6 Block. Gain 2 additional Block for every 2 Ritual you have.                 | 6 -> 8.                          | Y                 |
| Blood Pact             | 2    | Attack - Ritual   | Common | Any enemy | Deal 5 damage. Deal 2 additional damage for every 2 Ritual you have.               | 5 -> 7.                          | Y                 |
| Bloodshed              | 2    | Attack - Ritual   | Common | Any enemy | Deal 7 damage twice.                                                               | 7 -> 9.                          | Y                 |
| Impalement             | 1    | Attack - Ritual   | Common | Any enemy | Deal 8 damage. If you have at least 4 Ritual, apply 2 Bleeding.                    | 8 -> 11.                         | Y                 |
| Sacrificial Strike     | 1    | Attack - Ritual   | Common | Any enemy | If you have Ritual, lose 1 Ritual. Otherwise, lose 3 HP. Deal 8 damage.            | 8 -> 11.                         | Y                 |
| Execution              | 2    | Attack - Ritual   | Common | Any enemy | Deal 10 damage. If the enemy has Bleeding, deal 10 additional damage.              | 10 -> 13.                        | Y                 |
| Forbidden Power        | 1    | Attack - Ritual   | Common | Any enemy | Deal 6 damage. Gain 1 Ritual if this kills the enemy.                              | 6 -> 9.                          | Y                 |
| Devotion               | 1    | Skill - Ritual    | Common | Self      | Gain 1 Ritual. If you have 3 or more Ritual, gain 5 Block.                         | 1 Ritual -> 2.                   | Y                 |
| Inscription            | 1    | Skill - Ritual    | Common | Self      | Gain 2 Ritual. Exhaust.                                                            | 2 -> 3.                          | Y                 |
| Blood Infusion         | 1    | Power - Ritual    | Common | Self      | The first time each turn you lose HP, gain 1 Ritual.                               | 1 Ritual -> 2.                   | Y                 |
| Blood Offering         | 2    | Power - Ritual    | Common | Self      | Whenever you sacrifice a Minion, gain 1 Ritual.                                    | 1 Ritual -> 2.                   | Y                 |
| Bloodlust              | 1    | Power - Ritual    | Common | Self      | Whenever you kill an enemy, gain 1 Ritual.                                         | 1 Ritual -> 2.                   | Y                 |
| Bulwark Slime          | 2    | Skill - Minion    | Common | Self      | Summon 1 Bulwark Slime.                                                            | Cost 2 -> 1.                     | Y                 |
| Ravager Slime          | 2    | Skill - Minion    | Common | Self      | Summon 1 Ravager Slime.                                                            | Cost 2 -> 1.                     | Y                 |
| Coordinated Assault    | 1    | Attack - Minion   | Common | Any enemy | Deal 6 damage. Your minions each deal 2 damage to the same enemy.                  | 6 -> 9.                          | Y                 |
| Savage Command         | 1    | Attack - Minion   | Common | Any enemy | Deal 8 damage. If you have a Minion, deal 5 additional damage.                     | 8 -> 11.                         | Y                 |
| Sacrificial Detonation | 1    | Skill - Minion    | Common | Any ally  | Sacrifice a Minion. Deal damage to a random enemy equal to 3 times its current HP. | 3 -> 5.                          | Y                 |
| Unbound                | 1    | Attack - Awakened | Common | Any enemy | Calm: Deal 5 damage. Gain 4 Block. Awakened: Deal 9 damage.                        | Calm: 5 -> 7. Awakened: 9 -> 11. | Y                 |

## Uncommon Cards (44)

*Target distribution: 14 Ritual / 20 Minion / 10 Awakened*

| Name             | Cost | Type           | Rarity   | Target    | Description                                                                                                                                      | Upgraded                                          | Implemented (Y/N) |
|------------------|------|----------------|----------|-----------|--------------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------------------|-------------------|
| Stitch Up        | 2    | Skill - Ritual | Uncommon | Self      | Heal 5 HP.                                                                                                                  | 5 -> 7.                                           | Y                 |
| Drain            | 2    | Skill - Ritual | Uncommon | Any enemy | Apply 2 Weak. Gain 2 Strength. Exhaust.                                                                                                          | 3 Weak, 3 Strength.                               | Y                 |
| Invocation       | 2    | Skill - Ritual | Uncommon | Self      | Immediately trigger your Ritual. Then remove all your Ritual. Exhaust.                                                                           | Trigger Ritual twice.                             | Y                 |
| Eternal Devotion | 2    | Power - Ritual | Uncommon | Self      | At the start of your turn gain 2 Ritual.                                                                                                         | 2 -> 3 Ritual.                                    | Y                 |
| Blood Frenzy                 | 1     | Attack - Ritual       | Uncommon | Any enemy          | Deal 2 damage. Increase this card's damage by {CurrentDamage} this combat. Reset damage to 2 when not used.                                      | 2 -> 4.                                           | Y                 |
| Sacrificial Blood                 | 2     | SKill - Ritual       | Uncommon | Any enemy           | Remove all Bleeding from an enemy. Gain Ritual equal to the amount of Bleeding removed.                                                          | 2 -> 1 energy.                                    | Y                 |
| Bloodthirsty                 | 1     | Power - Ritual       | Uncommon | Self          | Whenever you attack an enemy, apply 1 Bleeding.                                                                                                  | 1 -> 2 Bleeding.                                  | Y                 |
| Blood Cataclysm                 | 3      | Attack - Ritual       | Uncommon | All enemies           | Deal 30 damage to ALL enemies with Bleeding.                                                                                                     | 30 -> 40.                                         | Y                 |
| Open Wound                 | 1      | Attack - Ritual       | Uncommon | Any enemy          | Deal 6 damage. Apply 2 Bleeding.                                                                                                                 | 2 -> 3 Bleeding.                                  | Y                 |
| Sanguine Weapon                 | 1      | Attack - Ritual       | Uncommon | Any enemy           | Deal 8 damage. If the enemy has Bleeding, deal 8 additional damage.                                                                              | 8 -> 10 damage (both attacks).                    | Y                 |
| Bloodied Mantle                 | 1      | Skill - Ritual       | Uncommon | All enemies           | Gain 9 Block. Apply 1 Bleeding to ALL enemies.                                                                                                   | 9 -> 12 Block.                                    | Y                 |
| Blood Surge                 | 1      | Skill - Ritual       | Uncommon | Self          | Lose 4 HP. Gain 2 Energy. Exhaust.                                                                                                               | 2 -> 3 Energy.                                    | Y                 |
| Bloodguard                 | 1      | Skill - Ritual       | Uncommon | Self           | Gain 6 Block. Gain 3 additional Block for each Ritual.                                                                                           | 6 -> 8 Block.                                     | Y                 |
| Ritual Ward                 | 2      | Power - Ritual       | Uncommon | Self          | Whenever you gain Ritual, gain 3 Block.                                                                                                          | 3 -> 4 Ritual.                                    | Y                 |
| Red Louse                 | 2     | Skill - Minion       | Uncommon | Self          | Summon Red Louse.                                                                                                                                | Louse Strike applies 1 Bleeding.                  | Y                 |
| Cultist                 | 2     | Skill - Minion       | Uncommon | Self          | Summon Cultist.                                                                                                                                  | Gain 1 Ritual.                                    | Y                 |
| Jaw Worm                 | 2     | Skill - Minion       | Uncommon | Self          | Summon Jaw Worm.                                                                                                                                 | Gnash gains 2 additional Block.                  | Y                 |
| Shield Gremlin                 | 2     | Skill - Minion       | Uncommon | Self          | Summon Shield Gremlin.                                                                                                                           | Gain 5 Block.                                     | Y                 |
| Thick Hide                 | 2     | Power - Minion       | Uncommon | Self           | Whenever a Minion takes damage, reduce the damage by 1.                                                                                          | 1 -> 2.                                           | Y                 |
| Mend                 | 1      | Skill - Minion       | Uncommon | Self           | Heal all yours Minions for 4 HP.                                                                                                                 | 4 -> 6.                                           | Y                 |
| Reinforce                 | 1     | Skill - Minion       | Uncommon | Any ally          | Increase a Minion's max HP by 4 and heal it for 4 HP.                                                                                            | 4 -> 6.                                           | Y                 |
| Battle Formation                 | 2      | Skill - Minion       | Uncommon | Self           | All your Minions gain 5 Block.                                                                                                                   | 5 -> 8.                                           | Y                 |
| Bulwark Formation                 | 2     | Power - Minion       | Uncommon | Self          | Every 2 turns, summon a Bulwark Slime.                                                                                                           | 2 -> 1 energy cost.                               | Y                 |
| Protective Instinct                 | 1     | Attack - Minion       | Uncommon | Any enemy           | Deal 6 damage. Your Minion with the lowest HP gains 5 Block.                                                                                     | 6 -> 9 damage.                                    | Y                 |
| Expendable                 | 1     | Skill - Minion       | Uncommon | Any ally           | Sacrifice a Minion, gain 2 Energy.                                                                                                               | 2 -> 3 energy.                                    | Y                 |
| Soul Extraction                 | 1     | Skill - Minion       | Uncommon | Any ally          | Sacrifice a Minion, draw 2 Cards.                                                                                                                | 2 -> 3 cards.                                     | Y                 |
| Final Stand                 | 1     | Skill - Minion       | Uncommon | Any ally           | Sacrifice a Minion, gain Block equal to 3 times its max HP.                                                                                      | 3 -> 4 times                                      | Y                 |
| Ultimate Sacrifice                 | 2     | Skill - Minion       | Uncommon | Any ally          | Sacrifice a Minion, deal 15 damage to 3 random enemies.                                                                                          | 15 -> 17 damage.                                  | Y                 |
| Illusion                 | 1      | Skill - Minion       | Uncommon | Self          | Summon an illusion of yourself. Exhaust.                                                                                                         | 50 -> 75% damage.                                 | Y                 |
| Predator's instinct                 | 1     | Power - Minion       | Uncommon | Self          | Whenever one of your Minions attacks an enemy, apply 1 Bleeding.                                                                                 | 1 -> 2 Bleeding.                                  | Y                 |
| Commanding Presence                 | 2     | Power - Minion       | Uncommon | Self           | Whenever you play an Attack card, your Minions deal 2 damage to the targeted enemy.                                                              | 2 -> 3 damage.                                    | Y                 |
| Unleash the Pack                 | 2     | Attack - Minion       | Uncommon | Any enemy          | All your Minions attack the chosen enemy for 4 damage.                                                                                           | 4 -> 6 damage.                                    | Y                 |
| Louseling                  | 1      | Attack - Minion       | Uncommon | Any enemy          | Deal 2 damage. Attach a Louseling to the enemy. Exhaust.                                                                                         | Louseling starts at 3 damage.                     | Y                 |
| Death Howl                 | 1     | Power - Minion       | Uncommon | Self          | Whenever one of your Minions dies, your other Minions each attack a random enemy for 3 damage.                                                   | 3 -> 4 damage.                                    | Y                 |
| Coordinated Hunt                 | 1      | Attack - Minion       | Uncommon | Any enemy           | Deal 7 damage. Your minion with the highest HP attacks the target, dealing addition damage equal to half its maximum HP.                         | 7 -> 10 damage.                                   | Y                 |
| Blood Ascension                 | 2      | Skill - Awakened     | Uncommon | Self          | Calm: If you have at least 5 Ritual, transform into Awakened. Exhaust. Awakened: Gain 2 Strength. Exhaust.                                       | 5 -> 3 Ritual. 2 -> 3 Strength.                   | Y                 |
| Obliterate                 | 2     | Attack - Awakened     | Uncommon | Any enemy           | Calm: Deal 12 damage. Awakened: Deal 22 damage.                                                                                                  | Calm: 12 -> 15 damage. Awakened: 22 -> 27 damage. | Y                 |
| Bloodless Fury                 | 1      | Attack - Awakened     | Uncommon | Any enemy          | Calm: Deal 8 damage. Awakened: Deal 12 damage. If this kills an enemy, gain 1 Energy.                                                            | Calm: 8 -> 10 damage. Awakened: 12 -> 15 damage.  | Y                 |
| Cataclysmic Force                 | 3      | Attack - Awakened     | Uncommon | All enemies           | Calm: Deal 18 damage to ALL enemies. Awakened: Deal 30 damage to ALL enemies.                                                                    | Calm: 18 -> 22 damage. Awakened: 30 -> 36 damage. | Y                 |
| Unrelenting Assault                 | 2      | Power - Awakened     | Uncommon | Self           | Calm: Whenever you play an Attack, deal 2 damage to a random enemy. Awakened: Whenever you play an Attack, deal 4 damage to a random enemy.      | Calm: 2 -> 3 damage. Awakened: 4 -> 5 damage.     | Y                 |
| Unbridled Fury                 | 2      | Power - Awakened     | Uncommon | Self           | Calm: The first Attack you play each turn deals 3 additional damage. Awakened: The first Attack you play each turn deals an additional 7 damage. | Calm: 3 -> 5 damage. Awakened: 7 -> 10 damage.    | Y                 |
| Ruinous Presence                 | 2      | Power - Awakened     | Uncommon | Self           | Calm: At the start of your turn, deal 3 damage to ALL enemies. Awakened: At the start of your turn, deal 6 damage to ALL enemies.                | Calm: 3 -> 4 damage. Awakened: 6 -> 8 damage.     | Y                 |
| Ravaging Blow                 | 1      | Attack - Awakened     | Uncommon | Any enemy           | Calm: Deal 7 damage. Awakened: Deal 7 damage 3 times.                                                                                            | Calm: 7 -> 9 damage. Awakened 7 -> 9 damage.      | Y                 |
| Unyielding Form                 | 2      | Power - Awakened     | Uncommon | Self           | Calm: Whenever you gain Block, gain 2 additional Block. Awakened: Whenever you deal damage, gain 2 Block.                                        | Calm: 2 -> 4 Block. Awakened: 2 -> 3 Block.       | Y                 |
| Burning Resolve                 | 1      | Skill - Awakened     | Uncommon | Self           | Calm: Gain 8 Block. If you have at least 3 Ritual, draw 1 card. Awakened: Gain 2 Energy. Exhaust.                                                | Calm: 8 -> 11 Block. Awakened: 2 -> 3 Energy.     | Y                 |

## Rare Cards (27)

*Target distribution: 12 Ritual / 12 Minion / 3 Awakened*

| Name     | Cost | Type            | Rarity | Target    | Description                                                                                  | Upgraded            | Implemented (Y/N) |
|----------|------|-----------------|--------|-----------|----------------------------------------------------------------------------------------------|---------------------|-------------------|
| Amputate | 3    | Attack - Ritual | Rare   | Any enemy | Deals 12 damage. Applies 5 bleeding. Gain 2 Ritual. Ethereal.                                | 5 -> 7, 2 -> 4.     | N                 |
| Amplify  | 2    | Skill - Ritual  | Rare   | Self      | Double your Ritual. Exhaust.                                                                 | Triple your Ritual. | N                 |
| Undying Legion         | 3     | Power - Minion        | Rare   | Self           | Whenever a Minion dies, resummon it with 1 HP.                                               | Minion gains 1 Intangible.                    | N                 |
| Soul Harvest         | 3     | Skill - Minion        | Rare   | Self          | Sacrifice ALL Minions. Gain 1 Energy and draw 1 Card for each sacrificed Minion.             | 1 -> 2 Cards.                    | N                 |
| Immolation         | 2      | Power - Minion        | Rare   | Self           | Whenever you Sacrifice a Minion, gain 5 Block and 1 Strength.                                | 5 -> 8 Block.                    | N                 |
| Gargoyle         | 3     | Skill - Minion        | Rare   | Self          | Summon Gargoyle.                                                                                             | 15 -> 20 HP.      | N                 |
| Slime Boss          | 3    | Skill - Minion    | Rare   | Self        | Summon Slime Boss.                                                                  | 16 -> 20 HP.                                      | N                 |
| True awakening         | 3      | Skill - Awakened      | Rare   | Self           | Calm: Transform into Awakened. Gain 1 Energy. Exhaust. Awakened: Summon 1 Cultist. Exhaust. | 1 -> 2 Energy. 1 -> 2 summons.                    | N                 |
| Duality             | 3    | Power - Awakened  | Rare   | Self        | Calm: The first Skill you play each turn is played an additional time. Awakened: The first Attack you play each turn is played an additional time. | Cost 3 -> 2.                                      | N                 |
| Godslayer           | 3    | Attack - Awakened | Rare   | Any enemy   | Calm: Deal 20 damage. Gain 2 Ritual. Awakened: Deal 9 damage 4 times.               | Calm: 20 -> 26 damage. Awakened: 9 -> 12 damage.  | N                 |
| Waning Moon         | 2    | Power - Ritual    | Rare   | Self        | Whenever you lose Ritual, deal 4 damage to ALL enemies for each Ritual lost.        | 4 -> 6.                                           | N                 |
| Endless Rite        | 3    | Power - Ritual    | Rare   | Self        | Your Ritual triggers an additional time each turn. Ethereal.                        | Remove Ethereal.                                  | N                 |
| Hemorrhage          | 1    | Power - Ritual    | Rare   | Self        | Whenever an enemy with Bleeding dies, apply its Bleeding to ALL other enemies.      | Innate.                                           | N                 |
| Exsanguinate        | 2    | Skill - Ritual    | Rare   | Any enemy   | Double an enemy's Bleeding. Exhaust.                                                | Cost 2 -> 1.                                      | N                 |
| Final Rite          | 2    | Attack - Ritual   | Rare   | Any enemy   | Deal 10 damage. Deal 6 additional damage for each Ritual. Lose all Ritual.          | 6 -> 8.                                           | N                 |
| Forbidden Scripture | 1    | Skill - Ritual    | Rare   | Self        | Lose up to 3 Ritual. For each Ritual lost, draw 1 card and gain 1 Energy. Exhaust.  | 3 -> 4 Ritual.                                    | N                 |
| Scarification       | 0    | Skill - Ritual    | Rare   | Self        | Lose 6 HP. Gain 4 Ritual. Exhaust.                                                  | 4 -> 6 Ritual.                                    | N                 |
| Crimson Aegis       | 2    | Skill - Ritual    | Rare   | Self        | Gain Block equal to twice your Strength. Exhaust.                                   | Cost 2 -> 1.                                      | N                 |
| Frenzied Rite       | 2    | Attack - Ritual   | Rare   | Any enemy   | Deal 2 damage 5 times.                                                              | 5 -> 7 times.                                     | N                 |
| Sanguine Feast      | 2    | Attack - Ritual   | Rare   | Any enemy   | Deal 10 damage. Heal 2 HP for each Bleeding on the enemy, up to 10 HP. Exhaust.     | 10 -> 14 damage.                                  | N                 |
| Reptomancer         | 3    | Skill - Minion    | Rare   | Self        | Summon Reptomancer.                                                                 | 12 -> 16 HP.                                      | N                 |
| Fungi Beast         | 1    | Skill - Minion    | Rare   | Self        | Summon Fungi Beast.                                                                 | 2 -> 3 Vulnerable.                                | N                 |
| Mass Spawning       | X    | Skill - Minion    | Rare   | Self        | Summon X random Slimes (Bulwark Slime or Ravager Slime). Exhaust.                   | X -> X+1.                                         | N                 |
| Mitosis             | 2    | Skill - Minion    | Rare   | Any ally    | Summon a copy of a Minion with its current HP. Exhaust.                             | Cost 2 -> 1.                                      | N                 |
| Call of the Horde   | 2    | Power - Minion    | Rare   | Self        | Whenever you summon a Minion, draw 1 card.                                          | Cost 2 -> 1.                                      | N                 |
| Shared Fervor       | 3    | Power - Minion    | Rare   | Self        | Your Minions' attacks gain your Strength.                                           | Cost 3 -> 2.                                      | N                 |
| Trample             | 2    | Attack - Minion   | Rare   | All enemies | Deal 5 damage to ALL enemies for each Minion you have.                              | 5 -> 7.                                           | N                 |

## Token Cards

| Name         | Cost | Type   | Rarity | Target    | Description    | Upgraded | Implemented (Y/N) |
|--------------|------|--------|--------|-----------|-------------------------|----------|-------------------|
| Slime Guard  | 0    | Skill  | Token  | Self      | Gain 2 Block. Exhaust.  | 2 -> 4.  | Y                 |
| Slime Strike | 0    | Attack | Token  | Any enemy | Deal 2 damage. Exhaust. | 2 -> 4.  | Y                 |
| Louse Strike| 0| Attack| Token| Any enemy| Deal 4 damage. Exhaust.| Apply 1 Bleeding.| Y|
| Gnash| 0| Attack| Token| Any enemy| Deal 4 damage. Gain 3 Block. Exhaust. | 3 -> 5 Block.| Y|

## Card Distribution Overview

| Rarity    | Ritual | Minion | Awakened |  Total |
|-----------|-------:|-------:|---------:|-------:|
| Basic     |      — |      — |        — |      3 |
| Ancient   |      — |      — |        — |      2 |
| Common    |     14 |      5 |        1 |     20 |
| Uncommon  |     14 |     20 |       10 |     44 |
| Rare      |      2 |      5 |       20 |     27 |
| **Total** | **30** | **30** |   **31** | **96** |

## Additional Character Content

### Relics (9)

| # | Relic Name       | Description                                                                 | Implemented (Y/N) |
|---|------------------|-----------------------------------------------------------------------------|-------------------|
| 1 | Shattering Aura  | Ritual now decays by 1 at the end of the turn. Before combat gain 3 Ritual. | Y                 |
| 2 | Enlightened Aura | Ritual now longer decays for you. Before combat gain 3 Ritual.              | Y                 |
| 3 |                  |                                                                             | N                 |
| 4 |                  |                                                                             | N                 |
| 5 |                  |                                                                             | N                 |
| 6 |                  |                                                                             | N                 |
| 7 |                  |                                                                             | N                 |
| 8 |                  |                                                                             | N                 |
| 9 |                  |                                                                             | N                 |

### Custom Potions (3)

| # | Potion Name | Description | Implemented (Y/N) |
|---|-------------|-------------|-------------------|
| 1 |             |             | N                 |
| 2 |             |             | N                 |
| 3 |             |             | N                 |

### Custom Powers
| # | Name     | Description                                                                               | Implemented (Y/N) |
|---|----------|-------------------------------------------------------------------------------------------|-------------------|
| 1 | Bleeding | Deals X damage, where X is stack amount * 5. Weakens the enemy for Y%, where Y is amount. | Y                 |
| 2| Louseling | Deals damage equal to the amount applied. Double the amount at the end of the turn.| Y|
