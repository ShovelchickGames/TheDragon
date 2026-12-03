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
