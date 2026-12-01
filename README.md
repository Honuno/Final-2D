# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
  When I was setting up the animations for the Player and my Animator Controller, whenever it did the Kicking animation or Jumping animation, the triggered animation made it look really short and cut off before finishing the full animation. To fix this, I asked for help from my peers and they provided videos to help me with this problem. I then looked at Minigame 3 to look for a reference for help to see what I did wrong. I checked how my Animator parameters and transitions were configured making sure my kick was set to trigger and my walking and jumping parameter was set to bool while also making sure non-looping clips like the kick animation weren't cut short by immediate transitions or missing exit times beofore returning to Idle or Walk.
  
  My thought process started by testing the movement, jumping, and kicking in Play mode while watching the Animator window to see which state was interrupting or cutting the animation short. After checking how the Player's Animator updated walking, jumping, and kick, I adjusted the transition settings such as keeping "Has Exit Time" on the return transition from the kick state so the full kick played out, while keeping instant zerp exit time transitions where quick movement felt better. Testing this in Play mode after this made it so that the animation played cleanly without cutting it off too early.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
The game works fine, when you kick, it does show the hitbox of the kick so I think that just needs to be changed to be transparent instead of it showing as red. Also when the player's head hits a platform your able to just double jump for an infinite amount of times. I think this is because the platform is still technically a ground still and when the player touches it, it thinks that it's allowed to jump again. I think all you gotta do is fix this and your fine.

#### Report 2
The game does work alright. I think the timer UI could have it's own little box and the camera can be less sensitive. Also for some reason your restart button just doesn't work and it doesn't restart your game.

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
