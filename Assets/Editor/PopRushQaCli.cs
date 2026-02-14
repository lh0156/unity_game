using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class PopRushQaCli
{
    [MenuItem("PopRush/Run QA")]
    public static void Run()
    {
        Cleanup();

        Type bootstrapType = Type.GetType("PopRush.PopRushBootstrap, Assembly-CSharp");
        Assert(bootstrapType != null, "Missing PopRush.PopRushBootstrap.");

        GameObject root = new GameObject("QA_CLI_GameRoot");
        Component bootstrap = root.AddComponent(bootstrapType);
        Invoke(bootstrap, "Awake");

        Type gameType = Type.GetType("PopRush.PopRushGame, Assembly-CSharp");
        Assert(gameType != null, "Missing PopRush.PopRushGame.");
        Component game = root.GetComponent(gameType);
        Assert(game != null, "PopRushGame was not attached by bootstrap.");
        Invoke(game, "Start");

        // Normalize test baseline to Balanced style to avoid PlayerPrefs drift.
        SetFieldValue(gameType, game, "combatStyleIndex", 0);
        Invoke(game, "StartRun");

        RequireObject("HUD");
        RequireObject("TopStrip");
        RequireObject("FeverCard");
        GameObject endOverlay = RequireObject("EndOverlay");
        RectTransform endTitle = RequireRect("EndTitle");
        RectTransform endBody = RequireRect("EndBody");
        RectTransform metaText = RequireRect("MetaText");
        RectTransform metaButton = RequireRect("MetaPowerButton");
        RectTransform styleButton = RequireRect("CombatStyleButton");
        RectTransform restartButton = RequireRect("RestartButton");
        RequireObject("Player");

        // Validate baseline player combat stats stay in the intended accessibility range.
        float moveSpeed = GetFieldValue<float>(gameType, game, "moveSpeed");
        float attackCooldown = GetFieldValue<float>(gameType, game, "attackCooldown");
        float projectileDamage = GetFieldValue<float>(gameType, game, "projectileDamage");
        Assert(moveSpeed >= 5.1f, "Move speed dropped too low.");
        Assert(attackCooldown <= 0.52f, "Attack cooldown is too slow.");
        Assert(projectileDamage >= 19f, "Projectile damage baseline is too low.");

        // Validate auto-fire variety by sampling the internal pattern selector.
        MethodInfo choosePatternMethod = gameType.GetMethod("ChooseAttackPattern", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(choosePatternMethod != null, "ChooseAttackPattern method not found.");
        SetFieldValue(gameType, game, "attackPatternIndex", 0);
        SetFieldValue(gameType, game, "lastAttackPattern", -1);
        SetFieldValue(gameType, game, "feverDurationRemaining", 0f);

        UnityEngine.Random.InitState(20260214);
        HashSet<int> patterns = new HashSet<int>();
        for (int i = 0; i < 120; i++)
        {
            int pattern = (int)choosePatternMethod.Invoke(game, new object[] { 3 });
            patterns.Add(pattern);
        }

        Assert(patterns.Count >= 6, "Attack pattern variety too low.");

        // Validate elite spawn ratio at max pressure does not overshoot.
        MethodInfo chooseEnemyMethod = gameType.GetMethod("ChooseEnemyArchetype", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(chooseEnemyMethod != null, "ChooseEnemyArchetype method not found.");
        UnityEngine.Random.InitState(20260215);
        int eliteCount = 0;
        const int samples = 12000;
        for (int i = 0; i < samples; i++)
        {
            int archetype = (int)chooseEnemyMethod.Invoke(game, new object[] { 1f });
            if (archetype == 5)
            {
                eliteCount += 1;
            }
        }

        float eliteRatio = eliteCount / (float)samples;
        Assert(eliteRatio <= 0.08f, "Elite spawn ratio too high: " + eliteRatio.ToString("F3"));

        // Validate explicit combat-style selection exists and cycles across presets.
        MethodInfo cycleStyleMethod = gameType.GetMethod("CycleCombatStyle", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(cycleStyleMethod != null, "CycleCombatStyle method not found.");
        int styleStart = GetFieldValue<int>(gameType, game, "combatStyleIndex");
        HashSet<int> styleValues = new HashSet<int> { styleStart };
        for (int i = 0; i < 4; i++)
        {
            cycleStyleMethod.Invoke(game, null);
            styleValues.Add(GetFieldValue<int>(gameType, game, "combatStyleIndex"));
        }

        Assert(styleValues.Count == 3, "Combat style options are not cycling correctly.");
        Assert(styleStart >= 0 && styleStart <= 2, "Combat style start index is out of range.");

        // Validate deterministic and monotonic meta-upgrade pricing.
        MethodInfo costMethod = gameType.GetMethod("GetMetaUpgradeCost", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(costMethod != null, "GetMetaUpgradeCost method not found.");
        string[] upgradeIds = { "power", "engine", "economy" };
        for (int i = 0; i < upgradeIds.Length; i++)
        {
            string id = upgradeIds[i];
            int previous = (int)costMethod.Invoke(game, new object[] { id, 0 });
            Assert(previous > 0, "Meta upgrade base cost must be positive.");
            for (int level = 1; level <= 11; level++)
            {
                int current = (int)costMethod.Invoke(game, new object[] { id, level });
                Assert(current > previous, "Meta upgrade cost must increase monotonically for " + id + ".");
                Assert((current - previous) >= 50, "Meta upgrade cost slope too small for " + id + ".");
                previous = current;
            }
        }

        // Validate overlay layout after game-over transition.
        Invoke(game, "EndRun", false);
        Assert(endOverlay.activeSelf, "EndOverlay should be active after EndRun.");

        float titleBottom = GetBottomY(endTitle);
        float bodyTop = GetTopY(endBody);
        float bodyBottom = GetBottomY(endBody);
        float metaTop = GetTopY(metaText);
        float metaBottom = GetBottomY(metaText);
        float buttonTop = GetTopY(metaButton);
        float buttonBottom = GetBottomY(metaButton);
        float styleTop = GetTopY(styleButton);
        float styleBottom = GetBottomY(styleButton);
        float restartTop = GetTopY(restartButton);

        Assert(titleBottom >= bodyTop + 2f, "EndTitle overlaps EndBody.");
        Assert(bodyBottom >= metaTop + 2f, "EndBody overlaps MetaText.");
        Assert(metaBottom >= buttonTop + 2f, "MetaText overlaps MetaPowerButton.");
        Assert(buttonBottom >= styleTop + 2f, "MetaPowerButton overlaps CombatStyleButton.");
        Assert(styleBottom >= restartTop + 2f, "CombatStyleButton overlaps RestartButton.");

        // Validate player safe clamping boundaries against top/bottom HUD.
        Camera cam = Camera.main;
        Assert(cam != null, "Main camera missing.");

        MethodInfo clampMethod = gameType.GetMethod("ClampToSafeViewport", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(clampMethod != null, "ClampToSafeViewport method not found.");

        Vector3 clampedTop = (Vector3)clampMethod.Invoke(game, new object[] { cam, new Vector3(0f, 100f, 0f) });
        Vector3 clampedBottom = (Vector3)clampMethod.Invoke(game, new object[] { cam, new Vector3(0f, -100f, 0f) });
        float topViewportY = cam.WorldToViewportPoint(clampedTop).y;
        float bottomViewportY = cam.WorldToViewportPoint(clampedBottom).y;
        Assert(topViewportY <= 0.9f, "Top clamp too high; player can overlap top HUD.");
        Assert(bottomViewportY >= 0.1f, "Bottom clamp too low; player can overlap bottom HUD.");

        // Validate policy copy guardrails against FOMO and gambling-like monetization copy.
        string sourcePath = Path.Combine(Application.dataPath, "Scripts/PopRushGame.cs");
        Assert(File.Exists(sourcePath), "PopRushGame.cs source not found for copy policy checks.");
        string source = File.ReadAllText(sourcePath).ToLowerInvariant();
        string[] forbiddenTerms =
        {
            "loot box",
            "lootbox",
            "gacha",
            "limited time",
            "act now",
            "only today",
            "last chance",
            "buy now",
            "지금 구매",
            "마지막 기회",
            "한정",
            "you lose if",
            "지면 손해"
        };

        for (int i = 0; i < forbiddenTerms.Length; i++)
        {
            Assert(!source.Contains(forbiddenTerms[i]), "Forbidden monetization/FOMO copy found: " + forbiddenTerms[i]);
        }

        Debug.Log("PopRush QA PASS");
        Cleanup();
    }

    private static void Cleanup()
    {
        string[] names =
        {
            "QA_CLI_GameRoot",
            "HUD",
            "SurvivorWorld",
            "Main Camera",
            "EventSystem"
        };

        for (int i = 0; i < names.Length; i++)
        {
            GameObject obj = FindSceneObjectByName(names[i]);
            if (obj != null)
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }
    }

    private static GameObject RequireObject(string name)
    {
        GameObject obj = FindSceneObjectByName(name);
        Assert(obj != null, "Required object missing: " + name);
        return obj;
    }

    private static RectTransform RequireRect(string name)
    {
        GameObject obj = RequireObject(name);
        RectTransform rect = obj.GetComponent<RectTransform>();
        Assert(rect != null, "RectTransform missing on: " + name);
        return rect;
    }

    private static float GetTopY(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return corners[1].y;
    }

    private static float GetBottomY(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return corners[0].y;
    }

    private static void Invoke(Component component, string methodName, params object[] args)
    {
        MethodInfo method = component.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(method != null, "Missing method " + methodName + " on " + component.GetType().Name + ".");
        method.Invoke(component, args);
    }

    private static T GetFieldValue<T>(Type componentType, object instance, string fieldName)
    {
        FieldInfo field = componentType.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(field != null, "Missing field " + fieldName + ".");
        return (T)field.GetValue(instance);
    }

    private static void SetFieldValue(Type componentType, object instance, string fieldName, object value)
    {
        FieldInfo field = componentType.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert(field != null, "Missing field " + fieldName + ".");
        field.SetValue(instance, value);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception("PopRush QA FAILED: " + message);
        }
    }

    private static GameObject FindSceneObjectByName(string name)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = 0; i < allObjects.Length; i++)
        {
            GameObject candidate = allObjects[i];
            if (candidate == null || !candidate.scene.IsValid())
            {
                continue;
            }

            if (candidate.name == name)
            {
                return candidate;
            }
        }

        return null;
    }
}
