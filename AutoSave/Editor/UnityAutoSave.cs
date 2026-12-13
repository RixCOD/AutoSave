using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class UnityAutoSave
{
    private const string SaveBeforePlayKey = "UnityAutoSave.SaveBeforePlay";
    private const string AutoSaveAfterDelayKey = "UnityAutoSave.AutoSaveAfterDelay";
    private const string DelayMillisecondsKey = "UnityAutoSave.DelayMilliseconds";
    private const int DefaultDelayMilliseconds = 1000;

    private static double lastSceneChangeTime;
    private static bool hasPendingAutoSave;

    static UnityAutoSave()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorApplication.update += OnEditorUpdate;
        EditorSceneManager.sceneDirtied += OnSceneDirtied;
    }

    internal static bool SaveBeforePlay
    {
        get { return EditorPrefs.GetBool(SaveBeforePlayKey, true); }
        set
        {
            if (SaveBeforePlay != value)
            {
                EditorPrefs.SetBool(SaveBeforePlayKey, value);
            }
        }
    }

    internal static bool AutoSaveAfterDelay
    {
        get { return EditorPrefs.GetBool(AutoSaveAfterDelayKey, true); }
        set
        {
            if (AutoSaveAfterDelay == value)
            {
                return;
            }

            EditorPrefs.SetBool(AutoSaveAfterDelayKey, value);
            if (!value)
            {
                hasPendingAutoSave = false;
            }
        }
    }

    internal static int DelayMilliseconds
    {
        get { return EditorPrefs.GetInt(DelayMillisecondsKey, DefaultDelayMilliseconds); }
        set
        {
            int delay = Mathf.Clamp(value, 100, 10000);
            if (DelayMilliseconds == delay)
            {
                return;
            }

            EditorPrefs.SetInt(DelayMillisecondsKey, delay);
        }
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            hasPendingAutoSave = false;
            if (SaveBeforePlay)
            {
                SaveDirtyScenes("before entering Play Mode");
            }
        }
    }

    private static void OnSceneDirtied(Scene scene)
    {
        if (!AutoSaveAfterDelay || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        lastSceneChangeTime = EditorApplication.timeSinceStartup;
        hasPendingAutoSave = true;
    }

    private static void OnEditorUpdate()
    {
        if (!hasPendingAutoSave || !AutoSaveAfterDelay ||
            EditorApplication.isPlayingOrWillChangePlaymode ||
            EditorApplication.isCompiling || EditorApplication.isUpdating ||
            EditorApplication.timeSinceStartup - lastSceneChangeTime <
                DelayMilliseconds / 1000d)
        {
            return;
        }

        hasPendingAutoSave = false;
        SaveDirtyScenes("after the configured delay");
    }

    private static void SaveDirtyScenes(string reason)
    {
        bool foundDirtyScene = false;
        bool allSavesSucceeded = true;

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded || !scene.isDirty)
            {
                continue;
            }

            foundDirtyScene = true;
            if (string.IsNullOrEmpty(scene.path))
            {
                Debug.LogWarning(
                    "Autosave skipped an unsaved scene. Save it manually once so Unity has a file path.");
                allSavesSucceeded = false;
                continue;
            }

            if (!EditorSceneManager.SaveScene(scene, scene.path))
            {
                Debug.LogError("Autosave failed for scene '" + scene.name + "' (" + reason + ").");
                allSavesSucceeded = false;
            }
        }

        if (foundDirtyScene && allSavesSucceeded)
        {
            Debug.Log("Autosaved dirty scenes " + reason + ".");
        }
    }
}

internal sealed class UnityAutoSaveWindow : EditorWindow
{
    [MenuItem("Tools/Auto Save Settings")]
    private static void Open()
    {
        GetWindow<UnityAutoSaveWindow>("Auto Save");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Scene Auto Save", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        UnityAutoSave.SaveBeforePlay = EditorGUILayout.Toggle(
            "Save Before Play Mode", UnityAutoSave.SaveBeforePlay);
        UnityAutoSave.AutoSaveAfterDelay = EditorGUILayout.Toggle(
            "Auto Save After Delay", UnityAutoSave.AutoSaveAfterDelay);

        using (new EditorGUI.DisabledScope(!UnityAutoSave.AutoSaveAfterDelay))
        {
            UnityAutoSave.DelayMilliseconds = EditorGUILayout.IntSlider(
                "Delay (milliseconds)", UnityAutoSave.DelayMilliseconds, 100, 10000);
        }

        EditorGUILayout.HelpBox(
            "Dirty scenes are saved after they have been unchanged for the selected delay. "
            + "Save a new scene manually once to give it a file path.",
            MessageType.Info);
    }
}
