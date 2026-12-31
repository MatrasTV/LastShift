# Last Shift

Wave after wave on Factory, roguelike style. Start with nothing, pick a gun, and choose a card after every wave. Your own gear is never at risk.

A mod for SPT 5.0.1. It has a client part and a server part, both in the same zip, and needs no other mods.

## What it does

- Adds **Last Shift** to the map select screen, next to Factory.
- Sends waves of scavs, PMCs and raiders after you, with a boss wave every fifth wave.
- Offers three cards after each wave: supplies or a survival perk, a new gun, and a damage perk, a curse or a mystery box.
- Has 141 guns, 36 perks and 5 curses, so runs turn out different.
- Keeps score, with your ten best runs saved.
- Lets you restart on the spot when you go down, without loading the map again.
- Has Prapor pay you in roubles for every run.

## Your character is safe

You go in without your own gear, and the server throws the result of the raid away. You don't lose or gain items, experience or health in a run. The only thing you keep is Prapor's pay.

## Installation

1. Close the game and the SPT server.
2. Download the zip.
3. Extract it into your SPT folder, the one with `EscapeFromTarkov.exe`.
4. Start SPT.

You need both parts:

- `BepInEx/plugins/VTTodorov-LastShift`
- `SPT_Runtime/user/mods/VTTodorov-LastShift`

To remove the mod, delete both folders. Your best scores are in `BepInEx/config/LastShift.scores.json`.

## How to play

1. Choose your PMC, then **Last Shift** on the map select screen, and start the raid.
2. Pick your first gun. Hold **1**, **2** or **3** for half a second to take a card.
3. Survive the wave. The next one comes 10 seconds after you pick a card.
4. After a boss wave you can hold **0** to leave alive, or pick a card and go on.

If you don't pick a card within 45 seconds, you get a random one. After a boss wave there is no time limit.

Your heals are refilled and improved after every wave, and they are always on the quick keys: **4** for health, **5** for heavy bleeds and **6** for the rest, such as a splint or Propital.

When you go down, hold **1** to restart or **2** to give up.

## Score and pay

You get points for kills, headshots, long shots, kills in a row, cleared waves and time survived. Clearing a wave without being hurt gives a bonus, and leaving alive adds 25%.

| How the run ends | Pay |
| --- | --- |
| You leave alive | 10 roubles per point |
| You go down, then restart or give up | 5 roubles per point |

The money comes in a message from Prapor. You have 30 days to collect it.

## Settings

Open **F12 → VTTodorov-LastShift**, or edit `BepInEx/config/com.vttodorov.lastshift.cfg`.

| Setting | Default | What it does |
| --- | --- | --- |
| Interface → Language | English | Choose English or Русский for the mod's interface and future payment messages. |
| Gameplay → Anti-camping | On | Apply the usual warning and damage for staying in one place. Turning it off clears the current penalty. |
| Gameplay → Clear bot bodies and weapons | On | Hide dead enemies and their leftover weapons at the start of the next wave. Ammo and heal drops keep their usual rules. |

Gun cards show the offered weapon when its icon is available. You can pick a card while the icon loads.

## Good to know

- Enemies can't be looted during a run, and there is no loot on the map. Some enemies drop ammo or heals instead.
- A new gun replaces the one you have.
- Magazines fill and empty instantly during a run.
- Every wave starts with full health: destroyed limbs, bleeds and fractures are healed too.
- You don't get hungry or thirsty.
- The two outside areas, the south yard and the loading area at Gate_o, are closed.
- The end screen says who or what killed you.
- If you see no enemy for a minute, all of them are marked through the walls until you see one.
- With anti-camping on, camping hurts. After 25 seconds around the same spot you get a warning, and 10 seconds later you start losing health, more and more until you get 7 meters away. A floor up or down counts too.
- A raid lasts up to 4 hours, so there is time for many runs.
- Closing the game in the middle of a run pays nothing.
- Normal Factory raids stay as they are.
- Made for single player. It has not been tested with Fika.
- Mods that change enemy spawns on Factory may get in the way.

## Reporting a problem

Set `Detailed = true` in `BepInEx/config/com.vttodorov.lastshift.cfg`, play until it happens again, and include `BepInEx/LogOutput.log` in your report.

## Building from source

You need the .NET 10 SDK and an SPT 5.0.1 installation that has been started at least once, because the first start creates `BepInEx/interop`.

```
dotnet msbuild LastShift.proj -p:SPTPath="C:\SPT"
```

This writes the zip to `release/`. To test the rules for score and perks:

```
dotnet run --project test/Rules.csproj
```

## Support

If you enjoy the mod, you can [support me with a donation](https://www.paypal.com/ncp/payment/BB5QCS8KAENM8). It is completely optional, and everyone gets the same mod either way.

## License

[MIT](LICENSE)
