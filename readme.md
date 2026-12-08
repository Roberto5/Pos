# Printer Monitoring

## Configuration

### Custom Data Projector

Each projector to be managed must have the following Custom Data:

```ini
[Printer]
name=printer1
;optional
step=2.5 ;2.5 for large blocks, 0.5 for small ones
type=axis ; axis or rotor
; optional XY limits for axis, expressed in steps
minXStep=2
maxXStep=12
minYStep=1
maxYStep=8
componentStockThreshold=10 ;component threshold below which the printer stops waiting, 0 disables
; piston and rotor speeds
rotorVelocityRPM=3
pistonWorkingVelocity=0.5
pistonHomingVelocity=1
triggerblock=<nameoftriggerblock> ; a block (or group) that will enabled when printer start
```

### Required Groups

| Field | Group Name |
| --- | --- |
| `pistonX` | `<name>_px` |
| `pistonY` | `<name>_py` |
| `pistonZ` | `<name>_pz` |
| `rotorX` | `<name>_rx` |

An additional group named `<name>` can contain welders, sensors, and lights.

### Custom Data Pistons

```ini
[Piston]
min=0
max=10
reverse=true ;inverts piston operation, useful if mounted in reverse
parallel=<name> ;the name of a parallel piston. the parallel piston will behave identically to this piston.
```

### Light States

| State | Meaning | Lights |
| --- | --- | --- |
| `stop` | Printer stopped; in `axis` mode, X/Y are at the center of the scanning area and Z at 0. | Off |
| `goHome` | Movement towards the initial position. | Flashing green |
| `start` | Operational state: checking position and monitoring construction. | Flashing yellow |
| `pause` | Actuator movement stopped by `pause()`. | Flashing blue |
| `error` | The `collision` command stops pistons, rotor, and welders; in `axis` mode saves the current Z level for recovery. | Fixed red |
| `waitForWelding` | Waiting for incomplete blocks detected on the grid to complete. | Flashing yellow |

### Name
The name must be unique, not contain brackets, `=`, or line breaks, and each printer must use a distinct grid. Printers without `name`, with duplicate names, or on the same grid are ignored and reported on the Programmable Block.

### Type

#### axis
Simple 3-axis printer. Home position has Z pistons at 0, while welding starts at maximum position. Pistons can be mounted in reverse using the `reverse` option.

#### rotor
The `rotor` type printer consists of a central X rotor, a radial Y piston, and a Z piston. The Y piston is controlled by a sensor that extends when a block is detected and retracts when none is detected. The script controls the Z piston, waits for a rotor turn, and then increases the step. This type only works with small grids.

### Projection Limits
The optional `minXStep`, `maxXStep`, `minYStep`, and `maxYStep` values apply only to `axis` printers. They represent counts of `step` increments from the completely retracted piston position (step `0`); if not specified, the scan uses the full行程. Values are limited to reachable ranges.

### Component Stock Threshold
The script monitors component levels. If one or more essential components for construction are below the `componentStockThreshold` level, the printer stops. Setting the value to `0` only stops the printer if a terminal block is incomplete.

## Commands

- `start <name>` starts monitoring the printer.
- `pause <name>` pauses monitoring.
- `stop <name>` stops monitoring and returns the printer to the home position.
- `nextz <name>` selects the next Z level of an `axis` printer.
- `prevz <name>` selects the previous Z level of an `axis` printer.
- `collision <name>` warns the script of a collision between the welder and the ship. Use this command in a sensor.

## Todo
- Improve LCD support in log
