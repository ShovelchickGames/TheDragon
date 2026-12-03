# 039: Exact-size hover and zoom, same-curve bands, Alpha One deck

- **Date:** 2026-12-02
- **Status:** Done
- **Area:** rendering, data

## The goal

Make a hovered hand card exactly 180×252 and a right-clicked card exactly 200×280 screen pixels at any window size, give the counter bands edges of the same curvature, and give Abbazagorath a deck of Alpha One's Red cards.

## What we did

- **Hover:** `layout.handHoverWidth` and `handHoverHeight` (180, 252) replace `handHoverScale`. The raised card grows from its bottom edge to that size in screen pixels, drawn on a pass with a non-scaling transform so the size is exact; hit testing uses the same size in board units.
- **Right-click zoom:** `layout.zoomWidth` and `zoomHeight` (200, 280). A right click on a card in hand or on the board shows an enlarged copy in the middle of the window; a left click on it, or a right click on nothing, puts it away. A new `RightClicked` input carries the click. Card text stays sharp because a framed card's text scales from its bounds and is rasterised at the size it is drawn.
- **Bands:** the outer edge of each counter band is now the inner circle's arc moved outward by the band's thickness, so both edges have the inner circle's curvature, with straight ends across the band. The numbers follow the band's middle arc.
- **Abbazagorath's deck:** 40 Red Alpha One cards, at most 3 copies of one: 26 creatures (costs 1 to 6) and 14 spells and instants (damage, one Mana spell and one shield).

## Decisions and trade-offs

- A left click anywhere but on the enlarged card works as usual.

## Verification

On macOS (arm64): 56 of 56 tests passed. Release screenshots from a fresh copy at 1200×700 and 1800×1000 show the hovered card at 180 pixels wide and the zoomed card at 200×280 in the middle. Not checked: a real right click (the screenshots forced the state), and Windows.

## Later: bigger zoom, easier to close

The enlarged card is now 300×420 screen pixels (`zoomWidth`, `zoomHeight`). A left click anywhere, or Esc, puts it away; that click or key press does nothing else, and Esc closes the game only when no card is enlarged (`IScene.ClosesOnQuit`).

The enlarged card is now 350×490, and the window behind it is darkened by a quarter (`zoomDimFraction`, 0.25, black from `colors.shadow`).

## Later: the window stays on the desktop

The play window can no longer be larger than the desktop it is on: its largest size is the biggest of the 1200×700 ratio that fits the desktop's usable area (`WindowLimits.DesktopSize`, `SetMaximumSize`, and a clamp in `DragonGame.KeepPlayWindowAspect`). On the macOS test machine a desktop of 1449×948 gave a largest window of 1449×845, and asking SDL for 9000×9000 or 1500×2000 ended there. Windows uses the same SDL calls but is untested.

## Later: centred slots, a 45/55 board

The rows of slots are centred between the portraits' column and the window's right side (`slotsLeft` is gone), and the opponent's side is 45% of the board (`opponentFraction`, 0.45) with the player's the other 55%. Each row's vertical place now follows the dividing line, `playerSlotsSplitGap` (9) from it, instead of fixed `opponentSlotsY` and `playerSlotsY`, which would have put the opponent's slots across the new line.

The opponent's slots are now centred vertically on the opponent's portrait (`PortraitCentreY`); `playerSlotsSplitGap` only places the player's row.

The player's slots now sit as far under the line between the sides as the opponent's sit above it, so `playerSlotsSplitGap` is gone: the opponent's row is centred on its portrait and the player's mirrors it across the line.

## Later: live resizing

While the window's edge is dragged the game now redraws at each new size (`WindowLimits.WatchResize`, an SDL event watch, because the system stops the game's own loop during a drag). The board keeps its shape inside the window as it is drawn, and the window still snaps back to its ratio when the drag ends.

## Later: the player's portrait follows its slots, and turn phases

The player's portrait is now centred on the player's slots (the way the opponent's is), so the player's name moves up from the window's bottom edge. The turn's phases are shown along the line between the two sides, centred across the slots, with the current one lit in the glow colour (`style.phases`, `text.phases`).

The phase strip now lists csb's eight phases: Start, Draw, Mana, Primary, Combat, Secondary, Cleanup and End. Only Primary (the game's play state) and Combat (its battle state) light up, because the game does not yet have the other phases as separate steps; its drawing and mana still happen the moment a turn starts, and there is no second play step after combat.

## Later: End Turn after the phases, and the hand size

The End Turn button moved to just after the strip of phases, centred on the line between the sides. A new rule, `maxHandSize` (7, in `Rules/Rules.json`), adds a real End step to a turn: after combat, a side with more cards than that discards down to it (the player by clicking cards, with `Discard {count}` shown above the hand; the computer gives up the card it would least like to cast) before the turn passes. `Match.HandLimit` is the place a card could later override the limit.

## Later: the hand fills the slots' width at eight cards

A card in hand is now sized so that eight of them, with `handGap` between, are as wide as the five slots (`handFullCount`, 8; 106×148 at the design size, in a slot's proportions), replacing `handCardWidth`, `handCardHeight` and `handMaxWidth`. A hand of fewer cards keeps that size and is centred under the slots; more than eight overlap to fit, for now.

## Later: a fan

The hand is fanned: each card is turned `handFanDegrees` (2.5) more than its neighbour away from the middle and sits lower by `handFanDrop` (2) design pixels times its distance from the middle squared; a card straightens as it rises under the pointer. Cards are turned about their own centres, through their own transform so their text is made at screen size.

Hand cards may overlap a little (`handGap` is -6, which also makes eight cards larger, since eight must still fill the row of slots), and a tilted card is drawn upright at twice its screen size onto a picture of its own, then turned and shrunk onto the board, so its edges and borders are smooth.

The hand sits higher (`handShownFraction` 0.7: seven tenths of a card shows), and a tilted card's picture is now four times its screen size with smaller copies (mipmaps) made from it, so shrinking it back down averages the edge instead of skipping pixels.

Smoothing went further: a tilted card is drawn already turned, at four times its screen size, onto a picture that is halved twice (each final pixel averages sixteen) and put on the screen on whole pixels, which replaced turning a finished picture.

## Later: a sort button

Two plain controls sit halfway between the player's slots and the top of the hand, from under the third slot (`handSortButton` in the board file): a white arrow, then the current sort's name in white capitals, with no borders. The arrow starts pointing down (descending) and flips to up (ascending) on a click, re-sorting at once. The hand is sorted by Name when a match starts, and each click on the name sorts by the next key in `order` (Name, Color, Cost, Type, Attack, Defense, Rarity), with the other keys, in that order, settling ties, starting over after the last. Rarity is not in the card data yet, so it changes nothing for now.

## Later: the hand overlaps as far as the sort allows

Cards in hand keep their size, and the row never grows past the slots, but they now sit as close as keeps what the hand is sorted by in view: for each card the right-hand end of its name, type line, cost or stats (from the frame file's positions) sets how far the next card may cover it, the largest of those across the hand sets the spacing, and `handVisiblePadding` (4) adds a little more. Name and Type overlap a lot, Cost and the stats little, and Color and Rarity need only a margin. `handGap` is now the most the cards are spread.

A sort that tells no card in hand from another (every card the same colour, or Rarity, which has no data) shows nothing, so the hand keeps its full fan instead of bunching up. Ties in any sort are now put in order by name first, then by the other keys.

The overlap is capped so the hand always reads as a fan: the spacing never falls below `handMinSpreadFraction` (0.8) of the full spread, which Type had been squeezing far below.

`handMinSpreadFraction` is now 1: a hand of eight or fewer always spans its full spread (eight fill the row of slots) whatever the sort, and only a larger hand tightens, to fit the row. The sort-aware overlap code stays, off, for lowering the value later.

## Later: a simpler card for the hand (a trial)

`compactHand` in the board file (off by default) shows cards in hand, while at rest, in a simpler form: name and cost as before, the rules text in the card's empty picture window at twice the size, the attack and defense moved up into the visible part of the hand and enlarged, and no type line. Where the words go is the `compact` block of `Card/Frames.json`. A raised or dragged card, and the right-click zoom, still show the whole card. Only coloured (framed) cards change. A line for keywords would go in the window's lower left, once there are keywords.
