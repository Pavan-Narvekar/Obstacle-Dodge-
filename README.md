# Obstacle Dodge

## About the Game
A game currently under development. This repository documents the development process, implemented features, and concepts learned throughout the project.

## Development Progress

### 1. Initial Game Setup
Started by creating the basic objects required for the game:

- **Player:** The main character controlled by the player.
- **Obstacles:** Objects placed in the game environment.
- **Platform / Base:** The foundation on which the player moves.

## Concepts Learned
- Creating and placing basic game objects.
- Understanding the roles of different objects in a game environment.
- Setting up the initial game scene and its basic structure.

### 2. Player Movement & Camera Setup
- Implemented player movement using Unity's **Legacy Input System (Old Input System)**.
- Integrated **Cinemachine** for camera management.
- Configured the camera to follow the player using Cinemachine's **Follow** and **Hard Look At** properties.
- Added walls around the platform to define the playable area and restrict player movement.

## Concepts Learned
- Creating and organizing basic game objects.
- Understanding the structure of a game environment.
- Implementing player movement using Unity's Legacy Input System.
- Working with Cinemachine for camera control.
- Understanding camera Follow and Hard Look At properties.
- Using walls and environmental boundaries to define the playable area.

### 3. Physics, Collision Detection & Object Interaction
- Added a **Rigidbody component** to the Player to enable physics-based movement and interaction with the game environment.
- Configured collision physics using Unity's **Collider components** to detect and handle interactions between the player and other objects.
- Organized the Player script by separating functionality into individual methods for improved code readability and maintainability.
- Created a separate C# script named `ObjectHit` and attached it to the walls and obstacles.
- Implemented Unity's `OnCollisionEnter()` method in the `ObjectHit` script to detect collisions with the player.
- Added collision-based visual feedback by changing the color of walls and obstacles when the player collides with them.

## Concepts Learned
- Creating and organizing basic game objects.
- Understanding the structure of a game environment.
- Implementing player movement using Unity's Legacy Input System.
- Working with Cinemachine for camera control.
- Understanding camera Follow and Hard Look At properties.
- Using walls and environmental boundaries to define the playable area.
- Understanding Unity's Rigidbody component and physics-based interactions.
- Working with Collider components and collision detection.
- Using `OnCollisionEnter()` to detect collisions between game objects.
- Organizing scripts using separate methods for better code structure.
- Creating reusable scripts to handle object interactions.
- Accessing components using `GetComponent<MeshRenderer>()` and modifying material colors dynamically through C#.

### 4. Collision Detection & Scoring
- Implemented collision detection for the player.
- Created and attached a **Score Script** to the player to track the number of collisions.
- Established a collision-counting mechanism to monitor player interactions with objects in the game environment.

**What I Learned:**
- Using C# scripts to track collisions.
- Attaching scripts to GameObjects and accessing their components.

### 5. Falling Obstacles & Time-Based Events
- Introduced a falling obstacle into the game environment.
- Created a dedicated C# script to control the obstacle's falling behaviour.
- Implemented a time-based trigger using Unity's `Time.time` property to make the obstacle fall after a specified time interval.

**What I Learned:**
- Working with Unity's `Time.time` property.
- Implementing time-based events in game development.
- Controlling GameObject behaviour through C# scripts.
- Creating dynamic obstacles to introduce challenges into gameplay.

*More updates will be added as development progresses.*