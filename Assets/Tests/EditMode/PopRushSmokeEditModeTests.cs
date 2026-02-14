using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class PopRushSmokeEditModeTests
{
    [SetUp]
    public void SetUp()
    {
        CleanupTestRoots();
    }

    [TearDown]
    public void TearDown()
    {
        CleanupTestRoots();
    }

    [Test]
    public void BootstrapBuildsHudAndGameSystems()
    {
        Component game = BuildGameViaBootstrap();
        Assert.IsNotNull(game, "PopRushGame component was not created.");

        GameObject hud = GameObject.Find("HUD");
        Assert.IsNotNull(hud, "HUD root was not created.");

        RectTransform topStrip = GameObject.Find("TopStrip")?.GetComponent<RectTransform>();
        RectTransform feverCard = GameObject.Find("FeverCard")?.GetComponent<RectTransform>();
        Assert.IsNotNull(topStrip, "TopStrip was not created.");
        Assert.IsNotNull(feverCard, "FeverCard was not created.");
    }

    [Test]
    public void EndOverlayLayoutKeepsVerticalOrder()
    {
        Component game = BuildGameViaBootstrap();
        Assert.IsNotNull(game, "PopRushGame component was not created.");

        InvokeNonPublicInstance(game, "EndRun", false);

        RectTransform endTitle = GameObject.Find("EndTitle")?.GetComponent<RectTransform>();
        RectTransform endBody = GameObject.Find("EndBody")?.GetComponent<RectTransform>();
        RectTransform metaText = GameObject.Find("MetaText")?.GetComponent<RectTransform>();
        RectTransform metaButton = GameObject.Find("MetaPowerButton")?.GetComponent<RectTransform>();
        RectTransform styleButton = GameObject.Find("CombatStyleButton")?.GetComponent<RectTransform>();
        RectTransform restartButton = GameObject.Find("RestartButton")?.GetComponent<RectTransform>();

        Assert.IsNotNull(endTitle, "EndTitle rect is missing.");
        Assert.IsNotNull(endBody, "EndBody rect is missing.");
        Assert.IsNotNull(metaText, "MetaText rect is missing.");
        Assert.IsNotNull(metaButton, "MetaPowerButton rect is missing.");
        Assert.IsNotNull(styleButton, "CombatStyleButton rect is missing.");
        Assert.IsNotNull(restartButton, "RestartButton rect is missing.");

        float titleBottom = GetBottomY(endTitle);
        float bodyTop = GetTopY(endBody);
        float bodyBottom = GetBottomY(endBody);
        float metaTop = GetTopY(metaText);
        float metaBottom = GetBottomY(metaText);
        float metaButtonTop = GetTopY(metaButton);
        float metaButtonBottom = GetBottomY(metaButton);
        float styleTop = GetTopY(styleButton);
        float styleBottom = GetBottomY(styleButton);
        float restartTop = GetTopY(restartButton);

        Assert.GreaterOrEqual(titleBottom, bodyTop + 2f, "EndTitle overlaps EndBody.");
        Assert.GreaterOrEqual(bodyBottom, metaTop + 2f, "EndBody overlaps MetaText.");
        Assert.GreaterOrEqual(metaBottom, metaButtonTop + 2f, "MetaText overlaps MetaPowerButton.");
        Assert.GreaterOrEqual(metaButtonBottom, styleTop + 2f, "MetaPowerButton overlaps CombatStyleButton.");
        Assert.GreaterOrEqual(styleBottom, restartTop + 2f, "CombatStyleButton overlaps RestartButton.");
    }

    [Test]
    public void CombatBaselineIsAccessibleAndVaried()
    {
        Component game = BuildGameViaBootstrap();
        Assert.IsNotNull(game, "PopRushGame component was not created.");

        System.Type gameType = game.GetType();
        float moveSpeed = GetFieldValue<float>(gameType, game, "moveSpeed");
        float attackCooldown = GetFieldValue<float>(gameType, game, "attackCooldown");
        float projectileDamage = GetFieldValue<float>(gameType, game, "projectileDamage");

        Assert.GreaterOrEqual(moveSpeed, 5.1f, "Move speed dropped too low.");
        Assert.LessOrEqual(attackCooldown, 0.52f, "Attack cadence is too slow.");
        Assert.GreaterOrEqual(projectileDamage, 19f, "Projectile damage baseline is too low.");

        MethodInfo choosePatternMethod = gameType.GetMethod("ChooseAttackPattern", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(choosePatternMethod, "ChooseAttackPattern method not found.");

        SetFieldValue(gameType, game, "attackPatternIndex", 0);
        SetFieldValue(gameType, game, "lastAttackPattern", -1);
        SetFieldValue(gameType, game, "feverDurationRemaining", 0f);

        Random.InitState(20260214);
        HashSet<int> patterns = new HashSet<int>();
        for (int i = 0; i < 120; i++)
        {
            int pattern = (int)choosePatternMethod.Invoke(game, new object[] { 3 });
            patterns.Add(pattern);
        }

        Assert.GreaterOrEqual(patterns.Count, 6, "Attack pattern variety is too low.");

        MethodInfo chooseEnemyMethod = gameType.GetMethod("ChooseEnemyArchetype", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(chooseEnemyMethod, "ChooseEnemyArchetype method not found.");

        Random.InitState(20260215);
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
        Assert.LessOrEqual(eliteRatio, 0.08f, "Elite spawn ratio is too high.");

        MethodInfo cycleStyleMethod = gameType.GetMethod("CycleCombatStyle", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(cycleStyleMethod, "CycleCombatStyle method not found.");
        int styleStart = GetFieldValue<int>(gameType, game, "combatStyleIndex");
        HashSet<int> styleValues = new HashSet<int> { styleStart };
        for (int i = 0; i < 4; i++)
        {
            cycleStyleMethod.Invoke(game, null);
            styleValues.Add(GetFieldValue<int>(gameType, game, "combatStyleIndex"));
        }

        Assert.AreEqual(3, styleValues.Count, "Combat style options are not cycling correctly.");
        Assert.GreaterOrEqual(styleStart, 0, "Combat style start index is out of range.");
        Assert.LessOrEqual(styleStart, 2, "Combat style start index is out of range.");

        MethodInfo costMethod = gameType.GetMethod("GetMetaUpgradeCost", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(costMethod, "GetMetaUpgradeCost method not found.");
        string[] upgradeIds = { "power", "engine", "economy" };
        for (int i = 0; i < upgradeIds.Length; i++)
        {
            string id = upgradeIds[i];
            int previous = (int)costMethod.Invoke(game, new object[] { id, 0 });
            Assert.Greater(previous, 0, "Meta upgrade base cost must be positive.");
            for (int level = 1; level <= 11; level++)
            {
                int current = (int)costMethod.Invoke(game, new object[] { id, level });
                Assert.Greater(current, previous, "Meta upgrade cost must increase monotonically.");
                Assert.GreaterOrEqual(current - previous, 50, "Meta upgrade cost slope is too small.");
                previous = current;
            }
        }
    }

    [Test]
    public void PolicyCopyGuardrailsDoNotContainForbiddenTerms()
    {
        string sourcePath = Path.Combine(Application.dataPath, "Scripts/PopRushGame.cs");
        Assert.IsTrue(File.Exists(sourcePath), "PopRushGame.cs source not found for copy policy checks.");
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
            Assert.IsFalse(source.Contains(forbiddenTerms[i]), "Forbidden monetization/FOMO copy found: " + forbiddenTerms[i]);
        }
    }

    private static Component BuildGameViaBootstrap()
    {
        PlayerPrefs.SetInt("poprush.survivor.style", 0);
        PlayerPrefs.Save();

        System.Type bootstrapType = System.Type.GetType("PopRush.PopRushBootstrap, Assembly-CSharp");
        Assert.IsNotNull(bootstrapType, "PopRush.PopRushBootstrap type lookup failed.");

        GameObject root = new GameObject("QA_Test_GameRoot");
        Component bootstrap = root.AddComponent(bootstrapType);
        Assert.IsNotNull(bootstrap, "Failed to add PopRushBootstrap component.");

        InvokeNonPublicInstance(bootstrap, "Awake");

        System.Type gameType = System.Type.GetType("PopRush.PopRushGame, Assembly-CSharp");
        Assert.IsNotNull(gameType, "PopRush.PopRushGame type lookup failed.");
        Component game = root.GetComponent(gameType);
        Assert.IsNotNull(game, "PopRushGame was not attached by bootstrap.");

        InvokeNonPublicInstance(game, "Start");
        return game;
    }

    private static void InvokeNonPublicInstance(object instance, string methodName, params object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, "Missing method " + methodName + " on " + instance.GetType().Name + ".");
        method.Invoke(instance, args);
    }

    private static T GetFieldValue<T>(System.Type type, object instance, string fieldName)
    {
        FieldInfo field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, "Missing field " + fieldName + ".");
        return (T)field.GetValue(instance);
    }

    private static void SetFieldValue(System.Type type, object instance, string fieldName, object value)
    {
        FieldInfo field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, "Missing field " + fieldName + ".");
        field.SetValue(instance, value);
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

    private static void CleanupTestRoots()
    {
        string[] rootNames =
        {
            "QA_Test_GameRoot",
            "HUD",
            "SurvivorWorld",
            "Main Camera",
            "EventSystem"
        };

        for (int i = 0; i < rootNames.Length; i++)
        {
            GameObject existing = GameObject.Find(rootNames[i]);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }
    }
}
