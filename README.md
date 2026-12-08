# GDIM 31 Final: 2D
## Devlogs

### Milestone 1
1. Technical Problem and Solution

While working on my final project, I noticed that the cat could push items just by walking into them. This was not what I wanted because the main mechanic of my game was kicking items. At first, I thought there was something wrong with my kicking script. However, I realized that the problem was actually related to the colliders. I created separate layers for the player and the items and changed their settings in the Physics 2D Layer Collision Matrix. I also kept the kick colliders separate from the player’s body. In the Kickable script, I used AddForce() with ForceMode2D.Impulse inside the Kick() method. After testing several times, I was able to make the items move when kicked instead of being pushed by the cat.

I also had some trouble making the checklist. The checklist did not appear at first, and Unity showed an error. After checking the HUD in the Inspector, I found that the checklist prefab was missing. I created my own prefab with two images, one for the item and one for the checkmark. I then connected it to the HUD and used a List to keep track of the required items. The KickedItem() method helped update the checklist when the player kicked an item. I was happy when the checkmarks finally appeared correctly. This experience helped me understand how important it is to check the connections between scripts and GameObjects, rather than only looking for problems in the code. 




### Milestone 2
1. Technical Problem and Solution

One technical problem I encountered was that some kickable items changed their positions or floated above the shelves when I started the game. They looked correct in the Scene view, but their positions changed in Play mode. Some items also had problems colliding with the ground after being kicked.

I realized that the collision boxes did not match the actual size of some sprites, especially after I duplicated existing items and changed their sprites. To solve this problem, I adjusted the Size and Offset of the Box Collider 2D components and repositioned the items on the shelves. I also tested the collision behavior of the Kickable class and its OnCollisionEnter2D() method by kicking the items and checking whether they disappeared with an explosion effect and sound. After several tests and adjustments, the items stayed in their correct positions and worked properly when kicked. This helped me understand how Rigidbody2D, colliders, and sprites work together in Unity.



## Playtesting Reports
### Milestone 1

#### Report 1

Nia's game environment looks nice, but the character’s movement is a little slow and sometimes pauses unexpectedly. This could make it difficult for players to control the character smoothly. Another issue is that some objects do not always register correctly. I would suggest adjusting the movement speed and checking the object detection code. Overall, the game has a nice environment, but the movement and interactions could be improved.

#### Report 2

Harini's game works well overall, and the main mechanics function as expected. However, a brown line sometimes appears on the screen when the character jumps several times. Although this visual glitch does not affect the gameplay, it can be a little distracting. I would suggest checking the jumping animation or sprite rendering to fix this issue. Overall, the game runs well and is enjoyable to play.

### Milestone 2

#### Report 1

Alexia's game is nice! But I noticed that some kickable objects were pushed away when I jumped near them, even without kicking them. This sometimes made it difficult to kick the objects and test the explosion effects. However, when I successfully kicked an object, the explosion effect worked properly. Other than this issue, everything else worked well, and I did not notice any other bugs.

#### Report 2
Nia's game has a nice layout, and the controls are easy to understand. One thing that could be improved is the checklist. It is sometimes difficult to tell which items still need to be kicked. I would suggest making the completed items more noticeable by changing their colors. The game over screen is very clear! And the restart button makes it easier to play again. 


## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
