# GDIM 31 Final: 2D
## Devlogs
### Milestone 1

The player could jump again while falling from a platform.
I found that _isGrounded was not always updated correctly.

I added a condition to check the player's vertical velocity.
I also used collision detection to update_isGrounded.
The player can now only jump when grounded.

-------

Some animations did not play correctly during the game.
The transitions between animation states were not working properly.

I checked the parameters and transitions in the Animator Controller.
I used SetBool() to control walking and jumping animations.
I used SetTrigger() to activate the kicking animation.
I tested each animation separately until all four worked correctly.

### Milestone 2
https://docs.google.com/drawings/d/1JPGtmvf23UOkkbLrzNtNnAdXy7AQ8awBni98IYLydMU/edit
<img width="659" height="453" alt="Screenshot 2026-11-30 180215" src="https://github.com/user-attachments/assets/16e446af-b6dc-479d-99ae-e7837d5fa1be" />



## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
