# Dropped Implementation Ideas

This document tracks implementation ideas that have been deprioritized or dropped from the current development cycle.

## Economy System Features

### Economic Event Generator
- Create economic-events.json with potential random events
- Implement event probability distribution system
- Define economic impact of events on resources, markets, and routes
- Create event notification and response system

**Reason for deprioritization:** Core market functionality needs to be completed first. Will revisit after basic market simulation is working properly.

### Forward Contract Trading System
- Implement forward contract system for convoy trading
- Add convoy reputation system affecting price modifiers
- Create contract management and fulfillment tracking
- Build risk assessment for contract pricing

**Reason for deprioritization:** This feature depends on having a stable convoy system implementation. Focus should first be on core market mechanics.

### Price Forecasting System
- Implement algorithms for predicting resource price trends
- Create forecast accuracy variance based on available data
- Define information accessibility based on faction standing
- Develop visualization for market trends

**Reason for deprioritization:** This is an advanced feature that requires stable price simulation mechanics first. Will be considered after the core economy system is operational.

## Implementation Notes

These features are still valuable and may be reconsidered in future development cycles. The current focus is on:

1. Building a solid foundation for the market simulation system
2. Ensuring proper interfaces for all core components
3. Establishing a functioning resource management system
4. Creating a working economy simulation that can be integrated with the game

## Reference

These ideas were originally listed in the implementation plan document at `docs/architecture/implementation_plan.md` under sections:
- Section 6: Economic Event Generator
- Section 10: Convoy System Implementation (partial)
- Section 7: Price Forecasting System

Current implementation progress:
- ✅ Created proper interfaces for the Market and MarketManager components
- ✅ Aligned resource and trade route configurations
- ✅ Implemented basic market simulation mechanics
- ✅ Created convoy arrival/departure simulation
- ◻️ Still implementing resource management and availability tracking
- ◻️ Refining market simulation engine 