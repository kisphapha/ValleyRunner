# Valley Runner - An 3D Endless Runner Game

## How to Run the Project

1.  Unzip the project folder.
2.  Open the project using Unity Hub with Unity version `6000.0.3f1`.
3.  Open the `Assets/Scenes/MainMenu.unity` file.
4.  Press the "Play" button in the editor.

## Features Implemented

- [x] Automatic player movement
- [x] Side-to-side controls
- [x] Fixed side-scrolling camera
- [x] Random obstacle spawning
- [x] Player health and damage system
- [x] Shooting and destroying obstacles
- [x] Gun with ammo and reload mechanic
- [x] Ragdoll on player death
- [x] Increasing difficulty over time
- [x] UI for Health, Score, and Ammo
- [x] Sound controlling
- [x] High score
- [x] Pause

## Architectural Decisions

### Singleton Pattern
- UIManager : handle updating UI of hearts, ammo, scores and game over in the main game play
- AudioManager : handle sound effect and background music
- MainMenuManager : handle UI and interactions in the main menu
- ScoreManager : handle update score, store the highest score and call UI score updating
- HitFlash : handle red flash when player takes damages



### Observer Pattern
Observer pattern is used to the following events: player death, scene switching
- Player death:
+ Publishers : ObstaclesInteraction (this class hold player's health, publish when player's health reach 0)
+ Subscribers : Any obstacle and environmental objects (have MoveTowardPlayer component, stop moving); RunnerMovement (stop updating score) 
- Scene Switching:
+ Publishers : SceneManager
+ Subcribers : AudioManagement (play background music corresponding with main scene and main menu)


## External Assets Used

- **FREE Low Poly Human - RPG Character :** https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/free-low-poly-human-rpg-character-219979
- **Environment Pack - Rocks Stylized :** https://assetstore.unity.com/packages/3d/environments/environment-pack-rocks-stylized-316250
- **Environment Pack: Free Forest Sample :** https://assetstore.unity.com/packages/3d/vegetation/environment-pack-free-forest-sample-168396
- **Sub Machine Gun (SMG Mk1) **: https://assetstore.unity.com/packages/3d/props/guns/sub-machine-gun-smg-mk1-48431
- **War FX **: https://assetstore.unity.com/packages/vfx/particles/war-fx-5669