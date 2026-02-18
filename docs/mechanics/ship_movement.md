# Ship Movement in the Duren System

## Simplified Vector Movement System

Ship movement in the Duren System uses a simplified coordinate-based system designed for strategic gameplay rather than realistic physics simulation.

## Coordinate System

### Static Grid Layout

The Duren System operates on a simple **X,Y coordinate grid** where:

* Each major point of interest has **fixed, static coordinates**
* No complex orbital mechanics or gravitational effects
* All celestial bodies remain in their designated positions
* Movement is turn-based and predictable

### System Layout

```
Duren System Coordinates (Example)
                Y
                |
    Orbus      +15,+8
        |       |
--------+-------+------- X
        |       |
              0,0 (Duren Star)
                |
            Varae +5,-30
```

### Special Region: Duren's Belt

**Duren's Belt** is the only dynamic region:

* Defined as a **ring area** around the central star
* Has inner radius, outer radius, and variable width
* Contains **multiple points of interest** within the ring zone
* Individual asteroids and mining claims can be positioned anywhere within the belt boundaries
* Belt coordinates: Ring from radius 35-45 with center at (0,0)

## Movement Mechanics

### Vector Rally System

Ship movement follows a **vector rally** approach:

1. **Current Velocity**: Each ship has a velocity vector (Vx, Vy)
2. **Thrust Adjustments**: Each turn, you can adjust your velocity by:
   * **±1 in X direction** (horizontal thrust)
   * **±1 in Y direction** (vertical thrust)
   * **Both X and Y** simultaneously (diagonal thrust)

### Movement Examples

```
Current position: (10, 5)
Current velocity: (2, -1)

Turn 1 Options:
- No thrust: Move to (12, 4) with velocity (2, -1)
- +X thrust: Move to (13, 4) with velocity (3, -1)
- -Y thrust: Move to (12, 5) with velocity (2, 0)
- +X,-Y thrust: Move to (13, 5) with velocity (3, 0)
```

### Fuel Consumption

Each thrust maneuver consumes fuel based on **ship type**:

#### Fuel Costs by Ship Category

| Ship Type | No Thrust | Single Axis (+/-1) | Dual Axis (±1,±1) |
|-----------|-----------|-------------------|-------------------|
| **Fighter** | 0 | 1 fuel | 2 fuel |
| **Freighter** | 0 | 2 fuel | 3 fuel |
| **Hauler** | 0 | 3 fuel | 4 fuel |
| **Miner** | 0 | 2 fuel | 3 fuel |
| **Heavy** | 0 | 4 fuel | 6 fuel |

#### Advanced Ship Variations

* **Efficient Engines**: -1 fuel cost (minimum 0)
* **Overcharged Thrusters**: +1 fuel cost, can thrust ±2 instead of ±1
* **Fuel Saver Mode**: Half fuel cost, but only ±1 every other turn

## Strategic Implications

### Planning Your Route

* **Fuel Budget**: Calculate total fuel needed for your journey
* **Momentum Management**: Use existing velocity to coast efficiently
* **Course Corrections**: Minor adjustments are cheaper than major direction changes
* **Emergency Reserves**: Always maintain fuel for unexpected maneuvers

### Efficient Travel Patterns

1. **Direct Route**: Build velocity toward destination, then brake
2. **Curved Approach**: Use momentum to arc around obstacles
3. **Drift Coast**: Accelerate early, then coast to save fuel
4. **Emergency Stop**: Full reverse thrust to halt quickly (expensive)

### Example Journey: Varae to Orbus

```
Start: Varae (5, -30) → Target: Orbus (15, 8)
Distance: 10 X, 38 Y (total 38 grid units)

Efficient Route:
Turn 1: +X,+Y thrust → velocity (1,1)
Turn 2: +X,+Y thrust → velocity (2,2)
Turn 3: +X,+Y thrust → velocity (3,3)
...continue building velocity...
Mid-journey: Coast with high velocity
...approach target...
Final turns: Reverse thrust to slow down
```

## Navigation Tools

### Ship Computer Functions

* **Route Calculator**: Plots fuel-efficient paths to destinations
* **Velocity Predictor**: Shows future position based on current velocity
* **Fuel Estimator**: Calculates fuel requirements for planned routes
* **Hazard Avoidance**: Warns of collisions with static objects

### Manual Control

Experienced pilots can:
* **Override autopilot** for custom maneuvers
* **Slingshot around objects** using gravity-assist-style momentum
* **Intercept moving targets** by predicting future positions
* **Emergency maneuvers** for threat avoidance

## Duren's Belt Special Rules

### Mining Operations

* Ships can position themselves anywhere within the belt ring
* **Claim jumping**: Moving to another player's mining coordinates
* **Asteroid drift**: Belt objects may slowly shift position over time
* **Debris fields**: Areas with movement penalties or fuel costs

### Navigation Hazards

* **Density zones**: Areas requiring reduced velocity (forced braking)
* **Clear channels**: Pre-mapped safe routes through the belt
* **Sensor shadows**: Areas where ship detection is reduced
* **Emergency beacons**: Fixed navigation aids within the belt

## Combat Implications

### Pursuit and Evasion

* **Intercept courses**: Predicting enemy movement to close distance
* **Evasive maneuvers**: Using unpredictable velocity changes
* **Fuel warfare**: Forcing enemies to waste fuel on maneuvers
* **Positioning**: Using velocity to maintain optimal weapon ranges

### Tactical Considerations

* **Energy management**: Balancing fuel use between movement and weapons
* **Momentum advantage**: Using high velocity for hit-and-run attacks
* **Static defense**: Positioning near fixed installations
* **Formation flying**: Coordinated movement of multiple ships

---

> **Note**: This simplified system prioritizes strategic decision-making and fuel management over realistic physics simulation, making it more accessible while maintaining tactical depth. 