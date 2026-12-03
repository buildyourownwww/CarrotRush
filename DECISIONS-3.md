# DECISIONS.md

## Week 16 --- Juice Pass

-   Implemented particle effects for carrot collection, player damage,
    death, landing, and level completion. Adjusted their appearance and
    timing during testing.
-   Added camera shake and a short hit stop when the player takes
    damage. Tested both effects and kept them because they made
    collisions feel more impactful.
-   Experimented with a damage flash using Shader Graph, but couldn't
    get it to work correctly with the animated bunny sprite. Decided to
    skip it rather than risk breaking the character visuals.
-   Created a pulsating glow shader in Shader Graph and tested it on a
    separate object. Although it worked, the object didn't fit naturally
    into the level, so I decided not to keep it as part of the gameplay.
-   Set up URP post-processing, including bloom, color adjustments, and
    vignette. Adjusted the values to keep the effects subtle and
    maintain gameplay readability.
-   Added an FPS counter and tested the game on an iPhone. The game
    maintained approximately 30 FPS, meeting the assignment's
    performance requirement.
-   Used AI occasionally to troubleshoot Shader Graph issues, check
    implementation approaches, and resolve technical problems during
    development.
