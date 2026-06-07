# Sharp Shooter - Game Design Document

## 1. Game Idea

**Game Name:** Sharp Shooter
**Genre:** Top-Down Shooter
**Platform:** PC
**Target Audience:** Casual Players

### Description

Sharp Shooter is a top-down survival shooter where the player must survive waves of zombies for 30 seconds. Enemies spawn randomly and chase the player. The player must eliminate zombies while avoiding damage. Health pickups restore 20 health and can be used up to 3 times. If the player survives for 30 seconds, they win the game.

---

## 2. Core Mechanics

### Player

* Move using WASD
* Aim with mouse
* Shoot zombies
* Avoid enemy attacks

### Enemies

* Spawn randomly
* Follow the player
* Attack when close
* Die when health reaches 0

### Weapons

* Pistol
* Limited ammo

---

## 3. Player Loop

Start Game
↓
Move Around
↓
Find Enemies
↓
Shoot Enemies
↓
Increase Kill Count
↓
Collect Health
↓
Survive Longer
↓
Repeat

---

## 4. Enemy Loop

Spawn Enemy
↓
Detect Player
↓
Move Toward Player
↓
Attack Player
↓
Take Damage
↓
Die
↓
Respawn New Enemy

---

## 5. UI Screens

### Main Menu

* Play
* Settings
* Exit

### Gameplay UI

* Kills Counter
* Timer
* Health Bar

### Settings Menu

* Resume
* Restart
* Home

### Game Over Screen

* Restart
* Home

### Victory Screen

* Restart
* Home

---

## 6. Win Conditions

The player wins when:

* Survives for 30 seconds

---

## 7. Lose Conditions

The player loses when:

* Health reaches 0

---

## 8. Assets Needed

### Characters

* Player
* Zombie

### UI

* Play Button
* Settings Button
* Health Bar
* Kill Counter
* Restart Button
* Resume Button
* Exit Button
* Timer
* Home Button

### Audio

* Gameplay Background Music
* Gun Sound
* Zombie Sound
* Player Death Sound
* Victory Sound
* Game Over Sound
* Main Menu Music
* Button Click Sound

### Environment

* Gameplay Background
* Main Menu Background
* Obstacles

---

## 9. Development Roadmap

### Phase 1

✅ Player Movement
✅ Shooting
✅ Enemy Spawn

### Phase 2

⬜ Health System
⬜ Kill System
⬜ Timer System
⬜ UI

### Phase 3

⬜ Audio
⬜ Game Over Screen
⬜ Victory Screen

### Phase 4

⬜ Polish
⬜ Effects
⬜ Optimization

## Built With

- Unity
- C#

## Author

-Ravat Prince
