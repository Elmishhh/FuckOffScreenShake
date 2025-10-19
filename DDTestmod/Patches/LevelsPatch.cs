using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DDTestmod.Patches
{
    [HarmonyPatch(typeof(LevelManager))]
    [HarmonyPatch("Awake", MethodType.Normal)]
    public static class ExamplePatch
    {
        public static void Prefix(ref LevelManager __instance)
        {
        }
    }
}
