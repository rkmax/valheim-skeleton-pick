using HarmonyLib;
using UnityEngine;

namespace SkeletonPick;

[HarmonyPatch(typeof(Humanoid), "Awake")]
internal static class SeedPatch
{
    private const int MaxSeed = 10000;
    private static readonly int SkeletonHash = "Skeleton_Friendly".GetStableHashCode();
    private static readonly AccessTools.FieldRef<Humanoid, int> SeedField =
        AccessTools.FieldRefAccess<Humanoid, int>("m_seed");

    // Whether the ZDO had no seed yet and is ours, captured before Awake assigns one.
    private static void Prefix(Humanoid __instance, out bool __state)
    {
        ZNetView nview = __instance.GetComponent<ZNetView>();
        __state = nview != null && nview.IsValid() && nview.IsOwner()
            && nview.GetZDO().GetInt(ZDOVars.s_seed) == 0;
    }

    private static void Postfix(Humanoid __instance, bool __state)
    {
        if (!__state || Plugin.Mode == "Random")
            return;
        if (Utils.GetPrefabName(__instance.gameObject).GetStableHashCode() != SkeletonHash)
            return;

        string mode = Plugin.Mode;
        int seed = Find(__instance, mode);
        if (seed == 0)
        {
            Plugin.Log.LogWarning($"No seed found for mode {mode}, leaving vanilla loadout");
            return;
        }
        SeedField(__instance) = seed;
        __instance.GetComponent<ZNetView>().GetZDO().Set(ZDOVars.s_seed, seed, okForNotOwner: true);
        Plugin.Log.LogInfo($"Summon mode {mode}, seed {seed}");
    }

    private static int Find(Humanoid h, string mode)
    {
        GameObject[] weapons = h.m_randomWeapon;
        GameObject[] shields = h.m_randomShield;
        if (weapons == null || weapons.Length == 0)
            return 0;

        Random.State saved = Random.state;
        try
        {
            for (int s = 1; s <= MaxSeed; s++)
            {
                Random.InitState(s);
                string shield = null;
                if (shields != null && shields.Length != 0)
                {
                    GameObject sh = shields[Random.Range(0, shields.Length)];
                    shield = sh ? sh.name : null;
                }
                GameObject w = weapons[Random.Range(0, weapons.Length)];
                if (Matches(mode, w ? w.name : null, shield))
                    return s;
            }
            return 0;
        }
        finally
        {
            Random.state = saved;
        }
    }

    private static bool Matches(string mode, string weapon, string shield)
    {
        if (weapon == null)
            return false;
        switch (mode)
        {
            case "Archer": return weapon.Contains("bow");
            case "SwordWood": return weapon.Contains("sword") && shield == "ShieldWood";
            case "SwordBronze": return weapon.Contains("sword") && shield == "ShieldBronzeBuckler";
            default: return false;
        }
    }
}
