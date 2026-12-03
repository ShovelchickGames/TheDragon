# AppData

The files here define the game. The code in the rest of `src/` is the engine that reads them.

The folder is copied beside the executable on every build. Publishing zips it into `AppData.pak` beside the executable, shrinking the images `Game/Pak.json` names, and the game unpacks that the first time it runs; later runs leave the folder as it is. Delete the whole folder to get the packed files back, or an updated game's data. A missing or misspelled setting stops the game with an error box that names the file, and the line where it can.

| File or folder | What it defines |
| --- | --- |
| `Actor/` | Heroes, villains and other named characters, one folder each. `Abbazagorath` is the player and holds a Red deck made from `Set/AlphaOne.json`. `Mordenhalden` holds a Blue deck but is not in a match now. `SirRoderick` holds a White deck but is not in a match yet. `Tamora` is a rogue with no deck yet. |
| `Boss/`, and the other folders in `Actor/` | Dormant: kept for later and not read by the game. |
| `Mob/` | Mobs, one folder each with a data file, portrait and front view. Those listed in `Match.json` (the Zombies, Rats and Bats, in that order) are fought. The Hags, Kobolds, Ogres, Skeletons, Skeleton Warriors, Blue, Green, Purple, Red and Rainbow Slimes and the Spiders have decks but are not listed. The rest are dormant: their decks are empty and they have no `behavior`, so give them both before listing one. |
| `Game/Flow.json` | The order of the screens: `StudioIntro`, `DungineIntro`, `Title` and `Board`. Intros and the title can be left out or reordered. `Board` must come last, since nothing leads on from it. |
| `Game/Game.json` | Window title; the fixed size of the window for the intros and title screen (`startWindow...`); the size it takes when play begins (`window...`), and the smallest it can then be resized to. Resizing keeps the ratio of `windowWidth` to `windowHeight`, and the window never gets larger than the desktop (without its menu bar or task bar); a desktop smaller than the smallest size wins over it. |
| `Card/Frames.json` | The coloured card frames: the frame image for each colour, and where the name, cost, type line, rules text and attack and defense go on it (on a 250×350 frame), their sizes, and the colours of the words. |
| `Card/Frames/<Colour>.png` | One frame image for each of Purple, Red, White, Blue, Green and Colorless, 1000×1400. `Source/<Colour>.svg` holds the drawing each came from; render it again to change a frame. |
| `Rules/Rules.json` | The numbers and choices that make up the card battle rules. |
| `Game/Pak.json` | Which files publishing leaves out of `AppData.pak` (`exclude`: the front and side views, which the game does not use yet), and which images it shrinks, and to what size. The files here stay as they are. Left out of the pack. |
| `Match.json` | The player's side and the opponents in the order they are fought, with each side's portrait, cards and deck, and under `campaign` what follows each battle. |
| `Effects/<Name>/` | Spell animations use `<Name>.json` for timing and visuals. Fireball uses sprites generated from `Fireball/FireballArt.json` by `tools/make-effect-art.ps1`. Zap and Lightning Bolt use electrical arcs drawn by the game. |
| `Set/` | Sets of cards, one file each. Each has a set `name` and a four-character set `code` (capital letters or digits), then its `cards`. `TheRogue.json` is "The Rogue", code `RGUE`: 150 cards, 50 each of White, Blue and Green (28 creatures, 12 sorceries and 10 instants of each color). `TheDragon.json` is "The Dragon", code `DRGN`: reprints of those 150 cards plus 50 new Red cards of the same shape, so each of its four colors has 50 (200 cards). A card id is `CODE-Card_Name`, the set code, a hyphen and the card name with spaces as underscores (`DRGN-Flint_Urchin`), so two sets can hold a card of the same name side by side; the loader checks the id and the set code, and set codes must be different. **A card name is one card in every set, as in Magic: the Gathering.** Cards with the same name are reprints and must have the same colors, abilities, keywords, types, costs and numbers; only the art, frame, flavor text and similar looks may differ by set. If same-named cards differ in a gameplay field, the game stops with an error that names the file and the field. `AlphaOne.json` is "Alpha One", code `ALP1`: 276 cards, one for each non-land card of Magic's Alpha, with new names, the same color (Black is Purple), type, cost and attack and defense, and nothing else of the original; see chapter 037. The library is every file's cards together (766 now). A mob owns its cards instead, with plain ids outside the set scheme for now (the plan is for mobs to use cards from sets eventually): `Mob/Rats/Rats.json`, `Mob/Zombies/Zombies.json` and `Mob/Bats/Bats.json` and `Mob/Hags/Hags.json` and `Mob/Kobolds/Kobolds.json` and `Mob/Ogres/Ogres.json` and `Mob/Skeletons/Skeletons.json` and `Mob/SkeletonWarriors/SkeletonWarriors.json`, `Mob/SlimeBlue/SlimeBlue.json` and `Mob/SlimeGreen/SlimeGreen.json`, `Mob/SlimePurple/SlimePurple.json`, `Mob/SlimeRed/SlimeRed.json`, `Mob/SlimeRainbow/SlimeRainbow.json` and `Mob/Spiders/Spiders.json` each hold ten under `cards`, next to their `deck`. Decks are in the character and mob files: Sir Roderick plays White, Abbazagorath plays Red from Alpha One, Mordenhalden plays Blue, the Rats, Zombies and Bats play Purple, the Hags play Purple and Red, the Kobolds play Red, the Ogres play Purple and Green, the Skeletons play Purple, the Skeleton Warriors play Purple and Red, the Blue Slimes play Blue, the Green Slimes play Green, the Purple Slimes play Purple, the Red Slimes play Red, the Rainbow Slimes play every color but Colorless, and the Spiders play Purple, Green and Red (the Hags, Kobolds, Ogres, Skeletons, Skeleton Warriors and both slimes are not in a match yet). |
| `GameBoard/SleepArt.json` | Colours of the sleeping creature artwork. |
| `GameBoard/Sleep/` | The cloud, puff, letter and dot images, generated by `tools/make-sleep-art.ps1`. `sleep` in `GameBoard.json` places and times them. |
| `GameBoard/GameBoard.json` | The board's layout (the top half of the field is "The Opponent" and the bottom half "The Player"; their names and portraits mirror each other, with equal distances from the window's edges and between name and portrait), colours, text sizes, borders, spacing, timing and words. `opponentFraction` is the part of the height, from the top, that is the opponent's side (0.45; the player has the rest), `handFullCount` is how many cards in hand, with `handGap` between them, are as wide as the row of slots (that sets the size of a card in hand, in a slot's proportions; a smaller hand keeps the size and is centred under the slots, a larger one overlaps), `handFanDegrees` and `handFanDrop` fan the hand (each card turns that many degrees more than its neighbour away from the middle and sits lower by that many design pixels times its distance from the middle squared; 0 for both lays it flat; a raised card straightens), `handShownFraction` and `handRaisedMargin` place the hand, `handHoverWidth` and `handHoverHeight` are the exact size in screen pixels, whatever the window size, a raised card grows to, `zoomWidth` and `zoomHeight` the exact size in screen pixels of the card a right click enlarges in the middle of the window (`zoomDimFraction` darkens everything behind it) (a left click anywhere, Esc, or a right click on nothing puts it away), `handRaiseSeconds` times its rise, `corners` rounds cards and slots, `lifeBadge` sets the curved band at the bottom of each portrait that shows its life (its inner edge on the picture's edge, as long as its number plus `padding` and as thick as it is tall plus `verticalPadding`; `radius` only sizes the pile circles), and `manaBadge` a band that curves with the picture's edge at the top and shows Mana (`padding` between the text and each end, so the band is as long as its text, `verticalPadding` above and below it, so the band is as thick as its number is tall plus that, `cornerRadius` and `textSize`; design pixels; the `life`, `mana`, `manaWell`, `deck`, `discard` and `destroyed` texts are just the numbers), `pileBadges` sets the deck, discard and destroyed counts. With `combined` true each number has its own curved box at the left of the ring, like the mana and life bands (the inner edge on the picture's edge, as thick as the mana band or thicker if the numbers need it, `verticalPadding` above and below each number, `cornerRadius` (the two outer corners only), `textSize`; the numbers are regular weight and straight, on the band's middle line; deck on top, then discards at the left of the ring, then destroyed, `boxGap` design pixels apart along the ring); false shows the three smaller circles on the ring instead, the trial's way back. The circle settings are (`sizeFraction` of the life badge, `middleDegrees` for where the discard circle sits, clockwise from the bottom so 90 is the left side, and `gap` between neighbours, edge to edge in design pixels; the deck is next to it towards the life badge and the destroyed count on the other side, so there is no fixed gap from the life badge), `portraitRing` sets the rings round the portraits (`width` and `outerWidth` in design pixels, `outerColor`, `blendFraction` for how much neighbouring colours smear, and the ring `colors` by colour name), `slotOutline` draws an empty slot's dashed line (`width`, `dash` and `gap` in screen pixels, not design pixels, so it stays thin at any window size), `float` shapes a dragged card's motion and shadow, and `opponentCastX` and `opponentCastY` are where the opponent's spells leave from. `slotWidth`, `slotHeight` and `slotGap` size the rows of slots, which are centred across the space between the portraits and the window's right side; the opponent's row is centred on its portrait and the player's is as far under the line between the two sides as the opponent's is above it, which are centred across the space between the portraits and the window's right side, and the hand is centred under them. `endTurnButton` sets the round End Turn button's `width` and `height` (it sits just after the strip of phases, on the line between the two sides), `style.phases` and the `phases` text list set the turn phases shown along the line between the two sides (each has a `label` and, if the game does something for it, `during`: the turn state, `Play` or `Battle`, in which it is lit in the glow colour; the others are at `inactiveOpacityFraction`; `textSize`, `gap` between them, also the space before the End Turn button; `promptTextSize` is the size of the `discardPrompt` text shown above the hand while the player must discard in the End phase), `style.panel` sets the name's size, its gap below the life badge and `nameInset`, the extra design pixels between the window's top or bottom and each name (its portrait moves with it), and `cornerMargin` is the space from the window's edges to the nearest ring or badge of each portrait, which sit in the left corners and `style.endTurn` sets its look and its light. `stackSeconds` and `style.stack` time and show the stack of instants. |
| `Game/Fonts/` | The on-screen fonts. `UiFont.json` (the board, bold), `ManaFont.json` (the Mana numbers, regular weight) and `CardFont.json` (the cards) name a TrueType file; the game draws it at run time at the size the text is on screen. Each font file has its licence beside it. Optional `baselineFraction` and `lineHeightFraction` override the font's own spacing. |
| `Game/Input.json` | Keys and gamepad buttons for skip and quit. A click also skips either intro. |
| `Game/SGIntro/SGIntro.json` | Hold and fade after the intro, and its timing, colours and body outline. |
| `Game/SGIntro/ShovelchickGames.png` | The studio name. |
| `Dungine/Dungine-Intro.mp4` | Reusable Dungine engine splash video, the source of the frames and sound. Left out of `AppData.pak`, since the game does not play it. |
| `Dungine/Dungine.json` | The startup splash's frame rate and playback files, extracted from the MP4, and the colour of the bars beside the picture. |
| `Dungine/Dungine-Frames.zip`, `Dungine/Dungine-Sound.wav` | The splash’s PNG frames in playback order. The entrance uses one-bit dithering and color torch flames. The WAV is the original soundtrack. |
| `Game/TitleScreen/TitleScreen.json` | Images, background, layout, title sound and the Play button's delay and size. |
| `Game/TitleScreen/TitleScreenArt.json` | Wording, font and colours of the title images. |
| `Game/TitleScreen/*.png` | The title words and the Play button. |
| `Game/TitleScreen/Clunk.wav` | The sound played when the title first appears. |

`Game/` holds what sets up the game as a whole: the window, input, screen order and packing settings, the fonts, the studio intro and the title screen. The other screens have folders of their own for their settings and artwork. Paths inside the JSON files are relative to `AppData/`.

Heroes, villains and other named characters go in `Actor/<Name>/`, and monsters in `Mob/<Type>/`.

Colours are written as `#RRGGBB`, times are in seconds, and "fraction" values are parts of 1.

## Rules

| Setting in `Rules/Rules.json` | Meaning |
| --- | --- |
| `castingSpendsMana` | Each cast takes its cost out of the Mana Well until the turn ends. |
| `firstSide` | `Player`, `Opponent` or `Random`. |
| `firstSideDrawsOnFirstTurn` | Whether the side going first draws on that turn. |
| `newCardsCanAttack` | Whether a card attacks on the turn it is cast. |
| `damageCarriesOver` | Whether damage stays on a card until it is destroyed. |
| `damageSpellsTarget`, `bonusSpellsTarget` | Whose creatures damaging and defensive spells are cast on: `Enemy` or `Own`. The words in `GameBoard.json` that explain a spell assume `Enemy` for damage and `Own` for bonuses, so reword them if you change these. |
| `excessDamageHitsPlayer` | Whether attack damage beyond what destroys a blocker reaches its side's life. |
| `manaRefills` | When spent mana shows in the well again: `TurnEnd`, or `TurnStart` for that side's next turn. |
| `defenseBonusLasts` | `UntilNextTurn`, or `Permanent` while the card stays on the board. |
| `emptyDeckLoses` | Whether a side that cannot draw loses. If not, it draws nothing. |

The rest are numbers: starting life, board slots, hand and deck sizes (`maxHandSize` is the most cards kept in hand: in the End phase a side with more discards down to it, and the computer discards the card it would least like to cast), how the Mana Well grows and cards drawn each turn.

## Cards and decks

A creature has a `cost`, `attack` and `defense`. A card may have a `color` and a creature a `subtype`; a coloured card is drawn on its colour's frame from `Card/`. A sorcery has `"type": "Spell"` and an instant has `"type": "Instant"`. Either has a `cost` and exactly one effect: `damage` to one opposing creature, `defenseBonus` on one of the caster's creatures until the caster's next turn, `heal` (life for the caster), `draw` (cards for the caster) or `mana` (added to the caster's Mana Well). A sorcery is cast on its caster's own turn. An instant can be cast at any time, on either side's turn, by dragging it from the hand. It waits on the stack, where the other side may answer it, and after `stackSeconds` (in `GameBoard.json`) the newest instant resolves first, like Magic's stack. An instant whose creature has gone fizzles. The computer opponent does not cast instants yet. A spell may also name an `effect` file to animate it. How long a bonus lasts and whose creatures a spell goes at are set in `Rules.json`. When a bonus ends, damage taken meanwhile stays, and a creature with less than 1 defense left is destroyed. To add a card, list it in a set in `Set/` (or, for a mob, under `cards` in its own file) and give it copies in a deck. To add a set, put another file of the same shape in `Set/`; it is read automatically. A deck may mix cards from any set and any mob's cards, and card ids must be different across all sets and mob files, and a same-named card in two sets must play the same. A card may name a `color` (a frame in `Card/Frames.json`, such as `Purple`) and, for a creature, a `subtype`. each deck must hold `deckSize` cards, with no more than `maxCopies` of any one. A deck is a list of `card` and `copies` pairs under `deck` in the character or mob file. An actor keeps a deck even when not an opponent, as `SirRoderick` does.

A character or mob may also have a `colors` list of its own, separate from the colours of its cards (Purple: Bats, Hags, Skeletons, Skeleton Warriors and Purple Slime; Purple, Red, Green, Blue and White: Zombies; Purple and Red: Rats; Red: Kobolds, Ogres, Red Slime and, for now, Rainbow Slime; Blue: Mordenhalden and Blue Slime; Green: Green Slime and Spiders). Actors have colors too, listed in `docs/lore/Mob-Colors.md`; Jeffery has none yet. Each names a frame in `Card/Frames.json`; a colour with no frame, an empty list or a repeated colour is an error that names the file. On the board its portrait gets a ring in these colours, each taking an equal arc.

## Opponent behaviour

A character or mob that plays as the computer opponent needs a `behavior` in its data file:

- `castPriority` says which card it casts first. Each entry breaks ties left by the ones before. The choices are `HighestCost`, `LowestCost`, `HighestAttack`, `LowestAttack`, `HighestDefense` and `LowestDefense`.
- `slotPreference` ranks the empty slots, best first, and lists all three once: `Destroy` (its attack would destroy the card opposite), `Open` (nothing opposite) and `Other` (the card opposite would survive).
- `damageTargetPreference` ranks the creatures a damaging spell could go at, and lists both once: `Destroy` (the spell would destroy it) and `Survive`. Ties go to the leftmost.
- `bonusTarget` is `Leftmost` or `Rightmost`: which creature a defensive spell goes at.

## Campaign

`campaign` in `Match.json` has `afterWin` (a win over any opponent but the last), `afterLoss` and `afterFinalWin`. Each is `Next`, `Repeat` (the same opponent) or `Restart` (the first opponent). Only `afterWin` may be `Next`.

## Spell effects

An effect file sets everything about how its animation moves and looks. `startSpeedFraction` is how fast a spell leaves compared with its average speed, and `growthPower` how sharply a burst swells. `trail`, `sparks` and `electricArc` hold their own drift, fade, branching and glow values; distances are design pixels and names ending in `Fraction` are parts of 1.

## Generated images

Text can use any character the font file has; any other shows as `?`. The title words and Play button are images, so the game does not read `TitleScreenArt.json` itself. After editing it, regenerate them from the repository root (Windows, PowerShell 7):

```powershell
./tools/make-title-art.ps1
```

```powershell
./tools/make-sleep-art.ps1
```

```powershell
./tools/make-effect-art.ps1
```
