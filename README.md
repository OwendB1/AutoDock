# AutoDock

Automatic connector docking and terrain landing for Space Engineers 1. Press **Ctrl+P** once to preview connector pairs, then again to start docking. Use **Ctrl+Up/Down** to select a pair, **Alt+Up/Down** to select a ship connector, and **Ctrl+R** to cycle the lock rotation in 45-degree steps. **Alt+P** previews and starts automatic landing. All bindings can be changed in plugin settings.

The preview orientation stays fixed relative to the target connector as your ship moves. Starting docking saves the selected lock rotation for that world, controlled grid, and local/target connector combination, including across restarts and cancelled attempts. Preview changes only replace the saved choice when you start another docking procedure. The displayed lock rotation is the connector roll step, from 0 to 315 degrees.

While controlling a cockpit or ship controller, a subtle HUD hint appears when a compatible connector pair is within docking range. It shows your configured keybind, then changes to start/rotate or cancel hints during preview and flight. Hints respect the game's control-hints setting and hide in menus and with the HUD.

Report bugs through [GitHub issues](https://github.com/OwendB1/AutoDock/issues), including the plugin log and reproduction steps.

## Development

- Build: `dotnet build` (on Linux only `net10.0` is built, on Windows also `net48`).
- Tests: `dotnet run --project Tests/ThrustControlChecks.csproj`.
- Game path: `Bin64` is detected from Steam. To override it, create `Directory.Build.props.user` (not committed) with `<Project><PropertyGroup><Bin64>...</Bin64></PropertyGroup></Project>`.
- Testing in game: add the repository as a Pulsar development folder (start Pulsar with `-sources`, Sources button, `AutoDock.xml`), so Pulsar compiles it from source. Setting `<Pulsar>` in `Directory.Build.props.user` makes each build copy the DLL into Pulsar's `Local` folder instead. Don't use both at once.
- Plugin version: `Version.Build.props`. Hub registration: `AutoDock.xml`.
- Private game members are accessed directly instead of through reflection. To publicize another game assembly, add it to both `ClientPlugin/GameAssembliesToPublicize.cs` (used by Pulsar) and the `Publicize` items in `ClientPlugin/ClientPlugin.csproj` (used by local builds).

Started from [CometWorks/client-plugin-template](https://github.com/CometWorks/client-plugin-template).
