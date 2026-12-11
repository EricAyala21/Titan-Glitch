
using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUITests
{
    private const string MenuScene =
        "Assets/Scenes/MainMenu/Main-Menu.unity";

    private const string GameplayScene =
        "Assets/Scenes/MainLevel.unity";

    private Type FindComponentType(string typeName)
    {
        Type type = AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(a => a.GetType(typeName))
            .FirstOrDefault(t => t != null);

        Assert.IsNotNull(type, typeName + " was not found.");
        return type;
    }

    [Test]
    public void MainMenuScene_Exists()
    {
        Assert.IsNotNull(
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                MenuScene
            )
        );
    }

    [Test]
    public void GameplayScene_Exists()
    {
        Assert.IsNotNull(
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                GameplayScene
            )
        );
    }

    [Test]
    public void MainMenuAndGameplay_AreInCorrectBuildOrder()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        int menuIndex = Array.IndexOf(scenes, MenuScene);
        int gameIndex = Array.IndexOf(scenes, GameplayScene);

        Assert.GreaterOrEqual(menuIndex, 0);
        Assert.AreEqual(menuIndex + 1, gameIndex);
    }

    [Test]
    public void MainMenuScene_HasMenuController()
    {
        VerifySceneComponent("Main_Menu", null);
    }

    [Test]
    public void SettingsScene_HasRequiredReferences()
    {
        VerifySceneComponent("Settings", new[]
        {
            "gameAudio",
            "musicAudio",
            "resolutionDropdown",
            "qualityDropdown",
            "musicSlider",
            "gameSlider",
            "fullScreenToggle"
        });
    }

    private void VerifySceneComponent(
        string typeName,
        string[] requiredFields)
    {
        Type type = FindComponentType(typeName);

        Scene scene = SceneManager.GetSceneByPath(MenuScene);
        bool openedHere = !scene.isLoaded;

        if (openedHere)
        {
            scene = EditorSceneManager.OpenScene(
                MenuScene,
                OpenSceneMode.Additive
            );
        }

        try
        {
            var components = scene.GetRootGameObjects()
                .SelectMany(root =>
                    root.GetComponentsInChildren(type, true))
                .ToArray();

            Assert.IsNotEmpty(components);

            if (requiredFields == null)
                return;

            foreach (var component in components)
            {
                foreach (string fieldName in requiredFields)
                {
                    var field = type.GetField(fieldName);

                    Assert.IsNotNull(field, fieldName);

                    var reference =
                        field.GetValue(component)
                        as UnityEngine.Object;

                    Assert.IsTrue(
                        reference != null,
                        fieldName + " is not assigned."
                    );
                }
            }
        }
        finally
        {
            if (openedHere)
                EditorSceneManager.CloseScene(scene, true);
        }
    }
}
