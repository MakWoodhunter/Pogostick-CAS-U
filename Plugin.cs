using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using MonoMod.RuntimeDetour;
using UnityEngine;
using Newtonsoft.Json.Linq;

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;


namespace ModNamespace
{
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    [BepInDependency("net.cucorelib", BepInDependency.DependencyFlags.HardDependency)] 
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGUID = "com.MakWoodhuntress.Pogostick";
        public const string ModName = "Pogostick"; // To change .dll name, change the name in vars.targets
        public const string ModVersion = "1.6.9";

        internal static new ManualLogSource Logger;
        private readonly Harmony _harmony = new(ModGUID);
        public static Plugin Instance { get; private set; } = null!;

        public void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            _harmony.PatchAll();
            Logger.LogInfo($"Plugin {ModName} is loaded!");

            DoStuff();
        }

        private void DoStuff()
        {

            ItemRegistry.Register("pogostick", new CustomItemInfo
            {
                fullName = "Pogo-stick",
                description = "A fun tool to move around, not very safe however. Hold down M1 on surface to bounce of it",
                category = "tool",
                tags = "tool,",
                weight = 2f,
                value = 25,
                Tool = new ToolProperties
                {
                    Damage = 0f,
                    StructuralDamage = 0f,
                    AttackCooldownMultiplier = 0.01f,
                    Distance = 6f,
                    KnockBack = 220f, // you see this is what makes this pogo stick fun :D
                    Cooldown = 0.01f,
                    StaminaUse = 0.05f,
                    ConditionLossOnHit = 0.0001f,
                    Volume = 0f,
                    DoAttackAnimation = false,
                    AttackAnimation = null,
                    RotateAmount = 0.4f,

                },
                DropPool = DropPool.Corpse | DropPool.AllTraders | DropPool.DropCapsule,
            }, AssetLoader.LoadEmbeddedSprite("Images.Pogostick.png"));


        }
    }
}
