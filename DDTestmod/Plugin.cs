using BepInEx;
using System;
using UnityEngine;

namespace DDTestmod
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class Plugin : BaseUnityPlugin
    {
        public GameObject MainCamera;

        void FixedUpdate()
        {
            if (MainCamera == null)
            {
                MainCamera = GameObject.Find("Main Camera");
                MainCamera.GetComponent<ScreenShake>().defaultDuration = 0;
                return;
            }
        }
    }
}
