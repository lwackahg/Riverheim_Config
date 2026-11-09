using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine;

namespace RiverheimConfig
{
    // Makes Expand World Size's "Stretch world" work fully with Riverheim.
    //
    // EWS stretches a world by dividing the coordinates passed to WorldGenerator.GetBiome and GetBiomeHeight by its
    // stretch. Riverheim answers both from its own maps, so its biomes and terrain stretch along. Riverheim also
    // answers WorldGenerator.GetForestFactor from its own forest map, but EWS leaves that call alone (vanilla's forest
    // noise needs no stretching). In a stretched Riverheim world the game therefore reads forest density from the
    // wrong spot everywhere, and past Riverheim's own radius (about 10.5 km before stretching) from outside its map:
    // trees, grass and locations that want or avoid forest go missing there. Vegetation, clutter, location placement
    // and the minimap all ask GetForestFactor.
    //
    // This patch divides the position by the same stretch just before Riverheim's patch (from 1.3, Worldhalla's) reads it. The minimap's call
    // is left alone because EWS already stretches the minimap's coordinates before that call.
    internal static class ExpandWorldSizeCompatibility
    {
        private static Func<float> worldStretch;
        private static Func<WorldGenerator, bool> isRiverheimWorld;

        [ThreadStatic]
        private static bool inMinimapMask;

        public static void Apply(Harmony harmony, ManualLogSource log)
        {
            // ExpandWorldSize.WorldInfo.WorldStretch is the value EWS publishes for other mods.
            Type worldInfo = AccessTools.TypeByName("ExpandWorldSize.WorldInfo");
            FieldInfo stretchField = worldInfo == null ? null : AccessTools.Field(worldInfo, "WorldStretch");
            if (stretchField == null || !stretchField.IsStatic || stretchField.FieldType != typeof(float))
            {
                return;
            }

            isRiverheimWorld = BuildRiverheimWorldCheck();
            MethodInfo forestFactor = AccessTools.Method(typeof(WorldGenerator), nameof(WorldGenerator.GetForestFactor));
            MethodInfo maskColor = AccessTools.Method(typeof(Minimap), "GetMaskColor");
            if (isRiverheimWorld == null || forestFactor == null || maskColor == null)
            {
                log.LogWarning("Expand World Size is installed, but this Riverheim or Valheim version does not have the methods the stretch fix needs; forests in stretched worlds may not line up with the terrain.");
                return;
            }

            worldStretch = Expression.Lambda<Func<float>>(Expression.Field(null, stretchField)).Compile();

            harmony.Patch(forestFactor, prefix: new HarmonyMethod(typeof(ExpandWorldSizeCompatibility), nameof(StretchForestPosition)) { priority = Priority.First });
            harmony.Patch(maskColor,
                prefix: new HarmonyMethod(typeof(ExpandWorldSizeCompatibility), nameof(EnterMinimapMask)),
                finalizer: new HarmonyMethod(typeof(ExpandWorldSizeCompatibility), nameof(LeaveMinimapMask)));
            log.LogInfo("Expand World Size found: in stretched Riverheim worlds, forests, vegetation and forest-bound locations follow the stretch.");
        }

        // Whether a WorldGenerator belongs to a Riverheim world (vanilla worlds and other generators' worlds are left alone).
        private static Func<WorldGenerator, bool> BuildRiverheimWorldCheck()
        {
            ParameterExpression generator = Expression.Parameter(typeof(WorldGenerator), "generator");

            // Riverheim 1.2 keeps a renderer for each WorldGenerator of a Riverheim world.
            MethodInfo getRenderer = AccessTools.Method("Riverheim.Plugin.WorldGeneratorExtensions:GetRenderer");
            if (getRenderer != null)
            {
                return Expression.Lambda<Func<WorldGenerator, bool>>(
                    Expression.NotEqual(Expression.Convert(Expression.Call(getRenderer, generator), typeof(object)), Expression.Constant(null)),
                    generator).Compile();
            }

            // Riverheim 1.3 is a Worldhalla generator: Worldhalla keeps a state for each WorldGenerator of a world it made,
            // and in a Riverheim world that state wraps Riverheim's own WorldStateImpl.
            MethodInfo getState = AccessTools.Method("Worldhalla.Plugin.Core.Extensions.WorldGeneratorExtension:GetState");
            PropertyInfo stateProperty = getState == null ? null : AccessTools.Property(getState.ReturnType, "State");
            Type riverheimState = AccessTools.TypeByName("Riverheim.Plugin.Worldhalla.WorldStateImpl");
            if (stateProperty == null || riverheimState == null)
            {
                return null;
            }
            ParameterExpression wrapper = Expression.Variable(getState.ReturnType, "wrapper");
            return Expression.Lambda<Func<WorldGenerator, bool>>(
                Expression.Block(new[] { wrapper },
                    Expression.Assign(wrapper, Expression.Call(getState, generator)),
                    Expression.AndAlso(
                        Expression.NotEqual(wrapper, Expression.Constant(null, getState.ReturnType)),
                        Expression.TypeIs(Expression.Property(wrapper, stateProperty), riverheimState))),
                generator).Compile();
        }

        private static void StretchForestPosition(ref Vector3 pos)
        {
            if (inMinimapMask)
            {
                return;
            }
            float stretch = worldStretch();
            if (stretch == 1f || stretch <= 0f)
            {
                return;
            }
            WorldGenerator generator = WorldGenerator.instance;
            if (generator == null || !isRiverheimWorld(generator))
            {
                return;
            }
            pos.x /= stretch;
            pos.z /= stretch;
        }

        private static void EnterMinimapMask()
        {
            inMinimapMask = true;
        }

        private static void LeaveMinimapMask()
        {
            inMinimapMask = false;
        }
    }
}
