# GitHub Copilot Instructions for Reinforced Mechanoid 2 (Continued)
## Mod Overview and Purpose
Reinforced Mechanoid 2 (Continued) is an expansion for the RimWorld game, adding new mechanoids, weapons, buildings, a faction, and gameplay mechanics. It includes all features of the Gestalt Engine, making it a complete mod for adding mechanoids to the game.
## Key Features and Systems
Some of the key features and systems in Reinforced Mechanoid 2 (Continued) include:
- New mechanoids with unique abilities and behaviors
- New weapons and buildings
- A new faction of ancient mechanoids
- New power production method based on the old "Mechanoid Power" mod
- Integration of the Gestalt Engine for controlling mechanoids without the need for a mechanitor
- Vanilla-friendly textures, lore text, and balancing
## Coding Patterns and Conventions
Reinforced Mechanoid 2 (Continued) follows coding patterns and conventions that are common in RimWorld modding. These include:
- Using the Harmony modding framework for patching vanilla code
- Defining XML files for new game objects and properties
- Using C# code for complex game logic and mechanics
## XML Integration
Reinforced Mechanoid 2 (Continued) uses XML files to define new game objects and properties. These files are located in the "Defs" folder of the mod and follow a standard structure that is common in RimWorld modding. The XML files define things like new body parts, factions, and weapons.
## Harmony Patching
Reinforced Mechanoid 2 (Continued) uses the Harmony modding framework to patch vanilla code. This allows the mod to add new functionality or modify existing behavior in the game. Harmony patches are written in C# and are located in the "Source" folder of the mod.
## Suggestions for Copilot
Here are some suggestions for using GitHub Copilot when working on Reinforced Mechanoid 2 (Continued):
- Use Copilot to generate XML files for new game objects and properties
- Use Copilot to generate Harmony patches for modifying vanilla code
- Use Copilot to generate C# code for complex game logic and mechanics
- Use Copilot to generate code for new features and systems in the mod
- Use Copilot to generate code for fixing bugs and improving the mod's performance

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

