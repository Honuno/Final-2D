# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
  When I was setting up the animations for the Player and my Animator Controller, whenever it did the Kicking animation or Jumping animation, the triggered animation made it look really short and cut off before finishing the full animation. To fix this, I asked for help from my peers and they provided videos to help me with this problem. I then looked at Minigame 3 to look for a reference for help to see what I did wrong. I checked how my Animator parameters and transitions were configured making sure my kick was set to trigger and my walking and jumping parameter was set to bool while also making sure non-looping clips like the kick animation weren't cut short by immediate transitions or missing exit times beofore returning to Idle or Walk.
  
  My thought process started by testing the movement, jumping, and kicking in Play mode while watching the Animator window to see which state was interrupting or cutting the animation short. After checking how the Player's Animator updated walking, jumping, and kick, I adjusted the transition settings such as keeping "Has Exit Time" on the return transition from the kick state so the full kick played out, while keeping instant zerp exit time transitions where quick movement felt better. Testing this in Play mode after this made it so that the animation played cleanly without cutting it off too early.

### Milestone 2
  While I was trying to figure out how to get the explosion sound effect working and how to build the checklist item prefab in Unity, I ran into two practical setup problems. The first was that when I kicked an item, even with the explosion sound attached, it wouldn't play the sound, and I needed a prefab setup for the checklist UI that connected cleanly to HUD and GameController. To solve the audio issue, I used AudioSource.PlayClipAtPoint(_explosionClip, transform.position) inside the Kickable script right before Destroy(gameObject) so the sound still plays even as the item is removed, and for the prefab I built ChecklistItemUI with child Image objects for the item icon and check box, attached ChecklistItemUI, saved it as a prefab, and linked it to HUD._checklistItemPrefab and HUD._checklistParent.
  My thought process started by checking what happens when Destroy(gameObject) runs in Kickable.Explode and realizing a detached sound at transform.position avoids getting cut off when the object is destroyed. For the prefab, I broke the setup into small steps—building the ChecklistItemUI hierarchy in the scene first, hooking up its references in the Inspector, saving it as a prefab, and then testing in Play mode to make sure the sound played on impact and the checklist items spawned and updated properly.

## Playtesting Reports
### Milestone 1
#### Report 1
The game works fine, when you kick, it does show the hitbox of the kick so I think that just needs to be changed to be transparent instead of it showing as red. Also when the player's head hits a platform your able to just double jump for an infinite amount of times. I think this is because the platform is still technically a ground still and when the player touches it, it thinks that it's allowed to jump again. I think all you gotta do is fix this and your fine.

#### Report 2
The game does work alright. I think the timer UI could have it's own little box and the camera can be less sensitive. Also for some reason your restart button just doesn't work and it doesn't restart your game.

### Milestone 2
#### Report 1
Everything works fine and the all the required elements are there. I think the UI for the points and time are kind of too small so it's kind of hard to read. The text for the points aren't behind a frame so this makes it harder to read. Overall, I think the game works great otherwise.

#### Report 2
I think the movement for the player is good. The platforms are kind of weird with the collision because I can hold onto the side of a ledge and jump again. Also the points counter while playing I think are too show how many items of that rarity you destroyed and then multiply them and add them to get your final score. Other than this you should be fine.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
