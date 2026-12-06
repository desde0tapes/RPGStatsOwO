using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Reptile;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using Newtonsoft.Json;
using System.Reflection;

namespace RPGStatsOwO
{
    [BepInPlugin("com.brc.rpgstatsowo", "RPGStatsOwO", "2.7.3")]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance;
        public string StatsPath;
        public CharacterData CurrentData;
        public string CurrentCharName = "";

        public ConfigEntry<bool> MasterEnable;
        public ConfigEntry<bool> AllowSaving;
        public ConfigEntry<string> ExtraConfigsBlocklist;

        public ConfigEntry<Color> ActiveColor;
        public ConfigEntry<Color> RecordingColor;

        private object _cmInstance;
        private PropertyInfo _displayingProperty;
        private Texture2D _pixel;
        private Texture2D _blackTex;
        private float _timer;
        private GUIStyle _labelStyle;

        private bool _isLoading = false;
        private bool _baselineCaptured = false;
        private HashSet<ConfigEntryBase> _hookedEntries = new HashSet<ConfigEntryBase>();
        private Dictionary<ConfigEntryBase, object> _myPersonalBaseline = new Dictionary<ConfigEntryBase, object>();
        private HashSet<ConfigFile> _sandboxedFiles = new HashSet<ConfigFile>();

        private float _syncConfirmTimer = 0f;
        private bool _isConfirming = false;
        private HashSet<string> _blockedFilenames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Safety timer to prevent corruption during startup load
        private float _safetySaveTimer = 0f;

        private void Awake()
        {
            Instance = this;
            PopulateBlocklist();

            MasterEnable = Config.Bind("General Settings", "Enable RPGStatsOwO", true,
                "The main switch for the mod.\n\n" +
                "ON: Enables character-specific profiles.\n" +
                "OFF: Disabled. Changes save globally. (like the same always regular behaviour)\n\n" +
                "WARNING: Turning this OFF while you have unsaved changes may cause bugs like permeating stats to your current character. It is recommended to disable on r2modman instead + restart, or clear the cache/change to fresh character beforehand.");

            AllowSaving = Config.Bind("General Settings", "Auto-Save Character Profiles", false,
                "If ON: Values changes are automatically saved to the character's profile (Red Background).\n" +
                "If OFF: You can test settings without overwriting the profile or the default global settings (Green Background).");

            ExtraConfigsBlocklist = Config.Bind("General Settings", "Extra Configs Blocklist", "",
                "Add here separated by a comma the 'filename.cfg' of any configuration file you don't want it to be picked up by the RPGStats mod. " +
                "The mod doesn't and shouldn't receive settings from mods that are not Character/Player oriented (CharacterWhitelist, BombrushSFX, DayNightCycle, etc.), " +
                "so if one of yours it's giving you problems, add it here.");

            Config.Bind("General Settings", "Clear Temp Cache", false,
                new ConfigDescription("Clears any settings that are unsaved into an specific character. Usable beforehand if you want to just sync an specific global setting. \n(Note: This happens automatically when switching characters to prevent bugs).",
                null, new ConfigurationManagerAttributes { CustomDrawer = DrawClearCacheButton }));

            Config.Bind("General Settings", "Sync Recent Changes to Global", false,
                new ConfigDescription("Update the recent stats performed out of the character's profile and apply to the 'global settings' for the whole game. To use: Clear the temp cache first if needed, Make sure 'Auto-Save' is OFF, adjust your settings, then press this. Check log for details.",
                null, new ConfigurationManagerAttributes { CustomDrawer = DrawSyncButton }));

            ActiveColor = Config.Bind("Visual Indicators", "Mod Active Color", new Color(0f, 1f, 0f, 1f),
                new ConfigDescription("Mod is ON, Save is OFF.", null, new ConfigurationManagerAttributes { ShowAlpha = false }));

            RecordingColor = Config.Bind("Visual Indicators", "Auto-Save Recording Color", new Color(1f, 0f, 0f),
                new ConfigDescription("Mod is ON, Save is ON.", null, new ConfigurationManagerAttributes { ShowAlpha = false }));

            _pixel = new Texture2D(1, 1);

            _blackTex = new Texture2D(1, 1);
            _blackTex.SetPixel(0, 0, new Color(0, 0, 0, 0.75f));
            _blackTex.Apply();

            Harmony.CreateAndPatchAll(typeof(RPGPatches));
            StatsPath = Path.Combine(Paths.ConfigPath, "RPGStatsOwO", "Stats");
            if (!Directory.Exists(StatsPath)) Directory.CreateDirectory(StatsPath);
        }

        private void OnGUI()
        {
            if (IsManagerOpen() && MasterEnable.Value)
            {
                if (_labelStyle == null)
                {
                    _labelStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize = 14,
                        fontStyle = FontStyle.Bold,
                        alignment = TextAnchor.MiddleCenter,
                        richText = true
                    };
                }

                DrawAnimatedShroud();
                DrawStatusLabel();
            }
        }

        private bool IsManagerOpen()
        {
            if (_cmInstance == null)
            {
                var cmPlugin = BepInEx.Bootstrap.Chainloader.PluginInfos.Values
                    .FirstOrDefault(p => p.Metadata.GUID == "com.bepis.bepinex.configurationmanager");
                if (cmPlugin != null)
                {
                    _cmInstance = cmPlugin.Instance;
                    _displayingProperty = _cmInstance.GetType().GetProperty("DisplayingWindow");
                }
            }
            return (bool)(_displayingProperty?.GetValue(_cmInstance, null) ?? false);
        }

        private void DrawAnimatedShroud()
        {
            Color targetColor = AllowSaving.Value ? RecordingColor.Value : ActiveColor.Value;

            _timer += Time.unscaledDeltaTime * 0.25f;

            float pulse = (Mathf.Sin(_timer) + 1f) / 2f;
            targetColor.a = Mathf.Lerp(0.0f, 0.18f, pulse);

            _pixel.SetPixel(0, 0, targetColor);
            _pixel.Apply();

            GUI.depth = 200;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _pixel);
        }

        private void DrawStatusLabel()
        {
            GUI.depth = 199;

            string statusText = AllowSaving.Value
                ? $"<color=red>● PROFILE SAVING IS ON ●</color> <color=white>({CurrentCharName}.json)</color>"
                : "<color=#00FF00>○ RPG Stats is ON ○</color> <color=white>(READ-ONLY MODE)</color>";

            GUI.DrawTexture(new Rect(0, 0, Screen.width, 35), _blackTex);

            _labelStyle.normal.textColor = Color.black;
            GUI.Label(new Rect(1, 1, Screen.width, 35), statusText, _labelStyle);

            _labelStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(0, 0, Screen.width, 35), statusText, _labelStyle);
        }

        private void DrawClearCacheButton(ConfigEntryBase entry)
        {
            if (GUILayout.Button("CLEAR CACHE (Reload Profile)", GUILayout.ExpandWidth(true)))
            {
                if (!string.IsNullOrEmpty(CurrentCharName) && CurrentCharName != "NONE")
                {
                    Logger.LogMessage($"[RPGStatsOwO] Manual Cache Clear requested for {CurrentCharName}. Reverting unsaved changes...");
                    RequestLoad(CurrentCharName);
                }
            }
        }

        private void DrawSyncButton(ConfigEntryBase entry)
        {
            if (_isConfirming)
            {
                GUI.backgroundColor = Color.yellow;
                if (GUILayout.Button("CONFIRM: UPDATE MAIN CONFIG DEFAULTS?", GUILayout.ExpandWidth(true)))
                {
                    _isConfirming = false;
                    PerformSmartGlobalSync();
                }
                GUI.backgroundColor = Color.white;
                if (Time.realtimeSinceStartup > _syncConfirmTimer + 5f) _isConfirming = false;
            }
            else
            {
                if (GUILayout.Button("EXECUTE GLOBAL SYNC", GUILayout.ExpandWidth(true)))
                {
                    _isConfirming = true;
                    _syncConfirmTimer = Time.realtimeSinceStartup;
                }
            }
        }

        private void PerformSmartGlobalSync()
        {
            if (string.IsNullOrEmpty(CurrentCharName) || CurrentCharName == "NONE") return;

            Logger.LogMessage($"[RPGStatsOwO] Starting Smart Global Sync...");
            HashSet<ConfigFile> dirtyFiles = new HashSet<ConfigFile>();
            List<string> changedSettingsLog = new List<string>();
            int changesCount = 0;

            var entriesToCheck = new List<ConfigEntryBase>(_myPersonalBaseline.Keys);

            foreach (var entry in entriesToCheck)
            {
                string fileName = Path.GetFileName(entry.ConfigFile.ConfigFilePath);
                if (fileName.Equals("com.brc.rpgstatsowo.cfg", StringComparison.OrdinalIgnoreCase)) continue;

                // Skip BoostColors during global sync
                if (fileName.Equals("trpg.brc.boostcolors.cfg", StringComparison.OrdinalIgnoreCase)) continue;

                // Skip CharacterWhitelist during global sync
                if (fileName.Equals("CharacterWhitelist.cfg", StringComparison.OrdinalIgnoreCase)) continue;

                if (IsValueActiveInJson(entry)) continue;

                object currentVal = entry.BoxedValue;
                object baselineVal = _myPersonalBaseline[entry];

                if (currentVal.ToString() != baselineVal.ToString())
                {
                    _myPersonalBaseline[entry] = currentVal;
                    if (!dirtyFiles.Contains(entry.ConfigFile)) dirtyFiles.Add(entry.ConfigFile);

                    changedSettingsLog.Add($"{entry.Definition.Section}.{entry.Definition.Key}");
                    changesCount++;
                }
            }

            if (dirtyFiles.Count > 0)
            {
                foreach (var cfgFile in dirtyFiles) { cfgFile.Save(); }
                Logger.LogMessage($"[RPGStatsOwO] Sync Complete. Updated {changesCount} settings globally.");
                if (changesCount > 0)
                {
                    Logger.LogInfo($"[RPGStatsOwO] Modified Global Settings: {string.Join(", ", changedSettingsLog)}");
                }
            }
            else
            {
                Logger.LogMessage($"[RPGStatsOwO] Sync Skipped. No changes detected (or all changes were character-specific overrides).");
            }

            ApplyCharacterOverrides();
        }

        private bool IsValueActiveInJson(ConfigEntryBase entry)
        {
            if (CurrentData == null) return false;
            var pluginList = GameObject.FindObjectsOfType<BaseUnityPlugin>();
            foreach (var plugin in pluginList)
            {
                if (plugin.Config == entry.ConfigFile)
                {
                    string modGuid = plugin.Info.Metadata.GUID;
                    var modEntry = CurrentData.ModSettings.Find(m => m.GUID == modGuid);
                    if (modEntry != null)
                    {
                        var setting = modEntry.Settings.Find(s => s.Key == entry.Definition.Key && (string.IsNullOrEmpty(s.Section) || s.Section == entry.Definition.Section));
                        if (setting != null)
                        {
                            return setting.Value == entry.BoxedValue.ToString();
                        }
                    }
                    break;
                }
            }
            return false;
        }

        private void OnApplicationQuit()
        {
            AllowSaving.Value = false;
            if (_baselineCaptured) ResetToMyBaseline();
        }

        public void RequestLoad(string name)
        {
            if (!MasterEnable.Value || string.IsNullOrEmpty(name) || name == "NONE") return;
            StopAllCoroutines();
            StartCoroutine(DelayedLoad(name));
        }

        private IEnumerator DelayedLoad(string name)
        {
            _isLoading = true;

            // Block JSON writes for 5 seconds while loading starts
            _safetySaveTimer = Time.time + 5.0f;

            if (_baselineCaptured) ResetToMyBaseline();

            CurrentData = null;
            CurrentCharName = name;
            yield return new WaitForSeconds(1.5f);

            if (!_baselineCaptured) { CaptureMyConfigs(); _baselineCaptured = true; }

            string path = Path.Combine(StatsPath, $"{name}.json");
            bool isNew = true;
            if (File.Exists(path))
            {
                try
                {
                    CurrentData = JsonConvert.DeserializeObject<CharacterData>(File.ReadAllText(path));
                    isNew = false;
                }
                catch { CurrentData = null; }
            }
            if (CurrentData == null) CurrentData = new CharacterData { Name = name };

            ResetToMyBaseline();
            yield return new WaitForFixedUpdate();
            ApplyCharacterOverrides();

            yield return new WaitForSeconds(0.5f);
            _isLoading = false;

            if (isNew) Logger.LogMessage($"[RPGStatsOwO] Profile for {name} initialized (No file found, using defaults).");
            else Logger.LogMessage($"[RPGStatsOwO] Profile for {name} loaded/reloaded successfully!");
        }

        private void CaptureMyConfigs()
        {
            var pluginList = GameObject.FindObjectsOfType<BaseUnityPlugin>();
            foreach (var plugin in pluginList)
            {
                if (plugin == this || plugin.Config == null) continue;

                string fileName = Path.GetFileName(plugin.Config.ConfigFilePath);

                if (fileName.Equals("trpg.brc.boostcolors.cfg", StringComparison.OrdinalIgnoreCase)) continue;
                if (fileName.Equals("CharacterWhitelist.cfg", StringComparison.OrdinalIgnoreCase)) continue;

                if (!_sandboxedFiles.Contains(plugin.Config))
                {
                    plugin.Config.SaveOnConfigSet = false;
                    _sandboxedFiles.Add(plugin.Config);
                }
                foreach (var entry in plugin.Config.GetConfigEntries())
                {
                    if (!_myPersonalBaseline.ContainsKey(entry)) _myPersonalBaseline[entry] = entry.BoxedValue;
                }
            }
        }

        private void ResetToMyBaseline()
        {
            foreach (var kvp in _myPersonalBaseline)
            {
                try { kvp.Key.BoxedValue = kvp.Value; } catch { }
            }
        }

        private void ApplyCharacterOverrides()
        {
            var pluginList = GameObject.FindObjectsOfType<BaseUnityPlugin>();
            foreach (var plugin in pluginList)
            {
                if (plugin == this || plugin.Config == null) continue;
                string guid = plugin.Info.Metadata.GUID;
                foreach (var definition in plugin.Config.Keys)
                {
                    ConfigEntryBase entry = plugin.Config[definition];
                    if (IsEntryBlocked(entry)) continue;
                    if (!_hookedEntries.Contains(entry))
                    {
                        EventInfo eventInfo = entry.GetType().GetEvent("SettingChanged");
                        if (eventInfo != null)
                        {
                            EventHandler handler = (s, e) => OnExternalChanged(guid, entry);
                            eventInfo.AddEventHandler(entry, handler);
                            _hookedEntries.Add(entry);
                        }
                    }
                    if (CurrentData == null) continue;
                    var mod = CurrentData.ModSettings.Find(m => m.GUID == guid);

                    var setting = mod?.Settings.Find(s => s.Key == definition.Key && (string.IsNullOrEmpty(s.Section) || s.Section == definition.Section));

                    if (setting != null)
                    {
                        try
                        {
                            object val;
                            if (entry.SettingType.IsEnum)
                            {
                                val = Enum.Parse(entry.SettingType, setting.Value);
                            }
                            else
                            {
                                val = Convert.ChangeType(setting.Value, entry.SettingType, CultureInfo.InvariantCulture);
                            }
                            entry.BoxedValue = val;
                        }
                        catch { }
                    }
                }
            }
        }

        private void OnExternalChanged(string guid, ConfigEntryBase entry)
        {
            if (!MasterEnable.Value || !AllowSaving.Value) return;
            if (_isLoading || !_baselineCaptured || CurrentData == null) return;
            if (RPGPatches.GetPlayerName() != CurrentCharName) return;
            if (IsEntryBlocked(entry)) return;

            string valStr = entry.BoxedValue.ToString();
            var mod = CurrentData.ModSettings.Find(m => m.GUID == guid);
            if (mod == null) { mod = new ModEntry { GUID = guid }; CurrentData.ModSettings.Add(mod); }

            string section = entry.Definition.Section;
            string key = entry.Definition.Key;

            var setting = mod.Settings.Find(s => s.Key == key && (string.IsNullOrEmpty(s.Section) || s.Section == section));

            if (setting == null)
            {
                setting = new SettingEntry { Section = section, Key = key };
                mod.Settings.Add(setting);
            }
            else if (string.IsNullOrEmpty(setting.Section))
            {
                setting.Section = section;
            }

            if (setting.Value != valStr)
            {
                setting.Value = valStr;
                SaveCurrentData();
                Logger.LogInfo($"[RPGStatsOwO] [Profile: {CurrentCharName}] Updated {guid} ({section} - {key}) to: {valStr}");
            }
        }

        public void SaveCurrentData()
        {
            if (Time.time < _safetySaveTimer) return;

            if (CurrentData == null || _isLoading || !AllowSaving.Value) return;
            try { File.WriteAllText(Path.Combine(StatsPath, $"{CurrentCharName}.json"), JsonConvert.SerializeObject(CurrentData, Formatting.Indented)); } catch { }
        }

        private void PopulateBlocklist()
        {
            var list = new[] {
                "info.mariobluegloves.woodzcamera.cfg", "info.mariobluegloves.warperp.cfg",
                "org.lazyduchess.plugins.brc.bettertoilet.cfg", "VideoOnTV.cfg", "ACABmod.cfg", "BombRushCamera.cfg",
                "BombRushMP.Plugin.cfg", "BombRushRadio.cfg", "BRC_PostGameCharacters.cfg", "CarJack.Plugin.cfg",
                "CharacterWhitelist.cfg", "com.cspotcode.FasterLoadTimes.cfg", "com.Dragsun.Savestate.cfg",
                "com.dragsun.Shufleify.cfg", "com.Dragsun.Speedometer.cfg", "com.LazyDuchess.BRC.PhotoStorage.cfg",
                "com.LazyDuchess.BRC.ReplaySystem.cfg", "com.Viliger.PedsAreAlwaysVisible.cfg", "com.Yuri.GeoSaver.cfg",
                "CrewBoom.cfg", "DayNightCicle.cfg", "DynamicCamera.cfg", "FixPluginTypesSerialization.cfg",
                "fr.github.andylobjois.brc-dripremix.cfg", "goatgirl.CharacterSwapApp.cfg", "goatgirl.DynamicZoom.cfg",
                "goatgirl.MusicCurator.cfg", "goatgirl.NetRadio.cfg", "HideHud.cfg", "HookGenPatcher.cfg", "info.mariobluegloves.muteplayerp.cfg",
                "info.mariobluegloves.noshoes.cfg", "info.mariobluegloves.trickyclown.cfg", "info.mariobluegloves.woodzcamerap.cfg",
                "info.mariobluegloves.woodzgravity.cfg", "kade.bombrushsfx.cfg", "LuaEngine.cfg", "MapStation.Plugin.cfg",
                "moe.taw.BRC.FlyMode.cfg", "SkyboxScroller.cfg", "SlopChat.cfg", "SlopCrew.Plugin.cfg", "SlopCrewClient.cfg",
                "Speedometer.cfg", "TombRush.Plugin.cfg", "trpg.brc.chromacam.cfg", "trpg.brc.modlocalizer.cfg", "ZenModeAlpha.cfg",
                "com.desezerotapes.govegantexturemngr.cfg", "com.desezerotapes.govegantexturemngr.lite.cfg", "trpg.brc.moremap.cfg",
                "trpg.brc.boostcolors.cfg"
            };
            foreach (var s in list) _blockedFilenames.Add(s);
        }

        private bool IsEntryBlocked(ConfigEntryBase entry)
        {
            if (entry == null || entry.ConfigFile == null) return true;
            string fileName = Path.GetFileName(entry.ConfigFile.ConfigFilePath);

            if (fileName.Equals("com.brc.rpgstatsowo.cfg", StringComparison.OrdinalIgnoreCase)) return true;

            if (!string.IsNullOrEmpty(ExtraConfigsBlocklist.Value))
            {
                string[] extras = ExtraConfigsBlocklist.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string extra in extras)
                {
                    if (fileName.Equals(extra.Trim(), StringComparison.OrdinalIgnoreCase)) return true;
                }
            }

            if (_blockedFilenames.Contains(fileName))
            {
                if (fileName.Equals("trpg.brc.boostcolors.cfg", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (fileName.Equals("com.desezerotapes.govegantexturemngr.cfg", StringComparison.OrdinalIgnoreCase))
                {
                    if (entry.Definition.Section == "HarderCharge") return false;
                    if (entry.Definition.Section == "Visuals" && entry.Definition.Key == "NoBoostTrail") return false;
                    return true;
                }

                if (fileName.Equals("com.desezerotapes.govegantexturemngr.lite.cfg", StringComparison.OrdinalIgnoreCase))
                {
                    if (entry.Definition.Section == "Texture Pack" && entry.Definition.Key == "ActivePack") return true;
                    if (entry.Definition.Section == "Visuals" && entry.Definition.Key == "HideCypherSpot") return true;
                    return false;
                }

                return true;
            }
            return false;
        }

        public class CharacterData { public string Name; public List<ModEntry> ModSettings = new List<ModEntry>(); }
        public class ModEntry { public string GUID; public List<SettingEntry> Settings = new List<SettingEntry>(); }

        public class SettingEntry
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Section;
            public string Key;
            public string Value;
        }
    }

    public class ConfigurationManagerAttributes
    {
        public Action<ConfigEntryBase> CustomDrawer;
        public bool? ShowAlpha;
    }

    public static class RPGPatches
    {
        public static string GetPlayerName(Player player = null)
        {
            if (player == null) player = WorldHandler.instance?.GetCurrentPlayer();
            if (player == null) return "NONE";

            var trv = Traverse.Create(player);
            Characters c = Characters.NONE;
            try { c = trv.Field("character").GetValue<Characters>(); } catch { }
            string name = c.ToString();

            if (c == Characters.NONE || (int)c > 20)
            {
                var vis = trv.Field("characterVisual").GetValue<Component>();
                if (vis != null) name = vis.gameObject.name.Replace("(Clone)", "").Replace("Visuals", "").Replace("Visual", "").Trim();
            }
            return name;
        }

        [HarmonyPatch(typeof(Player), "SetCharacter")]
        [HarmonyPostfix]
        public static void Postfix(Player __instance)
        {
            if (Traverse.Create(__instance).Field("isAI").GetValue<bool>()) return;

            // Wait for CrewBoom async character streaming
            Plugin.Instance.StartCoroutine(WaitForCharacterLoad(__instance));
        }

        private static IEnumerator WaitForCharacterLoad(Player player)
        {
            string pName = GetPlayerName(player);
            float timeout = 10f; // Timeout guard against hangs

            // Wait while visual is still under Addressable streaming
            while ((string.IsNullOrEmpty(pName) || pName == "NONE" || pName.Contains("Streaming")) && timeout > 0)
            {
                yield return new WaitForSeconds(0.25f);
                timeout -= 0.25f;
                pName = GetPlayerName(player);
            }

            Plugin.Instance.RequestLoad(pName);
        }
    }
}