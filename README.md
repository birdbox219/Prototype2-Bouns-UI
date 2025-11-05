# Unity Animal Survival Game

A simple and fun 3D survival game made with Unity. Feed the animals, avoid collisions, and try to get the highest score! .

## Features

*   **Player Controller:** Smooth player movement with customizable speed.
*   **Animal Spawning:** A robust system for spawning different types of animals from various directions.
*   **Scoring System:** Keep track of your score as you feed the animals.
*   **Health and Lives:** Manage player lives and animal health.
*   **UI System:** Clean and functional UI for displaying game stats (score, lives) and game over screen.
*   **Modular Code:** Easy-to-understand and extendable C# scripts.

## Getting Started

### Prerequisites

*   [Unity Hub](https://unity.com/download)
*   Unity 2022.3.x or later

### Installation

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/your-username/your-repository-name.git
    ```
2.  **Open the project in Unity:**
    *   Open Unity Hub.
    *   Click on "Projects" and then "Open".
    *   Navigate to the cloned repository folder > prototype2 and select it.
    *   Unity will open the project and import all the assets.

## How to Play

*   Use the **Arrow Keys** or **WASD** to move the player.
*   Press the **Spacebar** to shoot food.
*   Feed the animals by shooting food at them.
*   Avoid colliding with the animals.
*   You have 3 lives. The game is over when you run out of lives.

## Code Structure

The project is organized into several C# scripts, each with a specific responsibility:

*   `Player.cs`: Handles player movement and input.
*   `SpawnManager.cs`: Manages the spawning of animals.
*   `Animal.cs`: Defines the behavior of the animals, including health.
*   `GameManager.cs`: Controls the overall game state, including score and lives.
*   `DetectCollison.cs`: Detects collisions between game objects.
*   `MoveForwerd.cs`: A simple script to move objects forward.
*   `OutOfBounds.cs`: Destroys objects that go out of the game area.
*   `UI Scripts` (`StatsUI.cs`, `GameOverUI.cs`, `EatingBarUI.cs`): Manage the user interface.

## UI and Event System

The game uses a simple and effective event-based system to keep the UI synchronized with the game state. This approach decouples the `GameManager` from the UI elements, making the code cleaner and easier to maintain.

### How it Works

1.  **Events in `GameManager.cs`:** The `GameManager` has the following events:
    *   `OnAddScore`: Triggered when the score changes.
    *   `OnPlayerHit`: Triggered when the player takes damage.
    *   `OnGameOver`: Triggered when the game is over.

2.  **UI Scripts Subscribing to Events:** The UI scripts (`StatsUI.cs`, `GameOverUI.cs`) subscribe to these events in their `Start` method.

3.  **Updating the UI:** When an event is triggered in the `GameManager`, the corresponding UI script receives the notification and updates the UI accordingly. For example, when the `OnAddScore` event is invoked, the `StatsUI` script updates the score text.

### Example

```csharp
// In GameManager.cs
public event EventHandler OnAddScore;

public void AddScore(int scoramount)
{
    OnAddScore?.Invoke(this, EventArgs.Empty);
    score += scoramount;
}

// In StatsUI.cs
private void Start()
{
    GameManager.Instance.OnAddScore += Instance_OnAddScore;
}

private void Instance_OnAddScore(object sender, System.EventArgs e)
{
    scoreTextMesh.text =  GameManager.Instance.GetScore().ToString();
}
```

This system allows you to easily add new UI elements or change existing ones without modifying the core game logic.

## Customization

This project is designed to be easily customizable. Here are a few examples of what you can do:

### Adding a New Animal

1.  Create a new 3D model for your animal.
2.  Create a new prefab from the model.
3.  Add the `Animal.cs` script to the prefab.
4.  Adjust the `maxHealth` and other properties in the `Animal` script.
5.  Add the new animal prefab to the `animalPrefabs` array in the `SpawnManager` component in the scene.

### Changing Game Settings

*   **Player Speed:** Adjust the `speed` variable in the `Player` script.
*   **Spawn Rate:** Change the `InvokeRepeating` values in the `SpawnManager.cs` script.
*   **Player Lives:** Modify the `lives` variable in the `GameManager.cs` script.

## Credits

*   **Mahmoud Elsayed**
*   **Team:** FCAI-GD

## License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details.
