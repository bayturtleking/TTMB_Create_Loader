using BepInEx;
using BepInEx.Configuration;
using DM;
using Landfall.TABS;
using Landfall.TABS.AI;
using Landfall.TABS.UnitEditor;
using Landfall.TABS.Workshop;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using TFBGames;
using UnityEngine;
using UnityEngine.Events;
namespace ttmbcreate
{
    [Serializable]
    public class turtmodfyle
    {
        public string name;
        public itemdeff[] items;
    }
    [Serializable]
    public class turtextraa
    {
        public string part, feild, value;
    }
    [Serializable]
    public class itemdeff
    {
        public string kind, name, @base, color, model, move, projectile;
        public float cooldown, range, damage, size, rotx, roty, rotz, posx, posy, posz, power, up;
        public int amount;
        public turtextraa[] extras;
        public string rightwepon, leftwepon, abiltys, stickto, hidebody;
        public float hp, zoomyness, chonk, modelsize;
        public int cashmunny;
    }
    public class turtabilty : Move
    {
        public string move, projectile;
        public float power, up, damage;
        private GameObject projefab;
        private void Update()
        {
            if (move == "spaghetti")
                transform.root.localScale = new Vector3(power, transform.root.localScale.y, power);
        }
        private IEnumerator swingandpunch(DataHandler mydude, Rigidbody enemytorso, DataHandler enemydata, Vector3 towerd)
        {
            for (var ttt = 0f; ttt < 0.25f; ttt += Time.deltaTime)
            {
                foreach (var limbb in new Component[] { mydude.rightArm, mydude.rightHand })
                    if (limbb)
                        limbb.GetComponent<Rigidbody>().AddForce(towerd * 220f, ForceMode.Acceleration);
                yield return null;
            }
            if (!enemytorso || !enemydata)
                yield break;
            var enemyhp = enemydata.transform.root.GetComponentInChildren<HealthHandler>();
            if (!enemyhp)
                yield break;
            enemyhp.TakeDamage(damage, towerd, transform.root.GetComponent<Unit>(), DamageType.Blunt);
            enemytorso.AddForce(towerd * power + Vector3.up * up, ForceMode.Impulse);
        }
        private void shootproje(DataHandler mydude, Rigidbody enemytorso)
        {
            if (!projefab)
                projefab = ContentDatabase.Instance().LandfallContentDatabase.GetProjectiles().FirstOrDefault(onee => onee && onee.name.IndexOf(projectile, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!projefab)
                return;
            var spawnspott = mydude.torso.position + Vector3.up * up;
            var towerd = (enemytorso.position - spawnspott).normalized;
            var pewpew = Instantiate(projefab, spawnspott, Quaternion.LookRotation(towerd));
            var teamm = pewpew.GetComponent<TeamHolder>() ?? pewpew.AddComponent<TeamHolder>();
            teamm.team = mydude.team;
            teamm.spawner = transform.root.gameObject;
            teamm.target = enemytorso;
            var zoomer = pewpew.GetComponentInChildren<MoveTransform>();
            if (zoomer)
                zoomer.worldImpulse = towerd * power;
        }
        public override void DoMove(Rigidbody enemyweapon, Rigidbody enemytorso, DataHandler enemydata)
        {
            var mydude = transform.root.GetComponentInChildren<DataHandler>();
            if (!mydude || mydude.Dead || move == "spaghetti")
                return;
            if (move == "selfheal")
                mydude.health = Mathf.Min(mydude.health + power, mydude.maxHealth);
            else if (move == "teleport")
                transform.root.position += mydude.torso.transform.forward * power + Vector3.up * up;
            if (move == "selfheal" || move == "teleport" || !enemytorso || !enemydata || enemydata.team == mydude.team)
                return;
            var towerd = (enemytorso.position - mydude.torso.position).normalized;
            if (move == "punch")
                StartCoroutine(swingandpunch(mydude, enemytorso, enemydata, towerd));
            else if (move == "projectile")
                shootproje(mydude, enemytorso);
            else if (move == "forcepush")
                enemytorso.velocity = new Vector3(towerd.x, 0f, towerd.z).normalized * power;
            else
            {
                var whogoes = move == "launch" ? mydude : enemydata;
                var pushh = (move == "pull" ? -towerd : towerd) * power + Vector3.up * up;
                foreach (var onerigg in whogoes.transform.root.GetComponentsInChildren<Rigidbody>())
                    onerigg.AddForce(pushh, ForceMode.VelocityChange);
            }
        }
    }
    public class turtstickmodel : MonoBehaviour
    {
        public string stickto, color;
        public bool hidebody;
        private IEnumerator Start()
        {
            yield return null;
            var mydude = transform.root.GetComponentInChildren<DataHandler>();
            var myrendr = GetComponentInChildren<MeshRenderer>(true);
            if (!mydude || !myrendr)
                yield break;
            var bodyrendrz = transform.root.GetComponentsInChildren<Renderer>().Where(onee => (onee is SkinnedMeshRenderer || onee is MeshRenderer) && !onee.transform.IsChildOf(transform) && !onee.GetComponentInParent<Weapon>()).ToList();
            if (bodyrendrz.Count > 0)
            {
                var modelmtl = new Material(bodyrendrz[0].sharedMaterial) { mainTexture = null };
                if (ColorUtility.TryParseHtmlString(color, out var colr))
                    modelmtl.color = colr;
                myrendr.sharedMaterial = modelmtl;
            }
            if (hidebody)
                bodyrendrz.ForEach(onee => onee.enabled = false);
            var bodybitt = stickto == "head" ? mydude.head.transform : stickto == "hip" ? mydude.hip.transform : mydude.torso.transform;
            var keepspot = transform.localPosition;
            var keeprot = transform.localRotation;
            var keepsize = transform.localScale;
            transform.SetParent(bodybitt, false);
            transform.localPosition = keepspot;
            transform.localRotation = keeprot;
            transform.localScale = keepsize;
        }
    }
    public class turtonlyifequip : MonoBehaviour
    {
        private void Awake() => recheck();
        private void OnEnable() => recheck();
        private void recheck()
        {
            var equipped = transform.root.GetComponent<Unit>() != null;
            var myabilty = GetComponent<turtabilty>();
            var theventt = GetComponent<ConditionalEvent>();
            if (myabilty)
                myabilty.enabled = equipped;
            if (theventt)
                theventt.enabled = equipped;
        }
    }
    [BepInPlugin("bayturtleking.ttmbcreate", "TTMB Create", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private GameObject deadpool;
        private readonly List<GameObject> abilitythatsleep = new List<GameObject>();
        private ConfigEntry<KeyCode> openkeyy;
        private bool thatwindowoapen, readyy;
        private Rect whereaiwindow = new Rect(40f, 40f, 520f, 600f);
        private Vector2 scrol, scrolll;
        private string youtypewhat = "", saywhat = "", typedwep = "";
        private string[] wefoundfil = new string[0], wegotfil = new string[0];
        private void Awake() => openkeyy = Config.Bind("keys", "import menu", KeyCode.F7, "opens the menu where you can import .ttmb mod files");
        private void Update()
        {
            if (!Input.GetKeyDown(openkeyy.Value))
                return;
            thatwindowoapen = !thatwindowoapen;
            if (thatwindowoapen)
                lookfordownloads();
        }
        private void LateUpdate()
        {
            if (!thatwindowoapen)
                return;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        private void OnGUI()
        {
            if (thatwindowoapen)
                whereaiwindow = GUILayout.Window(738201, whereaiwindow, importwindoww, "TTMB Create");
        }
        private void importwindoww(int idd)
        {
            GUILayout.Label("TTMB create mods installed:");
            scrolll = GUILayout.BeginScrollView(scrolll);
            foreach (var onefil in wegotfil)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(Path.GetFileName(onefil));
                if (GUILayout.Button("remove it", GUILayout.Width(80f)))
                {
                    removethemodd(onefil);
                    GUIUtility.ExitGUI();
                }
                GUILayout.EndHorizontal();
            }
            if (wegotfil.Length == 0)
                GUILayout.Label("no ttmb create mods installed :(");
            GUILayout.EndScrollView();
            GUILayout.Label("Import TTMB create mod (from downloads)");
            scrol = GUILayout.BeginScrollView(scrol);
            foreach (var onefil in wefoundfil)
                if (GUILayout.Button(Path.GetFileName(onefil)))
                    immportmod(onefil);
            if (wefoundfil.Length == 0)
                GUILayout.Label("no .ttmb files there :(");
            GUILayout.EndScrollView();
            GUILayout.Label("or just paste the file path");
            youtypewhat = GUILayout.TextField(youtypewhat);
            if (GUILayout.Button("Import TTMB create mod"))
                immportmod(youtypewhat.Trim().Trim('"'));
            GUILayout.Label("tell the settings of a waepon (saves to Downloads)");
            typedwep = GUILayout.TextField(typedwep);
            if (GUILayout.Button("tell settings"))
                writefeilds(typedwep.Trim());
            GUILayout.Label(saywhat);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("reload it"))
                lookfordownloads();
            if (GUILayout.Button("CLOSE IT"))
                thatwindowoapen = false;
            GUILayout.EndHorizontal();
            GUI.DragWindow();
        }
        private static GameObject findwepon(string naem)
        {
            var allwepz = ContentDatabase.Instance().LandfallContentDatabase.GetWeapons().Where(onee => onee).ToList();
            return allwepz.FirstOrDefault(onee => onee.name.Equals(naem, StringComparison.OrdinalIgnoreCase)) ?? allwepz.FirstOrDefault(onee => onee.name.IndexOf(naem, StringComparison.OrdinalIgnoreCase) >= 0);
        }
        private static bool cansett(Type whattype) => whattype == typeof(float) || whattype == typeof(int) || whattype == typeof(bool) || whattype == typeof(string) || whattype == typeof(Vector3) || whattype.IsEnum;
        private static object turnintoo(string wordz, Type whattype)
        {
            if (whattype.IsEnum)
                return Enum.Parse(whattype, wordz, true);
            if (whattype != typeof(Vector3))
                return Convert.ChangeType(wordz, whattype, CultureInfo.InvariantCulture);
            var numz = wordz.Split(',').Select(onee => float.Parse(onee, CultureInfo.InvariantCulture)).ToArray();
            return new Vector3(numz[0], numz[1], numz[2]);
        }
        private static bool ispart(Type whattype, string bitt) => whattype != null && (whattype.Name.Equals(bitt, StringComparison.OrdinalIgnoreCase) || ispart(whattype.BaseType, bitt));
        private bool doextraz(GameObject thingg, itemdeff deffy)
        {
            var allgood = true;
            foreach (var extraa in deffy.extras ?? new turtextraa[0])
            {
                var foundit = false;
                try
                {
                    foreach (var compp in thingg.GetComponentsInChildren<Component>(true))
                    {
                        if (!compp || !string.IsNullOrEmpty(extraa.part) && !ispart(compp.GetType(), extraa.part))
                            continue;
                        var feildd = getanyfeild(compp.GetType(), extraa.feild);
                        if (feildd != null && cansett(feildd.FieldType))
                        {
                            feildd.SetValue(compp, turnintoo(extraa.value, feildd.FieldType));
                            foundit = true;
                            continue;
                        }
                        var propp = compp.GetType().GetProperty(extraa.feild, BindingFlags.Instance | BindingFlags.Public);
                        if (propp != null && propp.CanWrite && cansett(propp.PropertyType))
                        {
                            propp.SetValue(compp, turnintoo(extraa.value, propp.PropertyType), null);
                            foundit = true;
                        }
                    }
                }
                catch (Exception whybroke)
                {
                    Logger.LogWarning("bad value for " + extraa.feild + " :( " + whybroke.Message);
                    allgood = false;
                    continue;
                }
                if (!foundit)
                {
                    Logger.LogWarning("no find setting " + extraa.feild + " :(");
                    allgood = false;
                }
            }
            return allgood;
        }
        private void writefeilds(string naem)
        {
            if (!readyy)
            {
                saywhat = "game still loading, try again";
                return;
            }
            var thewep = naem.Length == 0 ? null : findwepon(naem);
            if (!thewep)
            {
                saywhat = "no find that weapon :(";
                return;
            }
            try
            {
                var thelines = new List<string> { "part | setting | value" };
                foreach (var compp in thewep.GetComponentsInChildren<Component>(true).Where(onee => onee))
                {
                    for (var whattype = compp.GetType(); whattype != null && whattype != typeof(MonoBehaviour) && whattype != typeof(Component); whattype = whattype.BaseType)
                        foreach (var feildd in whattype.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).Where(onee => cansett(onee.FieldType)))
                            thelines.Add(compp.GetType().Name + " | " + feildd.Name + " | " + Convert.ToString(feildd.GetValue(compp), CultureInfo.InvariantCulture));
                    if (compp is Rigidbody bodyy)
                        thelines.Add("Rigidbody | mass | " + bodyy.mass.ToString(CultureInfo.InvariantCulture));
                    if (compp is Transform formm)
                        thelines.Add("Transform | localScale | " + formm.localScale.x.ToString(CultureInfo.InvariantCulture) + "," + formm.localScale.y.ToString(CultureInfo.InvariantCulture) + "," + formm.localScale.z.ToString(CultureInfo.InvariantCulture));
                }
                var whereto = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", thewep.name + "_settings.txt");
                File.WriteAllLines(whereto, thelines.ToArray());
                saywhat = "saved " + Path.GetFileName(whereto);
            }
            catch (Exception whybroke)
            {
                Logger.LogWarning("THE DUMB LIST BROKEEEEEEEEEEEEEEE :( " + whybroke);
                saywhat = "the list thing broke somehow. check log";
            }
        }
        private void lookfordownloads()
        {
            var downloadz = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            wefoundfil = Directory.Exists(downloadz) ? Directory.GetFiles(downloadz, "*.ttmb").OrderByDescending(File.GetLastWriteTime).ToArray() : new string[0];
            wegotfil = Directory.GetFiles(Paths.PluginPath, "*.ttmb", SearchOption.AllDirectories);
        }
        private void removethemodd(string wherefil)
        {
            try
            {
                File.Delete(wherefil);
                saywhat = "removed it. restart the game";
            }
            catch (Exception whybroke)
            {
                Logger.LogWarning("no remove :( " + whybroke);
                saywhat = "remove fail. check log?";
            }
            lookfordownloads();
        }
        private void immportmod(string wherefil)
        {
            if (!readyy)
            {
                saywhat = "the game is still loadingggg";
                return;
            }
            if (!File.Exists(wherefil) || !wherefil.EndsWith(".ttmb", StringComparison.OrdinalIgnoreCase))
            {
                saywhat = "it has to be a .ttmb file";
                return;
            }
            try
            {
                var keepfolder = Path.Combine(Paths.PluginPath, "ttmbcreate");
                Directory.CreateDirectory(keepfolder);
                var keptfil = Path.Combine(keepfolder, Path.GetFileName(wherefil));
                if (!string.Equals(Path.GetFullPath(wherefil), Path.GetFullPath(keptfil), StringComparison.OrdinalIgnoreCase))
                    File.Copy(wherefil, keptfil, true);
                saywhat = loadthemodd(keptfil) ? "it imported! yay" : "load fail. check log?";
                lookfordownloads();
            }
            catch (Exception whybroke)
            {
                Logger.LogWarning("this ttmb import a brokeeee:  " + whybroke);
                saywhat = "import thing broke check the log";
            }
        }
        private IEnumerator Start()
        {
            while (ContentDatabase.Instance() == null)
                yield return null;
            deadpool = new GameObject("thattmbcreatemods");
            deadpool.SetActive(false);
            DontDestroyOnLoad(deadpool);
            foreach (var wherefil in Directory.GetFiles(Paths.PluginPath, "*.ttmb", SearchOption.AllDirectories))
                loadthemodd(wherefil);
            while (ServiceLocator.GetService<GlobalSettingsHandler>() == null)
                yield return null;
            abilitythatsleep.ForEach(onee => onee.SetActive(true));
            readyy = true;
        }
        private bool loadthemodd(string wherefil)
        {
            try
            {
                var allgood = true;
                var modnaem = JsonConvert.DeserializeObject<turtmodfyle>(File.ReadAllText(wherefil));
                var theunitz = new List<UnitBlueprint>();
                foreach (var deffy in modnaem.items.OrderBy(onee => onee.kind == "unit"))
                {
                    if (deffy.kind == "weapon")
                        allgood &= addwepon(modnaem.name, deffy);
                    else if (deffy.kind == "unit")
                        allgood &= addunitt(modnaem.name, deffy, theunitz);
                    else
                        allgood &= addabilty(modnaem.name, deffy);
                }
                if (theunitz.Count > 0)
                    makefacshun(modnaem.name, theunitz.ToArray());
                return allgood;
            }
            catch (Exception whybroke)
            {
                Logger.LogWarning(wherefil + " no load :( " + whybroke);
                return false;
            }
        }
        private static DatabaseID makeidd(string wordz) => new DatabaseID(738201600, wordz.Aggregate(17, (sum, letter) => unchecked(sum * 31 + letter)) & int.MaxValue);
        private static FieldInfo getanyfeild(Type whattype, string naem) => whattype == null ? null : whattype.GetField(naem, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? getanyfeild(whattype.BaseType, naem);
        private static T getprivfeild<T>(object thingg, string naem) => (T)getanyfeild(thingg.GetType(), naem).GetValue(thingg);
        private static List<CharacterItem.Tag> factiontagg(string modnaem) => new List<CharacterItem.Tag> { new CharacterItem.Tag { tagType = CharacterItem.TagType.Faction, value = modnaem } };
        private static void pushyoupush<T>(DatabaseID idd, T thingg, string whatlisst) where T : UnityEngine.Object
        {
            var thedatabaze = ContentDatabase.Instance();
            getprivfeild<Dictionary<DatabaseID, UnityEngine.Object>>(thedatabaze.AssetLoader, "m_nonStreamableAssets")[idd] = thingg;
            getprivfeild<Dictionary<DatabaseID, T>>(thedatabaze.LandfallContentDatabase, whatlisst)[idd] = thingg;
        }
        private bool addunitt(string modnaem, itemdeff deffy, List<UnitBlueprint> theunitz)
        {
            var allunitz = ContentDatabase.Instance().LandfallContentDatabase.GetUnitBlueprints().Where(onee => onee).ToList();
            var copyguy = allunitz.FirstOrDefault(onee => onee.name.Equals(deffy.@base, StringComparison.OrdinalIgnoreCase) || string.Equals(onee.Entity.Name, deffy.@base, StringComparison.OrdinalIgnoreCase)) ?? allunitz.FirstOrDefault(onee => onee.name.IndexOf(deffy.@base, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!copyguy)
            {
                Logger.LogWarning("no getetatat find " + deffy.@base + " :(");
                return false;
            }
            var allgood = true;
            var newguy = Instantiate(copyguy);
            newguy.name = deffy.name;
            newguy.hideFlags = HideFlags.HideAndDontSave;
            var entty = new DatabaseEntity(WorkshopContentType.Unit) { GUID = makeidd(modnaem + deffy.name), Name = deffy.name };
            copyguy.Entity.GetSpriteIconAsync(entty.SetSpriteIcon);
            getanyfeild(typeof(UnitBlueprint), "m_entity").SetValue(newguy, entty);
            newguy.UnitBase = copyguy.UnitBase;
            newguy.RightWeapon = copyguy.RightWeapon;
            newguy.LeftWeapon = copyguy.LeftWeapon;
            newguy.health = deffy.hp;
            newguy.movementSpeedMuiltiplier = deffy.zoomyness;
            newguy.sizeMultiplier = deffy.size;
            newguy.massMultiplier = deffy.chonk;
            newguy.forceCost = (uint)Mathf.Max(0, deffy.cashmunny);
            allgood &= stickwepon(deffy.rightwepon, wepon => newguy.RightWeapon = wepon);
            allgood &= stickwepon(deffy.leftwepon, wepon => newguy.LeftWeapon = wepon);
            var moovz = new List<GameObject>(newguy.objectsToSpawnAsChildren ?? new GameObject[0]);
            var allmoovz = ContentDatabase.Instance().LandfallContentDatabase.GetCombatMoves().Where(onee => onee).ToList();
            foreach (var moovnaem in (deffy.abiltys ?? "").Split(',').Select(onee => onee.Trim()).Where(onee => onee.Length > 0))
            {
                var themoov = allmoovz.FirstOrDefault(onee => onee.name.Equals(moovnaem, StringComparison.OrdinalIgnoreCase)) ?? allmoovz.FirstOrDefault(onee => onee.name.IndexOf(moovnaem, StringComparison.OrdinalIgnoreCase) >= 0);
                if (themoov)
                    moovz.Add(themoov);
                else
                {
                    Logger.LogWarning("no getetatat find " + moovnaem + " :(");
                    allgood = false;
                }
            }
            if (!string.IsNullOrEmpty(deffy.model))
                moovz.Add(makemodell(deffy));
            newguy.objectsToSpawnAsChildren = moovz.ToArray();
            foreach (var extraa in deffy.extras ?? new turtextraa[0])
            {
                try
                {
                    var feildd = getanyfeild(typeof(UnitBlueprint), extraa.feild);
                    if (feildd != null && cansett(feildd.FieldType))
                        feildd.SetValue(newguy, turnintoo(extraa.value, feildd.FieldType));
                    else
                    {
                        Logger.LogWarning("no find setting " + extraa.feild + " :(");
                        allgood = false;
                    }
                }
                catch (Exception whybroke)
                {
                    Logger.LogWarning("bad vala for " + extraa.feild + " :( " + whybroke.Message);
                    allgood = false;
                }
            }
            pushyoupush(entty.GUID, newguy, "m_unitBlueprints");
            theunitz.Add(newguy);
            return allgood;
        }
        private GameObject makemodell(itemdeff deffy)
        {
            var themodl = new GameObject("ttmbunitmodel");
            themodl.transform.SetParent(deadpool.transform, false);
            themodl.transform.localPosition = new Vector3(deffy.posx, deffy.posy, deffy.posz);
            themodl.transform.localEulerAngles = new Vector3(deffy.rotx, deffy.roty, deffy.rotz);
            themodl.transform.localScale = Vector3.one * deffy.modelsize;
            themodl.AddComponent<MeshFilter>().sharedMesh = redadothatobj(deffy.model);
            themodl.AddComponent<MeshRenderer>();
            var sticker = themodl.AddComponent<turtstickmodel>();
            sticker.stickto = deffy.stickto;
            sticker.color = deffy.color;
            sticker.hidebody = deffy.hidebody == "yes";
            return themodl;
        }
        private bool stickwepon(string naem, Action<GameObject> givit)
        {
            if (string.IsNullOrEmpty(naem))
                return true;
            var wepon = naem.Equals("none", StringComparison.OrdinalIgnoreCase) ? null : findwepon(naem);
            if (!wepon && !naem.Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                Logger.LogWarning("no getetatat find " + naem + " :(");
                return false;
            }
            givit(wepon);
            return true;
        }
        private static void makefacshun(string modnaem, UnitBlueprint[] theunitz)
        {
            var thefacshun = ScriptableObject.CreateInstance<Faction>();
            thefacshun.Init(makeidd(modnaem + "facshun"));
            thefacshun.name = modnaem;
            thefacshun.Entity.Name = modnaem;
            thefacshun.hideFlags = HideFlags.HideAndDontSave;
            thefacshun.Units = theunitz;
            thefacshun.m_FactionColor = Color.white;
            pushyoupush(thefacshun.Entity.GUID, thefacshun, "m_factions");
            var hotbarr = getprivfeild<List<DatabaseID>>(ContentDatabase.Instance().LandfallContentDatabase, "m_defaultHotbarFactionIds");
            if (!hotbarr.Contains(thefacshun.Entity.GUID))
                hotbarr.Add(thefacshun.Entity.GUID);
        }
        private bool addwepon(string modnaem, itemdeff deffy)
        {
            var copysrc = findwepon(deffy.@base);
            if (!copysrc)
            {
                Logger.LogWarning("no getetatat find " + deffy.@base + " :(");
                return false;
            }
            var clonedgo = Instantiate(copysrc, deadpool.transform);
            clonedgo.name = deffy.name;
            var theitmm = clonedgo.GetComponentInChildren<WeaponItem>(true);
            var thisweapcom = clonedgo.GetComponentInChildren<Weapon>(true);
            theitmm.Entity.Name = deffy.name;
            theitmm.Entity.GUID = makeidd(modnaem + deffy.name);
            theitmm.tags = factiontagg(modnaem);
            thisweapcom.internalCooldown = deffy.cooldown;
            thisweapcom.maxRange = deffy.range;
            if (thisweapcom is RangeWeapon therngwep)
                therngwep.numberOfObjects = deffy.amount;
            foreach (var onehitt in clonedgo.GetComponentsInChildren<CollisionWeapon>(true))
                onehitt.damage *= deffy.damage;
            if (!string.IsNullOrEmpty(deffy.model))
                thesweapmoda(clonedgo, deffy);
            var extrasgood = doextraz(clonedgo, deffy);
            pushyoupush(theitmm.Entity.GUID, clonedgo, "m_weapons");
            return extrasgood;
        }
        private void thesweapmoda(GameObject clonedgo, itemdeff deffy)
        {
            var oldrendrs = clonedgo.GetComponentsInChildren<MeshRenderer>(true);
            if (oldrendrs.Length == 0)
                return;
            var wepmtl = new Material(oldrendrs[0].sharedMaterial) { mainTexture = null };
            if (ColorUtility.TryParseHtmlString(deffy.color, out var colr))
                wepmtl.color = colr;
            foreach (var onee in oldrendrs)
                onee.enabled = false;
            var themodl = new GameObject("ttmbmodel");
            themodl.transform.SetParent(clonedgo.transform, false);
            themodl.transform.localPosition = new Vector3(deffy.posx, deffy.posy, deffy.posz);
            themodl.transform.localEulerAngles = new Vector3(deffy.rotx, deffy.roty, deffy.rotz);
            themodl.transform.localScale = Vector3.one * deffy.size;
            themodl.AddComponent<MeshFilter>().sharedMesh = redadothatobj(deffy.model);
            themodl.AddComponent<MeshRenderer>().sharedMaterial = wepmtl;
        }
        private static Mesh redadothatobj(string wordz)
        {
            var pionts = new List<Vector3>();
            var vertz = new List<Vector3>();
            var trizz = new List<int>();
            foreach (var liney in wordz.Split('\n'))
            {
                var peice = liney.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (peice.Length < 4)
                    continue;
                if (peice[0] == "v")
                    pionts.Add(new Vector3(-float.Parse(peice[1], CultureInfo.InvariantCulture), float.Parse(peice[2], CultureInfo.InvariantCulture), float.Parse(peice[3], CultureInfo.InvariantCulture)));
                if (peice[0] != "f")
                    continue;
                var facee = peice.Skip(1).Select(onee => int.Parse(onee.Split('/')[0])).Select(whichone => pionts[whichone < 0 ? pionts.Count + whichone : whichone - 1]).ToList();
                for (var qqq = 2; qqq < facee.Count; qqq++)
                {
                    foreach (var cornr in new[] { facee[0], facee[qqq], facee[qqq - 1] })
                    {
                        trizz.Add(vertz.Count);
                        vertz.Add(cornr);
                    }
                }
            }
            var meshh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            meshh.SetVertices(vertz);
            meshh.SetTriangles(trizz, 0);
            meshh.RecalculateNormals();
            meshh.RecalculateBounds();
            return meshh;
        }
        private bool addabilty(string modnaem, itemdeff deffy)
        {
            var thingg = new GameObject(deffy.name);
            thingg.SetActive(false);
            DontDestroyOnLoad(thingg);
            thingg.hideFlags = HideFlags.HideAndDontSave;
            var theabiltyy = thingg.AddComponent<SpecialAbility>();
            var theitmm = thingg.GetComponent<CharacterItem>();
            if (theitmm)
                theitmm.tags = factiontagg(modnaem);
            var entty = new DatabaseEntity(WorkshopContentType.Faction) { GUID = makeidd(modnaem + deffy.name), Name = deffy.name };
            getanyfeild(theabiltyy.GetType(), "m_entity").SetValue(theabiltyy, entty);
            var themoov = thingg.AddComponent<turtabilty>();
            themoov.enabled = false;
            themoov.move = deffy.move;
            themoov.power = deffy.power;
            themoov.up = deffy.up;
            themoov.damage = deffy.damage;
            themoov.projectile = deffy.projectile;
            var theventt = thingg.AddComponent<ConditionalEvent>();
            theventt.enabled = false;
            theventt.events = new[]
            {
                new ConditionalEventInstance
                {
                    turnOnEvent = new UnityEvent(),
                    turnOffEvent = new UnityEvent(),
                    continuousEvent = new UnityEvent(),
                    conditions = new[]
                    {
                        new EventCondition { conditionType = EventCondition.ConditionType.UnitDistanceToTarget, whichRange = EventCondition.WhichRange.UnitRange, valueType = EventCondition.ValueType.Max, value = deffy.range, startOnCD = true },
                        new EventCondition { conditionType = EventCondition.ConditionType.Cooldown, value = deffy.cooldown, counter = deffy.cooldown, startOnCD = true }
                    }
                }
            };
            thingg.AddComponent<turtonlyifequip>();
            var extrasgood = doextraz(thingg, deffy);
            pushyoupush(entty.GUID, thingg, "m_combatMoves");
            abilitythatsleep.Add(thingg);
            if (readyy)
                thingg.SetActive(true);
            return extrasgood;
        }
    }
}
