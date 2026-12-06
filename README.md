# RPGStatsOwO

<img width="2560" height="1063" alt="image" src="https://github.com/user-attachments/assets/3f6fabea-e35f-4440-8501-121e21224bb5" />


Dynamic profile settings per Character on BombRush Cyberfunk.

# **BepInEx Configuration Manager and r2modman are required !!!** (ThunderStore Mod Manager compatibility coming soon)

---

This is a new way of sorting and giving personality to your characters via their settings !

Think **BunchOfEmotes**, **NewTrix**, **MovementPlus**, **BoostColors**, **WallPlant**, **AcidDrop**, **WoodzMovementTweaks**, **HarderCharge, NoBoost,** etc. and ALL of their settings, you name it!
Every character can have their own animations, tricks, physics, etc., on the spot!

With this you can now assign and use specific profiles anytime to each one of your characters ! Basically every hot-swappable (mid-game) Configuration Manager setting can work (even future ones).

## —————————————WHAT IS IT?

*I always wanted BRC to have RPG elements, so I wanted to start somewhere.*

With the mod, **every setting** you tweak **on the Configuration Manager** can now **stick *forever* to the character** you are using (by auto-creating a **.json** "profile" on the **Stats folder** for it).

A "**Sync Global Settings**" function is needed for the mod so **if you want to perform changes** **out** of your character on the Config Manager to **ALL GAME** and to **ALL CHARACTERS** like always, you can do it too.

---

## **———————————<u>DO A BACK UP OF YOUR CONFIGS BEFORE HAND !!!</u><br>———————————<u>DO A BACK UP OF YOUR CONFIGS BEFORE HAND !!!</u>**

**Copying** all the **.cfg** of your "config" in **another place** will suffice just in case.

**The location of your configs is: *C:\Users\xxx\AppData\Roaming\r2modmanPlus-local\BombRushCyberfunk\profiles\your profile name\BepInEx\config***

![Temjin GIF](https://ia803207.us.archive.org/34/items/29g-2g-942_202601/29g2g9h35h53.png)

---

### ——————— UPDATE INSTRUCTIONS:
**-Replace the old .dll file with the new one.**

### ——————— INSTALL:

**-Drop the folder** of the plugin into your **plugins folder in BepInEx. That's it!**

-**<u>BepInEx Configuration Manager</u> + r2modman is needed and obligatory to have.**

### —————————————— <u>INSTRUCTIONS OF USE:</u>

Lets say you want to give your selected character (vanilla or custom) a **crazy WallPlant jump upwards**, but not affect all your baseline settings you already have.

1. With your character selected **press F1 to open Config Manager**.

2. Search for **RPGStats**.

![rpgstatsowo tutorial1](https://ia601707.us.archive.org/21/items/9249g-249g/9249g249g.png)

3. **<u>Clear the Cache of any recent changes that might be floating on the temp cache</u>. <u>IMPORTANT</u>. !!!**

![Temjin GIF](https://archive.org/download/777h-7/777h7.png)

4. Turn **Auto-Save** Character Profiles **ON**.

![Temjin GIF](https://dn721804.ca.archive.org/0/items/9249g-249g/053u0530u.png)

5. Look for your mod you want to tweak. In this case **WallPlant**, and look for the setting, in this case: **Jump Force**.

6. Set it to a noticeable number just for testing. **Like = 30**.

![Temjin GIF](https://ia601709.us.archive.org/4/items/image-64u/Image64u.png)

7. You can check on both the **Log** and the **Stats** folder that a new **.json** has been created with your character profile!

![Temjin GIF](https://archive.org/download/t3883t/t3883t.png)

![Temjin GIF](https://archive.org/download/jgi2jgi2j4g/jgi2jgi2j4g.png)

![Temjin GIF](https://ia601601.us.archive.org/27/items/jgi2jgi2j4g/ig1igi41.png)

8. Now go ahead and turn **OFF** the **Auto-Save** if you are **done doing changes** to your character.

![Temjin GIF](https://archive.org/download/wh6u4j64jw/wh6u4j64jw.png)

9. Now every time you choose that character (Cypher, CharacterSwap, etc.), it will automatically load their preferred settings!

<u>**! Yes you can make multiple tweaks too at the same save time of course !**</u>

TIP: Make sure to backup your customized profiles once in a while in an external location once they're perfect for you !!!

---
---

## ———————————————— GLOBAL SETTINGS FUNCTION (PLEASE READ):

While the mod is ON (Green background) you can edit settings all you want in a "sandbox" = the settings you had when starting the game are protected.

But lets say you want to do a **Global tweak** to **ALL CHARACTERS** and **ALL GAMEPLAY** like always originally.

Thing is: the RPGStats mod "protects" the initial setting when you first run the game to avoid accidental tweaks (something i hated on the original version + also needed for the mod to have a "default" to come back on non-profiled characters), so now, same as your character profiles, you must "save" any global settings <u>consciously</u>.

Lets say you want to tweak the **RunSpeed** to **all characters,** or tweak **something general** like the **FOV** or whatever.

1. Press **F1** to open **Config Manager.**

2. Look for **RPGStats**.

3. **Clear Cache** <u>of any floating settings that might be on the temp cache.</u><u> **IMPORTANT**</u>

![Temjin GIF](https://archive.org/download/777h-7/777h7.png)

4. **<u>Make sure</u>** **<u>Auto-Save</u>** Character Profiles is **<u>OFF</u>** to avoid setting the global setting to the character you using.

![Temjin GIF](https://ia601701.us.archive.org/8/items/ta-4-wt-4-w/TA4WT4W.png)

5. **Change the global setting you want**, in this example "**RunSpeed**" and/or the "**FOV**".

![Temjin GIF](https://ia600403.us.archive.org/15/items/35hh-35h/35hh35h.png)

6. **Go Back to RPGStatsOwO** and **Press** and **Confirm "SYNC GLOBAL SETTINGS"**. Its gonna take a few seconds to add your changes to the .cfg files directly.

![Temjin GIF](https://images.gamebanana.com/static/img/mascots/detective.png)

7. Thats it! Make sure to **check** the **BepInEx log** to confirm the mod change has been set globally (this means your .cfg has been changed too).

![Temjin GIF](https://ia902802.us.archive.org/24/items/9g-294g_202605/9g294g.png)

*If you don't do this while having the RPGStats mod on, the *RunSpeed* or the *FOV* will snap back over and over to the old setting every time you change charas because it's getting carried by the character/mod as a baseline setting.

---

## ———————————————— PLEASE NOTE AND TIPS:

1. THE OLD WAY OF CHANGING GENERAL GAME SETTINGS ON **R2MODMAN** (bf starting the game) IS **STILL WORKING THE SAME** AND **IS YOUR BEST WAY TO CHANGING YOUR <u>*GENERAL*</u>** *"Baseline"* **SETTINGS** OF THE GAME **without extra steps**.

![Temjin GIF](https://ia601707.us.archive.org/27/items/9t-429t-2/9t429t2.png)

1.5 AND! CHANGING GENERAL GAME SETTINGS ON THE SPLASHSCREEN / MAIN MENU <u>ALSO</u> IS ANOTHER WAY OF CHANGING THE SETTINGS THE GLOBAL WAY. SINCE THE MAIN MENU IS NOT A STAGE, ALL THE SETTINGS CHANGED HERE ARE GONNA BE GLOBALLY CHANGED ON THE SPOT TOO!.
![Temjin GIF](https://ia600608.us.archive.org/3/items/q-93-y-93-q-5/Q93Y93Q5.png)

2. **Settings that require full game restart** (Like WoodzMovement's gravity section, MovementPlus's Jump Height) **will not work/get ignored** for .json profiles as **the game will follow the initial setting of the r2modman** instead **and stick to it until restart**. You will have to still pre-set a global setting for those two until they become hot-swappable in their own mods.

3. The mod "blocks" out of .json-profiles-savings a list of known configurations that are not Player-Oriented to prevent showing settings bugs in your profiles and gameplay (if you accidentally leave AutoSave ON and tweak them). Also to keep your .json's cleaner and just with movement and visual/aesthetic Player-oriented stuff.
Also **you can add your own config blockings** to a field in the mod just if you want extra protection or **if you are clumsy with the AutoSave** function and if that config is not on the blocklist (think for new future mods, or mods i really haven't tried like BombRushCyberfunk_VR or stuff like that...).
**The list of blocked mods for profile .jsons is the following, which will** **not work for custom profiles for the above reasons:**
![Temjin GIF](https://ia600608.us.archive.org/15/items/screenshot-2026-01-07-161807/Screenshot%202026-01-07%20161807.png)
Consider that i made sure to allow the player-oriented settings of "com.desezerotapes.govegantexturemngr.cfg" and "com.desezerotapes.govegantexturemngr.lite.cfg" like **HarderCharge, NoBoost and DirtyTagging** to DO be **allowed on profiles**!.

4. (Possible future update) **Plan to add an alternative mod version to the downloads: "RPGStatsOwO Gang Edition"!. That build will not ignore CharacterWhitelist, so each character can "spawn" their respective gang if you set it correctly.**

5. You **have a profile** but want to **delete a setting?** Just **tweak the wanted setting over it** (the lazy way). If you want to cut a setting out of a .json i... recommend **starting a profile back again** cus figuring out .json scripting for editing might be a little complicated for some**.**

6. Extra tip: **Feel free to share, copy or add to your future .cbb's** the JSON profiles to include your preferred animations string names, physics or quirks for others to check out in-game!

7. If you using different BoostColors settings to different characters, consider that the og mod works with "window focus" refresh, so if its not showing at the moment, just switch to another window and back and it should update.

---

### ————— MODS CONFIRMED TO WORK ON CUSTOMIZATIONS FOR PROFILES!!!

MovementPlus*,
NewTrix§,
BoostColors†,
BunchOfEmotes,
InfiniteBoost,
AcidDrop,
WoodzMovementTweaks‡,
GoVeganUwU Texture and Play Manager,

### ————— **MODS I HAVEN'T TESTED REALLY BUT SHOULD BE CUSTOMIZABLES FOR PROFILES TOO** (as long as they can be edited mid-game originally they should)**:**

QuickTurn, Rebound, LedgeGrab, StayOnStyle, SoapShoes, etc.

### ————— **MODS CONFIRMED TO NOT WORK ON PROFILES CUS THEY INVOLVE GAME RESTART** (just pre-set them on r2mod!)**:**

StyleOnBack,
‡WoodzMovement's gravity section,
*MovementPlus's Jump Height,
§New Trix's names of tricks,
¶NewTrix's "on-foot overrides" toggles,

(cont. if i find more)

## —————————————— **KNOWN BUGS**

§**the name's of the tricks of NewTrix** are known bugs for profiles so no "names" of tricks of custom tricks per profiles working. Looks like the mod needs full restart iirc originally to show the new name correctly... so recommend to set those beforehand on r2modman (Just for the sake of it i just name them generic names [Bombrush Flip, Hyperfunk Flip, etc.] since all characters gonna share the trick name).

†**BoostColors**, its also buggy but works fine for profiles... the mod originally relies on constantly refreshing the new color so I preferred to half bypass it... so just consider the last color your last used character had, its the one that its going to get left as your default during gameplay. **The fix? Just customize the boost color of MORE characters to your liking so you have more options always switching up constantly!**.

¶NewTrix utilizes a function that if disabled/enabled before starting the game, will result in a frozen animation when trying to set a custom animation: boost ground tricks, air tricks, boost air tricks etc. will be susceptible to getting the bug. To fix when setting custom animations on characters, BOTH things, the base config (the one you set on r2modman) and your profile config should be having this "on-foot override" function On.

**Hard-closing the game** or going through a crash while auto-save on sometimes caused a bug that caused .jsons to corrupt (default values). This got fixed on the last update but just **try to avoid hard-closing your game** specially if the auto-save is on.

Users using **Thunderstore** instead of r2modman have reported **the mod not working** for them, so Ill try making a new build that can work with Thunderstore nicely.

---

Feel free to use the code or the functions for anything you want, no need to credit me!.
