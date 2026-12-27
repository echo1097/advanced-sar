using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using MapControl;
using Noesis;
using SeaPower;
using SeapowerUI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AdvancedSar
{
    [BepInPlugin(PluginId, "Advanced SAR - Search & Rescue", "0.6.2")]
    public sealed class AdvancedSarPlugin : BaseUnityPlugin
    {
        private const string PluginId = "com.advancedsar.seapower";

        private static BeaconDisplay display;
        private Harmony harmony;

        private void OnEnable()
        {
            display = new BeaconDisplay(Logger);
            SarOrders.logger = Logger;
            SceneManager.sceneUnloaded += onSceneUnloaded;
            harmony = new Harmony(PluginId);
            harmony.PatchAll(typeof(AdvancedSarPlugin).Assembly);
            Logger.LogInfo("Advanced SAR loaded.");
        }

        private void Update()
        {
            display?.refresh(Time.unscaledTime);
            SarOrders.updateRoutes(Time.unscaledTime);
            SarOrders.updateRecoveries(Time.unscaledTime);
            SarOrders.updateShipLaunches();
            SarOrders.updateCoolingHelicopters();
        }

        private void OnDisable()
        {
            SceneManager.sceneUnloaded -= onSceneUnloaded;
            ToolbarPatch.detachToolbars();
            harmony?.UnpatchSelf();
            harmony = null;
            SarOrders.clearAssignments();
            display?.Dispose();
            display = null;
        }

        private static void onSceneUnloaded(Scene scene)
        {
            display?.pruneStale();
            if (!ObjectsManager.InstanceExists(false))
                SarOrders.clearAssignments();
        }

        [HarmonyPatch(typeof(MapDrawToolbarView), MethodType.Constructor)]
        private static class ToolbarPatch
        {
            private static readonly List<WeakReference<MapDrawToolbarView>> toolbars =
                new List<WeakReference<MapDrawToolbarView>>();

            private static void Postfix(MapDrawToolbarView __instance)
            {
                toolbars.RemoveAll(reference => !reference.TryGetTarget(out _));
                toolbars.Add(new WeakReference<MapDrawToolbarView>(__instance));
                __instance.Loaded += onToolbarLoaded;
                __instance.Unloaded += onToolbarUnloaded;
            }

            internal static void detachToolbars()
            {
                foreach (var reference in toolbars)
                {
                    if (!reference.TryGetTarget(out var view) || view == null)
                        continue;

                    view.Loaded -= onToolbarLoaded;
                    view.Unloaded -= onToolbarUnloaded;
                }
                toolbars.Clear();
            }

            private static void onToolbarLoaded(object sender, RoutedEventArgs args)
            {
                display?.addToolbar((MapDrawToolbarView)sender);
            }

            private static void onToolbarUnloaded(object sender, RoutedEventArgs args)
            {
                display?.removeToolbar((MapDrawToolbarView)sender);
            }
        }

        [HarmonyPatch(typeof(MapBase), "Present")]
        private static class MapPatch
        {
            private static void Postfix(MapBase __instance, MapViewModel __0)
            {
                display?.setMap(__instance, __0);
            }
        }
    }
}
