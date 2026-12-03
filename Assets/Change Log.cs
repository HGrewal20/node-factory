
public class ChangeLog
{
    /*
    We can share changes here

    Dec 3, 2026 - Matthew
    - Many changes. See Backlog.cs for details
    
    Nov 13, 2026 - Matthew
    - Updated version text
    - Improved Menu Info: Controls Text
    - Improved Menu Info: Layout
    - Prefab: Menu Level Entry: Added semi transparent background and improved layout
    - Menu Level List: Redesigned to not destroy and create the objects every time
    - Menu Level List: Updated to reset the scroll to the top when it opens
    - Made background more opaque for Hud Recipes and Hud Level Completed to improve readability
    - Added MenuStyle which changes all the button styles to make them them more readable and easier to change
    - Changed the Hud Level Completed Size and Background Size. Increased the height slighly to give a border.
    - Hid the Exit button in the Menu Main for the WebGL build since it freezes the game and cannot close it
    - Updated controls on Itch.io
    - Fixed the scaling issue on Itch.io
    - Tested save/load in webgl build. It works for the same session, but not for another session.
    - Have a possible fix to this save/load issue which must be applied after each build in Matthew Notes
    - Redesigned the content and levels around a food theme
    - Added a tutorial system

    October 15, 2026 - Matthew
    - MachineProcessor now flushes all nodes when changing recipes
    - Added time remaining.
    - Hud shows time remaining if they are playing. Shows time elapsed if game completed.
    - Game now fails if time runs out without meeting the goal.
    - Added Impossible level to test timeout
    - Redesigned Menu Level Entry and added level time to the display
    - Added safety against the Display Game failing
    - Added a score system

    October 14, 2026 - Matthew
    - Added machine preview
    - Improved display of Menu Level
    - Changed how wire works. It is now free and effectively infinite
    - Fixed several small issues and improved interaction
    - Added the details / overlay which displays machine information or node information
    Second Commit
    - Small fix
    - Tested Flippers, Junctions, Mergers, and Splitters. All work perfectly.
    - Fixed map vertical scroll direction
    - Changed several properties to read only
    - Removed an unused class
    - Added Recipe Selection

    October 13, 2026 - Matthew
    - Refactored side and direction into MachineConstants
    - Added direction computation for MachineNode
    - Overhauled the level drawing to allow completing the project
    - Current colors are kind of bad
    - Modified wire display to draw as arrows based on direction
    - Modified node display to show arrows based on direction
    - Node display is also color coded based on isEmpty or not
    - Increase display size in Map View

    October 12, 2026 - Matthew
    - Refactored Hud List. Each grouping now has its own class
    - Added colors for Hud Level Completed Buttons
    - Added colors for Hud Shop Entry Prefab button
    - Major user interface overhaul
    - Added Game Over Screen. Not Used Yet. Required for next submission.
    - Added splash screen. Required for next submission.
    - Added Level Selection
    - Added IO and level resetting
    - Added an Info screen

    October 10 and 11, 2026 - Matthew
    - Fixed machine placement bug when pasting machines off the edge of the map
    - Increased starting map size
    - Small fixes I don't remember
    - Fixed GameData IsCompleted not clearing and cleaned up the class
    - Game was running much too fast. This should be fixed now.
    - Updated GameEngine to give proper update timing
    - Moved IsPaused into GameData and updated usage
    - Game should now pause instead of running like before
    - Simplified Paused Menu Exiting
    - Fixed Quit not exiting when running via Unity
    - Timing is fixed. Level runs slower. Game may need to be balanced again.
    - Removed GameDisplay (Texture2D pixel) and replaced with built in Texture2D.whiteTexture
    - Massive amount of changes to the display system

    October 9, 2026 - Matthew
    - Improved some collections so that the index is computed and no longer passed in
    - Changed limits on MapSize to allow smaller maps. Updated current levels based on that.
    - Updated MapView
      - Better design
      - Claps the map within the screen instead of to corners. Small maps stay in the center.
      - Limits sizes to integer values, which should make display look much better at different zoom levels
      - May need to update display and scroll speeds
      - There is a small concern with the new positioning system. We will fix later if needed.

    October 9, 2026 - Michael
    Add circuit theme items and recipes
    - Renamed Iron Ore to Silicon and Iron Plate to Wafer
    - Added items: Copper, Copper Trace, Chip, Circuit Board
    - Added recipes: Mine Copper, Draw Trace, Etch Chip, Print Board
    - Removed the duplicate Mine Iron Ore line from the Miner recipes
    - Level Collection and Shop Collection only updated for the new item names

    October 1, 2026 - Michael (temp test harnesses)
    Two disposable self-installing scripts in Assets/Scripts/Tools, needed to actually see
    the sim run while the real recipe UI and HUD are still missing. Both self-install via
    [RuntimeInitializeOnLoadMethod] and nothing else references them. TO REMOVE: delete the
    file (and its .meta). Harjap: your real recipe UI / HUD / level-complete popup replace these.
    - DebugAutoRecipe.cs: each tick, gives any placed processor with Recipe == null its FIRST
      recipe (SetRecipe(0)). Without it no processor ever runs, because SetRecipe() is never
      called until the recipe UI exists.
    - DebugHudOverlay.cs: top-right debug panel (GUI.depth = -1000) showing each processor's
      recipe/state, delivery goal progress, completion %, time, and ">>> LEVEL COMPLETE! <<<".

    Sept 30, 2026 - Michael (code TEST-FIXES only) -> Matthew (Changes are good. I approve.)
    Temporary, reversible fixes in core files so a miner -> smelter -> delivery
    chain actually runs while the real recipe UI / HUD are still missing. Matthew: please
    review, both of these. Each spot is marked "TEST-FIX (Michael, Sept 30)"
    with its own revert note.
    - Machine Nodes.cs, IsAllFull()/IsAllEmpty(). Revert = delete the two "continue" lines.
    - Machine Operations.cs, TryConnect(): the two connection calls were passed the wrong
      machine/index pair; swapped them. Revert = swap the two argument pairs back.

    Sept 29, 2026 - Matthew
    - Added starting wires to test level
    - Basically made connecting wires much easier
    - MachineNode now know what side of the machine it is on
    - Some helper method for working with MachineNode. Added to MachineNode, MachineNodes, and Machine.
    - Modified Machine Operations for Connecting Machines. Fixed a bug. Interface is now good. Super easy to use.
    - I think some small fixes like spacing and possible bug fixes
    - Added "Notes for Adding Content (Michael)" to Claude Readme

    Sept 29, 2026 - Harjap
    - Building Display/Interaction scripts (my own folder, Assets/Scripts/Display)
    - Found a bug: connecting a Miner (no recipe assigned yet) to Delivery via a wire spams
    "ArgumentOutOfRangeException: Index was out of range" in the Console every frame.
    Doesn't crash, just floods the log. Repro: place a Miner and Delivery next to each
    other, connect them with a wire.
    */
}
