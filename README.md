# Nebula Phantoms

> A single-screen space shooter where you aim a turret at a growing swarm of ghosts and try to hold them off for 20 minutes before they fill the screen.

Name: Ömer Efe Harbili · Student No: 240404047 · GitHub: Birrefe
Unity version: 6000.6.5
Figma board: https://www.figma.com/design/NUzHz1XNoYMIBZlTNMN46Q

## 1. Concept

Nebula Phantoms is a 2D static-screen shooter set in deep space. The player controls a turret at the bottom of the screen and shoots ghosts that keep drifting in from the edges. The swarm grows bigger and faster over time. The goal is to survive for 20 minutes before the ghosts fill the screen.

## 2. Core Mechanic

- **The player:** aims the turret with the mouse and clicks to shoot the ghosts drifting across the screen.
- **Win when:** the player survives for 20 minutes (the timer reaches 00:00).
- **Lose when:** the Swarm Meter reaches 100%, which means the screen is full of ghosts.

## 3. Controls

| Key / Input | Action |
|-------------|--------|
| Mouse move  | Aim the turret |
| Left click  | Shoot |
| ESC         | Pause |

## 4. UI Vision

- **Feel:** dark, tense and spacey, but always easy to read. The background stays deep purple, while the important things (the timer, the Swarm Meter and the main buttons) stand out in bright lime.
- **Inspirations:**
  - *Vampire Survivors:* a big survival timer at the top centre and a minimal HUD that keeps the screen clear for the action.
  - *Pac-Man Championship Edition DX:* glowing neon ghosts on a dark background, a big centre timer and a readable score.
  - *Geometry Wars:* a score that stays readable even when the screen is full of enemies and effects.
  - *Balatro:* chunky, colourful main menu buttons in a row inside a dark tray, with a thick bottom edge and a highlighted main button.
- **How the UI helps the player:** at a glance the player can see how much time is left, how close the swarm is to filling the screen (the Swarm Meter shakes and flashes when it is in danger) and their current score.

## 5. Style Guide

| Item | Value |
|------|-------|
| Font(s) | Orbitron (titles, buttons), Exo 2 (body) |
| Colours | #291A44 (background), #4F168A (panels), #8800B6 (buttons), #B5D02B (main button / accent), #BBFF50 (title), #FFFFFF (text) |
| Button style | Balatro-style: buttons sit side by side in a dark tray at the bottom of the screen; rounded, 9-sliced, solid fill with a thick darker bottom edge in the button's own colour; main action (Play, Resume, Restart) is bigger, lime with dark purple text and a light outline; other buttons are purple with white text |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure

Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/


- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Menu_Background.png`, `MainMenu.cs`)

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|--------|--------------|---------|--------|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Breathing title, ghost background, Play, Settings, Quit | Game, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game HUD | Survival timer, score, Swarm Meter, Pause button | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Result ("Swarm Survived" / "Overrun"), time survived, score, Restart, Main Menu | Game, Main Menu | Wireframed |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|-------|--------|---------|---------|--------|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Main Menu buttons | Lift up | Mouse hover | DOAnchorPosY | Done |
| 4 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 5 | Score text | Pop | A ghost is destroyed | DOPunchScale | Planned |
| 6 | Swarm Meter | Shake and flash | Meter goes above 75% | DOShakeAnchorPos, DOColor | Planned |
| 7 | Pause panel | Slide in from the top | ESC / Pause button | DOAnchorPosY | Planned |
| 8 | Game Over / Win panel | Scale in + fade | Game ends | DOScale, DOFade | Planned |
| 9 | Splash logo | Scale up + fade in | Scene start | DOScale, DOFade | DOne |
| 10 | Splash screen | Fade out, then Main Menu | Bar is full | DOFade | Done |
| 11 | Settings panel | Pop + fade in, faster on close | Settings / Back button | DOScale, DOFade | Done |

## 9. Playtest

(Filled in class on 17 December.)

- Tester: Ecem Nur Burgu	
- What confused them: No shooting hint; the start was too slow.
- What they liked: The juicy menu buttons and the skill cards.
- What I changed after the test: Added a controls hint, ghost waves and rebalanced the difficulty.
------------------
- Tester: Doruk Kaya
- What confused them: Added a controls hint, ghost waves and rebalanced the difficulty.
- What they liked: The ghost visuals and the wave banner.
- What I changed after the test: Added a "MOUSE 1 to shoot" hint and moved skills to higher scores.
------------------
- Tester: Belensu Sanin
- What confused them: The game felt too easy after a few skills.
- What they liked: The Balatro-style buttons and the sounds.
- What I changed after the test: Made later waves tougher and the Swarm Meter fill faster.

## 10. AI Use

- Claude helped me Sound, Images, How to add DOTween effects, Readme structure. 

## 11. Credits & Licences

- DOTween by Demigiant (free version)
- TextMesh Pro by Unity
