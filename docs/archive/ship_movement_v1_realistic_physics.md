# Ship Movement in the Duren System (Archived Version - Realistic Physics)

> **Archived**: This document represents the original realistic physics-based movement system.
> **Date Archived**: 2025-01-06
> **Reason**: Replaced with simplified vector-based movement system for better gameplay

## Vector-Based Physics

Ship movement in the Duren system follows realistic vector-based physics. Unlike many games with simplified movement, ships here obey Newton's laws of motion:

1. **Inertia**: Objects in motion remain in motion unless acted upon by a force
2. **Acceleration**: Force produces acceleration proportional to mass
3. **Equal and opposite reactions**: Thrust in one direction propels the ship in the opposite direction

## Practical Implications

### Acceleration and Deceleration

* Ships don't have a simple "speed" setting - they have **velocity vectors**
* To change direction, you must apply thrust to counteract your current velocity
* To stop, you must apply thrust in the opposite direction of travel
* **Critical concept**: If you accelerate toward a destination, you must decelerate for the second half of the journey

### Efficient Travel

The most fuel-efficient travel profile is:
1. Accelerate at maximum thrust for the first half of the journey
2. Rotate 180 degrees
3. Decelerate at maximum thrust for the second half
4. Arrive at destination with minimal velocity

### Orbital Mechanics

* Ships can enter orbit around celestial bodies
* Stable orbits require balancing velocity with gravitational pull
* Slingshot maneuvers can use a planet's gravity to gain velocity without fuel expenditure

### Practical Controls

* **Main Engine**: Provides forward thrust along the ship's axis
* **Maneuvering Thrusters**: Control rotation and minor lateral adjustments
* **Orientation**: Ships must rotate to align thrust with desired direction
* **Rotation**: Changing the ship's facing does not change its direction of travel

### Flight Computer Assistance

Most ships are equipped with flight computers that can:
* Calculate efficient burn times for acceleration/deceleration
* Maintain stable orbits
* Execute complex docking procedures
* Plot intercept courses

## Advanced Techniques

* **Flip and Burn**: The standard maneuver of accelerating, flipping, and decelerating
* **Gravity Assists**: Using planetary gravity to alter trajectory and gain velocity
* **Constant-Thrust Spirals**: Efficient way to change orbits with low thrust engines
* **Drift Approaches**: Conserving fuel by approaching with minimal deceleration 