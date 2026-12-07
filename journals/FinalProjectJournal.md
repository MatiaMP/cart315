My idea is for my project to be an anomaly game, inspired by Exit 8.

With the theme being "Stuck in a Loop", the first thing that came to my mind was anomaly games. I want it to be in a spooky hallway, you must make your way through each hallway but only when you see an anomaly, when you get it wrong, you are reset. If you see an anomaly, you go to the door at the end of the hallway, if you dont see one, you turn back.

Different hallways, whether it be paintings, positions of chairs, tables, different props, even maybe a different sound that plays.

I think that instead of turning back, I will just have two doors at the end of the hallway, one left and one right. Go left if you believe there was an anomaly in the hallway, go right if you believe there was not an anomaly in the hallway.

Planning on using procedural generation, I do not want it to all be hand placed because every attempt is the same. If the player memorizes it then there is no fun.

I ended up not using procedural genration. It is something I am unfamiliar with and figured out a way I could adjust and pivot. It also would not necessarily improve gameplay.

The player only needs to notice that something is different. Exit 8, my inspiration, does not generate its hallways either.

I'll build one hallway by hand and make the anomalies random. Every anomaly will be its own object that is switched off by default. Each round the game randomly decides whether to turn one on or not.

This way, the hallway is different every time so the player can't memorize it and I only have to build the hallway once.

I started with the layout of one long hallway with a left and right hallway for the two doors. No props yet but trying to figure out the logic I want to use. I added placeholder anomalies to test it out and with an AnomalyManager script that turns every anomaly off at the start of each round and currently rolls a 50% chance at an anomaly appearing. The first round is always normal so the player can see what the base hallway is like. I added invisible trigger boxes in front of each door so that when the player walks into the door, deciding if there was an anomaly or not, then teleports back to the start point at the start of the hallway without seeing the teleport happen thanks to the black canvas that fades in and out when the players triggers the box. They will also be indicated if they were correct or not with the score counter.

I encountered an issue when making the black fade canvas where the screen was not turning black, I realized that the alpha was set to 0, making the canvas invisible no matter what colour was selected. I also had an error with the function name Reset because it clashed with a built-in Unity function so I renamed it HandleAnswer.

Next I need to keep working to the round counter on screen and fix an issue where the player can trigger a door twice during the fade, and a win ending after 8 correct answers in a row.

When this logic is done, I will replace the cubes with real props and anomalies as well as touch up the atmosphere with lighting and possibly fog, which I tried in my last project and really enjoyed the effect it had on the game as the way it was made, when you walked forward you could see more clearly and I think that could make for a good challenge in my project.

I now only need to add props that I will put into the hallway, most will basically be to build the template hallway, some will be the set anomalies. And the reset of changes that need to be made are some visual changes such as the ending screen, the round score indicator as well as actual graphical changes within the game, there is no ceiling as of now, the hallway might be a little cramped with the props so I may need to make it bigger, add some sort of atmospheric effect with lighting and/or fog. 

I am realizing that this may be too easy to accomplish, so to make it more challenging I am thinking of a way to make the player need to make the decision faster, maybe by adding a timer aspect. I think it could be more interesting and more challenging if the player had a certain amount of time. Ex: 3 or 5 seconds to look at for any anomalies in the hallway as they run to the end of the hallway and choose a door. If they do not make a decision without the timeframe, they are possibly brought back to the start and their score resets to 0.

I added the props and built six real anomalies: two painting changes, an axe, a jug, a barrel and a chair.

I also added a round counter that shows progress and mistakes, and a lock so a door can't be triggered twice during the fade. For the start screen, I made a panel with instructions that freezes the game until the player presses spacebar. The ending screen shows how long the run took and how many mistakes were made, then restarts when spacebar is pressed.

To make the game more challenging, I added a timer and fog. I placed fog using the lighting tab in Unity, in Environment, it sort of gives less of a fog feeling but makes it harder to see. For the timer, each round the player has a limited amount of time to walk the hallway and pick a door. If it runs out, it counts as a wrong answer, so the progress resets and they're sent back to the start. At first the timer didn't count down because I had put the code in Start(), which only runs once, instead of Update(), which runs every frame. Moving it fixed it. I set the timer to 10 seconds, I don't believe it is fair to put at let's say 5 seconds, but this is always interchangeable in the future, possibly even to make different difficulties could be a feature for a game like this, where you have less or more time, less or more anomalies, etc.