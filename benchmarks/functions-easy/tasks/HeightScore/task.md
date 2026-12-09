Implement `Scoring.HeightScore(int meters, int combo)`, the points for reaching a height.

- Base points: `meters * 7`. Zero or negative meters give 0 points.
- Combo multiplier: combo below 5 → ×1; 5 to 9 → ×1.5; 10 to 19 → ×2; 20 or more → ×3. A negative combo counts as 0.
- Round the result **down** to a whole number.
- The score never goes above 99,999.

Examples: (12, 0) → 84, (3, 5) → 31, (10, 20) → 210.
