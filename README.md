# NoMapAirbases

A mod for **Nuclear Option** that keeps airbases on the map while you fly and shows how many of their facilities are still working.

> [!NOTE]
> It only has visual effect thus can be used by any client without affecting anything on the server.

## Features

- **Airbases in flight** - airbases are shown on the maximized map while you are in an aircraft.
- **Facility status** - airbase tooltips show working/total counts for helipads, revetments, medium and heavy hangars; carrier tooltips do the same for ship hangars.
- **Color coding** - a row is white when everything works, warning-colored when some facilities are damaged, and gray when all of them are destroyed.
- **Destroyed buildings** - friendly destroyed buildings that can be repaired stay on the map as a cross mark instead of disappearing; the mark is replaced by the regular icon once the building is repaired.
- **CEV repairs** - friendly CEVs get a ring on the map and a line to the building they are repairing; the destroyed building's tooltip shows the time left and a progress ring.
- **Settings** - the MFD MAP screen gets a **REPAIRS** section with **CEV** and **BUILDING** toggles for CEV marks/lines and destroyed building marks; the stock AIRBASE toggle there now controls airbases in flight. All three are remembered between sessions and are also available in the BepInEx config (`ShowAirbases`, `ShowCevs`, `ShowBuildings`).

## Screenshots

Fully operational airbase:

![Full](./assets/full.png)

Damaged airbase:

![Damaged](./assets/damaged.png)

Destroyed airbase:

![Destroyed](./assets/destroyed.png)

CEV repair progress:

![Repair](./assets/repair.png)

Settings on the MFD MAP screen:

![Settings](./assets/mfd.png)
