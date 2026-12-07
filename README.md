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

Some items disappeared instead of flying away after being kicked.
I first thought the problem was related to colliders or kicking force.
However, changing these settings did not solve the problem.

I used Debug.Log() to check which objects were detected.
The Console showed a missing Rigidbody2D reference.
I assigned the correct component in the Inspector.
I also added GetComponent<Rigidbody2D>() inside Awake().
The items could then fly away and explode correctly.

The final score was calculated correctly.
However, some text still displayed the default values.

I checked the Activate() method in the GameOverUI class.
I found missing text references in the Inspector.
I assigned the corresponding text components.
I tested the final score with different item rarities.
I also tested the Reload button.
Both features worked correctly after testing.

## Playtesting Reports
### Milestone 1
#### Report 1
Player can not jump before landing after a jump, but player is still able to jump when falling down the platform without jumping
fixed: _isGrounded is set to false when absolute value for vertical speed is more than 0.05f 
#### Report 2
idle animation and flying animation switches in when flying
fixed: function on fly to idle was incorrect
### Milestone 2
#### Report 1
Friend: the game runs smoothly but I wounder why I cannot eat foods
fixed: I forget to add instruction about keys and their functions in the detail/description on itch
#### Report 2
Friend: can you add a collision check on items right under the cat otherwise it might be too hard.
not a bug: however, we can try to change the shape and size of kickleft and kickright to make kick easier
## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
