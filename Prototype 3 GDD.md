Team 1 Members: Connor, Jameson, Tim, Jaime

Team 1 is making a simple Physics Simcade game where you throw a piece of bread into a toaster.

The premise is to throw bread into a toaster while fixed to a single spot. The main challenge is to understand how the trajectory of the bread flies via trial and error. The only information the player is given is how strong they are throwing the piece of bread; there is no presence of a crosshair, or line of trajectory for the piece of bread. The player must also locate the toaster which is their goal, although it will be very easy to spot the toaster.

To look around you use your Mouse or Trackpad, and to shoot, you press or hold down the Spacebar.



November 23: To get our idea for the simcade game, Jameson suggested we vote on a bunch of ideas via a 3 point system. Each member picks 3 of their favourite ideas, and among all of the favourites, we pit those ideas again and the one with the most votes gets worked on.

November 24: After we were able to figure out what kind of game we wanted, we distributed our roles. Connor chose to be Github lead and our programmer, Jameson as our Asset Sourcer and Asset Implementor, Tim was our Level Developer, and Jaime as documentation.

Connor swiftly got to work and built a simple mock up design of the core gameplay. He did re-use a character controller made for a previous project for 3D GFX, by Mark Shannely.

Jameson was able to find 3 different Asset packs in the Unity Asset Store for the player, the kitchen environment, and the bread.
https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-pack-357288
https://assetstore.unity.com/packages/3d/props/interior/low-poly-kitchen-set-303227
https://assetstore.unity.com/packages/3d/props/food/stylized-bread-serving-279531

Tim created a quick idea on the level layout and how the player and the bread projectiles will interact with the world![[Pasted image 20261216223547.png]]

November 26: Connor was able to get the bread to be thrown properly, being able to follow the direction the player is looking, he did end up borrowing some code from a previous game he had worked on, a Goat Sim Game, he called it.

November 27: Jameson was able to import the assets he found into the game, tying the main camera to the player model. He implemented the player model, a piece of bread, and a toaster. He made a folder for the prefabs called "Playable Assets"

November 29: Connor began to work on the animated Power Bar to display how strong the player is going to toss the bread. Jameson hosted a quick survey to see if whether the Bar should be displayed vertically or horizontally. It ended with the Power Bar being displayed vertically.

It was also being discussed more parameters for the player to undergo, like how many pieces of bread they should have or how much time should they be given. The initial answer was 10 slices of bread and a 1 minute timer for the player. A survey was hosted and the desired limitation was the timer. However, it was ultimately decided to test both versions, a version with unlimited time but limited slices of bread, and another with a 1 minute timer but unlimited bread.

November 30: Tim made a made a simple level layout just so the player has something to look at and admire while they throw pieces of bread into a toaster![[Pasted image 20261216225347.png]]

Because of the new layout, Jameson sourced out new assets to dress the level.
https://assetstore.unity.com/packages/3d/props/electronics/appliances-snapnset-starter-low-poly-assets-180419
https://assetstore.unity.com/packages/3d/environments/urban/low-poly-bedroom-asset-pack-348096
https://assetstore.unity.com/packages/3d/props/furniture/chair-pack-3d-low-poly-office-furniture-created-with-fastmesh-as-293461

December 1: Jameson was able to start building the level with the assets he sourced.![[Pasted image 20261216225619.png]]

He also ended up gathering new assets to use.
https://assetstore.unity.com/packages/3d/props/3d-low-poly-modular-household-starter-pack-390864

It was also cleared up that the player will not be given the option to move around and be limited to only looking around as a way to control the character.

Today was also the day we hosted our first play test among other teams. I (Jaime) also came up with several questions to ask our testers.

1. how did you feel about the strength of the gravity as you tried to throw bread into the toaster?

2. do you think the bread is flying in a path you actually expect it to go?

3. what strategies are you incorporating into succeeding?

4. is this fun?


This is the paraphrased feedback we were given for both modes :

1. Frankie : physics strength is very strong, likes the bar indicator

2. Frankie : yes? I'd say yes, the camera angle is a bit weird since you can't move besides the mouse, so maybe put the player in front of the toaster or give the ability to move  
   Jon: I believe it's a little to the left

3. Frankie: luck

4. Frankie: yeah actually, this is really fun. the scene is nice even though there's not much there. the toast is funny, i think the physics make it really funny to watch go flying.

The work beyond this point was just fine tuning and adjusting level layout to be more tasteful.

December 6: Jameson offered to implement more assets beyond just visuals. He sourced audio assets for losing, winning, bread throwing, walking, jumping, and background music.

https://pixabay.com/sound-effects/film-special-effects-sound-effect-uk-tvla-tea-alarm-315339/
https://pixabay.com/sound-effects/household-toaster-44960/
https://pixabay.com/sound-effects/film-special-effects-simple-whoosh-382724/
https://pixabay.com/music/bloopers-vlog-music-background-598100/
https://pixabay.com/music/main-title-intense-intense-chase-investigation-music-412316/
https://pixabay.com/music/synthwave-background-music-618629/
https://pixabay.com/sound-effects/film-special-effects-jump-sound-531048/

December 8: This was also our 2nd playtest hosted among other teams. This was their feedback:

Grace: "**Feedback for team 1:**

- the timer for me felt a little too long, for how little you have to do in that amount of time
- the power meter and angle arrow moved at the same time and speed, and the action for both is done at the same time making them feel like one mechanic instead of two
- the arrow for the angle was also distracting because of this  
- i would also see about maybe having the player move left or right to have more variety of range
- in the games current version the jump button doesn't feel like there's any reason to use it cause it just makes aiming harder"

Juniper: "Feedback for Team 1    
There was a lack of feedback on whether a slice was being thrown, making it feel as though throwing the slices was not in the players control. The 

"throwing arrow" that marked your power was very pixelated, and did not give a good representation of throwing accuracy. The jumping mechanic did not really have an impact on the game."

Liam: "Team 1 feedback:

I think q is also an odd key to use. There's a lot of kitchen used for decoration only. The assets are very nice. The aiming works well and the 30 seconds is a good bit of time (maybe too much?) The power bar resetting is a good idea so the toast can't be spammed to throw."

Hannah: "**Team 1**
I think it's great overall, and I like that there's visual and auditorial feedback for both winning and failing. There were only a couple things I thought could potentially be improved, but overall it's very well done!
The first thing I noticed was that I initially had to take a second to find the toaster. This is a small thing, but I think it blends into the background a little, and because of its positioning, I initially mistook it for just a box. Making it a different colour from the background or turning it so the lever is faced to the player might help with this.
The other thing I noticed was that the green charge meter and the arrow meter seem a bit redundant, as they appear to serve the same purpose. I also thought the arrow maybe looked a little too pixelated in comparison to the rest of the game's art style."