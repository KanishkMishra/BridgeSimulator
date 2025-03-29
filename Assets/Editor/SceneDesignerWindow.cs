using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

public class SceneDesignerWindow : EditorWindow
{
    private int selectedSceneIndex = 0;
    private string[] scenePaths;
    private string[] sceneNames;
    private string currentLoadedScene;

    private int selectedPrefabIndex = 0;
    private List<GameObject> prefabOptions = new List<GameObject>();
    private string[] prefabNames;
    private List<GameObject> selectedPrefabs = new List<GameObject>();

    private int selectedBridgeIndex = 0;
    private List<GameObject> bridgeOptions = new List<GameObject>();
    private string[] bridgeNames;

    private bool enableSkyManager = false;
    private GameObject skyManager;
    private int selectedSkyboxIndex = -1;
    private Material[] skyboxMaterials;
    private string[] skyboxNames;
    private float skySpeed = 0.5f;

    [MenuItem("Window/Scene Designer")]
    static void OpenWindow()
    {
        SceneDesignerWindow window = (SceneDesignerWindow)GetWindow(typeof(SceneDesignerWindow));
        window.minSize = new Vector2(600, 400);
        window.Show();
    }

    private void OnEnable()
    {
        LoadScenes();
        LoadPrefabs();
        LoadBridges();
        LoadSkyboxMaterials();
        UpdateLoadedScene();
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    private void OnDisable()
    {
        EditorSceneManager.sceneOpened -= OnSceneOpened;
    }

    private void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        UpdateLoadedScene();
    }

    private void OnGUI()
    {
        GUILayout.Label("Select Scene:", EditorStyles.boldLabel);
        selectedSceneIndex = EditorGUILayout.Popup("Scene", selectedSceneIndex, sceneNames);

        GUILayout.Space(10);
        if (GUILayout.Button("Load Scene"))
        {
            LoadSelectedScene();
        }

        bool sceneIsLoaded = IsSelectedSceneLoaded();
        GUI.enabled = sceneIsLoaded;

        GUILayout.Space(10);
        GUILayout.Label("Select Prefabs:", EditorStyles.boldLabel);
        selectedPrefabIndex = EditorGUILayout.Popup("Prefab", selectedPrefabIndex, prefabNames);

        if (GUILayout.Button("Add Prefab to List") && prefabOptions.Count > 0)
        {
            GameObject selectedPrefab = prefabOptions[selectedPrefabIndex];
            if (!selectedPrefabs.Contains(selectedPrefab))
            {
                selectedPrefabs.Add(selectedPrefab);
            }
        }

        GUILayout.Space(5);
        GUILayout.Label("Selected Prefabs:", EditorStyles.boldLabel);
        for (int i = 0; i < selectedPrefabs.Count; i++)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(selectedPrefabs[i].name, GUILayout.Width(200));

            if (GUILayout.Button("X", GUILayout.Width(30)))
            {
                selectedPrefabs.RemoveAt(i);
                break;
            }

            GUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Add Selected Prefabs to Scene"))
        {
            AddSelectedPrefabsToScene();
        }

        GUILayout.Space(10);
        GUILayout.Label("Select Bridge:", EditorStyles.boldLabel);
        selectedBridgeIndex = EditorGUILayout.Popup("Bridge", selectedBridgeIndex, bridgeNames);

        if (GUILayout.Button("Add Bridge to Scene"))
        {
            AddPrefabToScene(bridgeOptions, selectedBridgeIndex);
        }

        GUI.enabled = true;

        GUILayout.Space(20);
        enableSkyManager = EditorGUILayout.Toggle("Enable Sky Manager", enableSkyManager);

        if (enableSkyManager)
        {
            if (skyManager == null)
            {
                CreateSkyManager();
            }

            GUILayout.Space(10);
            GUILayout.Label("Select Skybox:", EditorStyles.boldLabel);
            selectedSkyboxIndex = EditorGUILayout.Popup("Skybox", selectedSkyboxIndex, skyboxNames);

            GUILayout.Space(5);
            GUILayout.Label("Sky Speed:", EditorStyles.boldLabel);
            skySpeed = EditorGUILayout.Slider(skySpeed, 0f, 1f);

            GUI.enabled = (selectedSkyboxIndex >= 0);
            if (GUILayout.Button("Add Skybox"))
            {
                ApplySkybox();
            }
            GUI.enabled = true;
        }
        else if (skyManager != null)
        {
            DestroyImmediate(skyManager);
        }
    }

    private void LoadScenes()
    {
        string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
        List<string> tempPaths = new List<string>();
        List<string> tempNames = new List<string>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetDirectoryName(path).Replace("\\", "/") == "Assets/Scenes")
            {
                tempPaths.Add(path);
                tempNames.Add(System.IO.Path.GetFileNameWithoutExtension(path));
            }
        }

        scenePaths = tempPaths.ToArray();
        sceneNames = tempNames.ToArray();
    }

    private void LoadPrefabs()
    {
        LoadPrefabsFromFolder("Assets/LowpolyStreetPack/Prefabs/", out prefabOptions, out prefabNames);
    }

    private void LoadBridges()
    {
        LoadPrefabsFromFolder("Assets/LowpolyStreetPack/Prefabs/Roads/Bridges/", out bridgeOptions, out bridgeNames);
    }

    private void LoadPrefabsFromFolder(string folderPath, out List<GameObject> prefabList, out string[] prefabNamesArray)
    {
        prefabList = new List<GameObject>();
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { folderPath });
        prefabNamesArray = new string[guids.Length];

        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            prefabList.Add(prefab);
            prefabNamesArray[i] = prefab.name;
        }
    }

    private void LoadSkyboxMaterials()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Scenes" });
        skyboxMaterials = new Material[guids.Length];
        skyboxNames = new string[guids.Length];

        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            skyboxMaterials[i] = AssetDatabase.LoadAssetAtPath<Material>(path);
            skyboxNames[i] = skyboxMaterials[i].name;
        }
    }

    private void CreateSkyManager()
    {
        skyManager = new GameObject("SkyManager");
        skyManager.AddComponent<SkyManager>();
    }

    private void ApplySkybox()
    {
        if (skyManager != null && selectedSkyboxIndex >= 0)
        {
            RenderSettings.skybox = skyboxMaterials[selectedSkyboxIndex];
            EditorUtility.SetDirty(RenderSettings.skybox);
            Debug.Log("Skybox applied: " + skyboxMaterials[selectedSkyboxIndex].name);
        }
    }

    private void LoadSelectedScene()
    {
        if (scenePaths.Length > 0)
        {
            string scenePath = scenePaths[selectedSceneIndex];
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("No scene available in Assets/Scenes.");
        }
    }

    private void UpdateLoadedScene()
    {
        currentLoadedScene = SceneManager.GetActiveScene().path;
    }

    private bool IsSelectedSceneLoaded()
    {
        return scenePaths.Length > 0 && currentLoadedScene == scenePaths[selectedSceneIndex];
    }
    private void AddSelectedPrefabsToScene()
    {
        foreach (var prefab in selectedPrefabs)
        {
            if (prefab != null)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Undo.RegisterCreatedObjectUndo(instance, "Add Prefab");
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                Debug.Log($"Added {prefab.name} to scene.");
            }
        }
        selectedPrefabs.Clear();
    }
    private void AddPrefabToScene(List<GameObject> prefabList, int selectedIndex)
    {
        if (prefabList.Count > 0)
        {
            GameObject prefab = prefabList[selectedIndex];
            if (prefab != null)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Undo.RegisterCreatedObjectUndo(instance, "Add Bridge");
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                Debug.Log($"Added {prefab.name} to scene.");
            }
        }
    }

}
