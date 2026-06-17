***You need to add a spritefont to your content folder called Game_Font. Game Font is still WIP.*** 


Game1 needs to inherit from Engine2D. 

Entities can be handled manually or using the built in entity control system. Inherit from GameObject2D and you can add to the Entity manager. 

UI View manager. A lot of the UI is kind of mostly inspired by WPF/Xamarin. Things have changed a bit, but the UI framework is fairly straight forward. View allows you to build UI modules. 

MapComponents is in the process of a rework/removal. I have rethough my AI entities and am working on something different. 

Scene system, still a WIP, but I like how it works for now. Scenes allow you to create nested games within your project. Gives you an easy way to swap in new scenes, reset games, go to menus, etc. 

.Net and built on top of MonoGame. Open source.

Calendar system is a remnant I am not sure I want to remove. 

Camera is pretty straight forward. 

Ai relies on MapComponents -- which have been removed. So the Ai is not working atm. 