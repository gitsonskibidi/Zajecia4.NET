# Monte Carlo PI Calculator

## Overview
Console application that calculates an approximation of PI using the Monte Carlo method in C#.

## Features
- Generates 1,000,000 random points in a unit square
- Calculates the ratio of points inside the inscribed circle
- Estimates PI value based on statistical distribution
- Saves results to a text file using StreamWriter
- Supports configurable output file path via command-line arguments

## Usage
```
dotnet run [output_path]
```

**Arguments:**
- `output_path` (optional): Path where results will be saved. Defaults to `wynik_pi.txt` in the current directory.

## Examples
```
dotnet run
dotnet run results/pi_output.txt
```

## Implementation Details
- Uses Monte Carlo method: generates random points (x, y) where 0 ≤ x, y ≤ 1
- Counts points where √(x² + y²) ≤ 1 (inside unit circle)
- Formula: PI ≈ 4 × (points_inside / total_points)
- Result includes estimated PI, actual PI, and difference for accuracy verification

## Output File Format
The generated file contains:
- Estimated value of PI (10 decimal places)
- Actual value of PI
- Difference between estimate and actual value

## Error Handling
- IOException: Handles file operation errors
- General exceptions: Catches unexpected runtime errors
