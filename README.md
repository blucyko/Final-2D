# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
I was having some issues with my kick not working properly in terms of displaying an item having enough force applied to be kicked in the direction it was kicked from. To solve this I worked backwards by examining each of the method interactions with one another and then temporarily added Debug.Log statements to track which statements had actually triggered in scene in the console. After this I then referred back to the structure in MG 3 to cross reference with the code used for this Final to examine the similarities in functionality adn how to approach creating the solution for the final. In the end it turned out the solution was really simple and I just needed to increase the kick amount force in the inspector for the left and right kick child game objects of the player.

### Milestone 2
I was having some issues with my explosion animation not playing as I had wanted and being destroyed correctly. To solve this, I played around with sorting out the code particularly in the Explode method and using the TimedDestroy class properly in order to track the lifetime of the explosion prefab. I then eventually realized that the mistake had come from my forgetting to put the TimedDestroy script on the explosion prefab GameObject, so after that was fixed, I was able to just do some final polishing in the animator clips where applicable to make sure there was a smooth transition between the kicking of the object and the object's explosion.

## Playtesting Reports
### Milestone 1
#### Report 1
**Matthew Liu:** UI scaling weirdly, so may need to adjust anchors in order to have UI scaling be more consistent. When the player is directly underneath a platform, they're able to continuously double jump as well when in direct contact with the platform's ground tag. Otherwise the game itself seems to work relatively fine.

#### Report 2
**Daniel Shin:** Doesn't appear to show the checklist UI and is slightly difficult to differentiate between walking, idle, and jumping states based on the lack of sprite transition/animation aside from the kick state. Otherwise the game itself seems to work relatively fine.

### Milestone 2
#### Report 1
**Matthew Liu:** All required elements work fine. The UI for the points during gameplay can be difficult to read due to the text not being in front of a background like in the UI example however it is still legible. Some platform traversal can be difficult at times however still manageable.

#### Report 2
**Daniel Shin:** Everything works and the platforms are fairly traversable. The top elements of the UI go offscreen most likely due to anchor placement however, the text on the UI is still legible.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
