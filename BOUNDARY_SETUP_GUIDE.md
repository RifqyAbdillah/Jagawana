# Arena Boundary Setup Guide

## Overview
All three characters (Player, Hunter, and Animal) now have boundary checking implemented to keep them within the arena bounds.

## Scripts Updated
1. **animal.cs** - Already had boundary system, added `boundaryPushForce` parameter
2. **Hunter.cs** - Added boundary checking with arena center and size parameters
3. **Player.cs** - Added boundary checking with arena center and size parameters

## Configuration Steps

### For Each Character (Player, Hunter, Animal)

1. **Select the character GameObject in the Scene**
   - Player
   - Hunter  
   - Animal

2. **In the Inspector, find the script component** (Player, Hunter, or animal)

3. **Configure Arena Boundaries section:**
   - **Arena Center** (Vector3): The center point of your arena
     - Default: (0, 0, 0)
     - Example: If your arena is in the middle of the map, use (0, 0, 0)
   
   - **Arena Size** (Vector3): The dimensions of your arena
     - Default: (20, 0, 20)
     - Example: 
       - X = 20 means the arena extends 10 units left and 10 units right from center
       - Z = 20 means the arena extends 10 units forward and 10 units backward from center
       - Y = 0 (not used for boundaries)

### Example Configuration

If your arena is a 40x40 unit square centered at (0, 0, 0):
```
Arena Center: (0, 0, 0)
Arena Size: (40, 0, 40)
```

This creates boundaries at:
- X range: -20 to 20
- Z range: -20 to 20

### Visualization

The **animal.cs** script has a Gizmo drawer that shows the arena boundaries in the Editor:
- Select an Animal GameObject
- In the Scene view, you'll see a yellow wireframe cube showing the arena limits
- This helps you visualize and adjust the boundaries

## How It Works

- **Player**: When hitting a boundary, movement is blocked (clamped to the boundary)
- **Hunter**: When hitting a boundary, it picks a new wandering direction
- **Animal**: When hitting a boundary, it picks a new movement direction away from the boundary

## Tips

1. **Make sure all three characters use the SAME Arena Center and Arena Size** for consistent boundaries
2. **Adjust the size based on your terrain** - measure your playable area and use those dimensions
3. **Test in-game** - run the game and verify all characters stay within bounds
4. **Use the Gizmo visualization** - select any Animal to see the boundary box in the editor

## Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Character exits arena | Verify Arena Center and Arena Size match your actual arena |
| Boundaries too small | Increase Arena Size values |
| Boundaries too large | Decrease Arena Size values |
| Uneven boundaries | Check Arena Center is correctly positioned |

---
**Last Updated**: November 11, 2025
