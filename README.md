The script in the plugin works by turning on the animator manually because tarkov's parent classes do not allow animated items outside niche circumstances.

How to use this plugin:
Import the .dll file to your unity project's plugin folder. This will give you access to the "Animator Enabler" script. Assign the object your animator is attached to to the "Target Animator" slot. Set your check interval below that.
I do not recommend allowing it to check the animator any less than every half second, the higher the better but the lower you put it the less lag time there will be when the item appears on screen to when the animation is activated.
