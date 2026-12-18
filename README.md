Name: Nhat Minh Duong
Student Number: 100971208
Singleton: For singleton pattern, I used it for game manager which manage alien spawning, score system, game over status and check for dirty flags.
Factory pattern: I used this for enemy spawning, in my project, there are 2 type of alien normal alien and elite alien, both of them have different score when use kill them and different attack pattern.
Observer: I used this for player health as a main class and its subscribers are game manager and Health UI, when the player health changes, it will notify its subscribers and update what I wrote for them
Object Pooling: I applied object pooling for player's bullet, I created a bullet pool witch maximum count 20 and it will be disabled after an amount of time or colliding with enemy will also set it inactive.
Plugin: I used a plugin call sortify which help you mark the objects in hierarchy with different color to help me find the objects I need to modify easier during developing, it also shows what components you added to the game objects.
State: I had no time to apply this one but my original plan was to apply it for enemies behavior.
For the codes, most of the math for object movements I used the one that I already created for the GED activities. A really small parts of them are found online source on Unity document. 
