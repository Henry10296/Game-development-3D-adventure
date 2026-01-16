# Cross-Scene Configuration List

This project uses a Bootstrapper + PlayerSingletonMarker + SceneTransition to keep the player and UI across scenes.

Required cross-scene objects (recommended DontDestroyOnLoad):
- GameManager
- AudioSystem
- UI root (Canvas + EventSystem + global UI like Health/Inventory)
- InventoryManager
- QuestManager
- CraftingManager
- GameEventManager (EventManager)
- CheckpointManager
- Player (with PlayerSingletonMarker)
- PlayerSpawnResolver

Scene setup:
- Each scene should have at least one PlayerSpawnPoint.
- Use spawnId to target specific spawn points.
- Portal uses targetScene + targetSpawnId to teleport.

Notes:
- PlayerSceneSpawner should not be used.
- Bootstrapper should exist in the first loaded scene and reference the global roots.
