# Reusable Crate Load Plan

Assign differently weighted items to reusable crates while keeping handling groups separate and reporting items that exceed the entered capacity.

![Sample run from Reusable Crate Load Plan](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Enter the usable mass capacity in kilograms and a handling group for every item. Groups occupy separate crates. Within each group, the app processes the heaviest items first and chooses the tightest available crate that fits. This heuristic gives a reproducible load plan. Its constraints are item mass and handling group.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.
