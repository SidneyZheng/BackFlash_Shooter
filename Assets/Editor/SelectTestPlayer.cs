using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class SelectTestPlayer
{
    private const string TestScenePath = "Assets/Scenes/SampleScene.unity";

    private static readonly Type HierarchyWindowType =
        typeof(EditorWindow).Assembly.GetType("UnityEditor.SceneHierarchyWindow");

    private static readonly MethodInfo SetExpanded = HierarchyWindowType?.GetMethod(
        "SetExpanded", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
        null, new[] { typeof(int), typeof(bool) }, null);

    static SelectTestPlayer()
    {
        SceneManager.sceneLoaded += (scene, _) => QueueSelection(scene);
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
                QueueSelection(SceneManager.GetActiveScene());
        };
    }

    private static void QueueSelection(Scene scene)
    {
        if (Application.isPlaying && scene.path == TestScenePath)
            EditorApplication.delayCall += () => SelectPlayer(scene);
    }

    private static void SelectPlayer(Scene scene)
    {
        if (!Application.isPlaying || !scene.isLoaded || SceneManager.GetActiveScene() != scene)
            return;

        GameObject player = Array.Find(scene.GetRootGameObjects(), root => root.name == "Player");
        if (player == null)
            return;

        Selection.activeGameObject = player;
        if (SetExpanded == null)
            return;

        // Use the existing Hierarchy window without opening it or giving it keyboard focus.
        foreach (UnityEngine.Object hierarchy in Resources.FindObjectsOfTypeAll(HierarchyWindowType))
        {
            SetExpanded.Invoke(hierarchy, new object[] { scene.handle, true });
            SetExpanded.Invoke(hierarchy, new object[] { player.GetInstanceID(), true });
        }
    }
}
