<p align="center">
  <img src="https://raw.githubusercontent.com/GTFO-Speedrunning/MedalsMod-Icons-Etc/refs/heads/main/banner.webp" alt="CarryItemMarker"/>
</p>

# Overview

This mod adds target times for you to beat, with four different Medals to earn depending on your performance!  
(Medal times are for `Any% - Glitchless`)

It does not change the game in any way besides adding UI.  
**The mod is _currently_ not usable for runs submitted to SRC!**

Make sure to check out the [GTFO Speedrun.com board](https://www.speedrun.com/GTFO).  
... and the rules section to precisely see what is needed for a valid submission if you're feeling like competing!  
(**THIS IS OPTIONAL!**)

## Medal Times

Medal times were set using the following design principles:

| Icon                                                                                                             | Medal        |                                                                                                                                                            |
|------------------------------------------------------------------------------------------------------------------|--------------|------------------------------------------------------------------------------------------------------------------------------------------------------------|
| ![Bronze Medal](https://github.com/GTFO-Speedrunning/MedalsMod-Icons-Etc/blob/main/32px/Bronze.png?raw=true)     | **Bronze**   | These times are easy to obtain and shouldn't pose much of a challenge, showing off the expected time for a clear without wasting time.                     |
| ![Silver Medal](https://github.com/GTFO-Speedrunning/MedalsMod-Icons-Etc/blob/main/32px/Silver.png?raw=true)     | **Silver**   | These times require players to pick up the pace and to always be progressing towards the objective. Knowledge of the level is required.                    |
| ![Gold Medal](https://github.com/GTFO-Speedrunning/MedalsMod-Icons-Etc/blob/main/32px/Gold.png?raw=true)         | **Gold**     | These times are very good, breaching into genuine speedrunning territory. They require a mix of good level knowledge and a higher pace.                    |
| ![Champion Medal](https://github.com/GTFO-Speedrunning/MedalsMod-Icons-Etc/blob/main/32px/Champion.png?raw=true) | **Champion** | These times are an incredible achievement, often being in competition with record runs. They require knowledge of speedrunning, the level and a clean run. |

## Custom Medals Leaderboard

A custom website to compete in a more casual manner is planned for the future.

> [!NOTE]  
> **This is currently still in development and should be ready in the near future.**  
> This will also be completely opt-in, no data is going to be sent by default!


## How to set medal times if you have prior runs.

If you know you've completed levels in a set amount of time you can manually add them to the mod by editing a text file which contains your saved times.

The mod saves all your times in a file located at `%appdata%\GTFOMedalsMod\medals.json`. Beware this file and folder may not be created if you haven't yet completed a run with MedalsMod active which means you have to manually create it.

The file structure is a json and has this structure: 

```json
{
    "R1A1": "02:36.497",
    "R1B1": "03:18.145",
    "R1B2": "05:57.407"
}
```

To add times, simply add another entry with the level name and time as shown. The time is `minutes:seconds.milliseconds`. If you don't know milliseconds simply put `000` instead.

> [!NOTE]  
> **The level "Tutorial"/"Training" is saved as "T" so `"T": "04:05.931"` is correct**

## Modded Rundown Support

Modded rundown developers are able to specify their own medal times and hints.  
The file `BepInEx/config/MedalsMod/MedalTargetTimes.json` is used to set the target times for the different medals.  
It consists of the levels name as the key, followed by the medal times (`Minutes:Seconds`) in descending order separated by a space; `Champion`, `Gold`, `Silver` and `Bronze`.  
(Minutes may be higher than 60 for longer levels)
```json
{
  "LevelName": "04:07 04:09 04:15 05:00"
}
```

### Hints

Additionally, you're able to set custom hints:  
Custom hints are stored in one file per language (`BepInEx/config/MedalsMod/Hints/English.json`), with each level holding one hint per medal:  
(Leave a hint set to `null` for it to stay empty in the UI)

```json
{
  "LevelName": {
    "Champion": "Jump through the window past the 2nd checkpoint (and either crouch or wiggle to get past)",
    "Gold": "Only kill enemies in your way until the second checkpoint door and deal with the rest there (try to kill 2 enemies)",
    "Silver": "Grab the ammo or tool refill after triggering the \"waiting audio\" for the alarm",
    "Bronze": null
  }
}
```

> [!NOTE]  
> Make sure to at least have the `English` hints set up, as those will be used as fallback if another language is selected but has not yet been translated to.


### Modded Saved Medals

For modded rundowns, your medal times are recorded ***inside the profile folder*** that you're using.  

> [!WARNING]  
> **Deleting a (modded rundown) profile is also going to delete your achieved medals!**  
> (This only applies if `MTFO` is installed in this profile!)

# Credits:

### Mod coding:

- Auri
- Tgb03

### Medal times:

- D4RKEVA
- Frosty
- RandomKenny
- Rayalot
- Tgb03
- AngryMaid

### Hints:

- D4RKEVA
- Frosty

### Translations:

- D4RKEVA: German
- AngryMaid: Russian

*(More/Remaining translations will be added soon™!)*
