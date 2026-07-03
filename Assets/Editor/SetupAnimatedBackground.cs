#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Editor utility to automatically set up the animated main menu background.
/// Creates the material, assigns it to Background_Menu, and adds the animator script.
/// Use via: Tools -> Setup Animated Background
/// </summary>
public class SetupAnimatedBackground : MonoBehaviour
{
    [MenuItem("Tools/Setup Animated Background")]
    public static void Setup()
    {
        // --- 1. Load or find required assets ---
        Shader shader = Shader.Find("UI/MainMenuBackground");
        if (shader == null)
        {
            EditorUtility.DisplayDialog("Error",
                "Shader 'UI/MainMenuBackground' not found.\n" +
                "Make sure MainMenuBackground.shader exists in Assets/Shaders/.",
                "OK");
            return;
        }

        Texture2D mainTex = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Graphics/Backgrounds/menu.png");
        Texture2D maskTex = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Graphics/Backgrounds/menu_mask.png");

        if (mainTex == null || maskTex == null)
        {
            EditorUtility.DisplayDialog("Error",
                "Could not find menu.png or menu_mask.png in Assets/Graphics/Backgrounds/.\n" +
                "Make sure both textures exist.",
                "OK");
            return;
        }

        // --- 2. Create or update the material ---
        string matPath = "Assets/Graphics/Backgrounds/menu_animated_mat.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
            Debug.Log("Created new material at: " + matPath);
        }
        else
        {
            mat.shader = shader;
            Debug.Log("Updated existing material at: " + matPath);
        }

        mat.SetTexture("_MainTex", mainTex);
        mat.SetTexture("_MaskTex", maskTex);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();

        // --- 3. Open the MainMenu scene ---
        string scenePath = "Assets/Scenes/MainMenu.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        if (!scene.IsValid())
        {
            EditorUtility.DisplayDialog("Error",
                "Could not open scene: " + scenePath,
                "OK");
            return;
        }

        // --- 4. Find Background_Menu GameObject ---
        GameObject bgObj = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            bgObj = FindChildRecursive(root.transform, "Background_Menu");
            if (bgObj != null) break;
        }

        if (bgObj == null)
        {
            EditorUtility.DisplayDialog("Error",
                "Could not find 'Background_Menu' GameObject in the MainMenu scene.",
                "OK");
            return;
        }

        // --- 5. Assign the material to the Image component ---
        Image image = bgObj.GetComponent<Image>();
        if (image == null)
        {
            EditorUtility.DisplayDialog("Error",
                "'Background_Menu' does not have an Image component.",
                "OK");
            return;
        }

        image.material = mat;
        Debug.Log("Assigned animated material to Background_Menu Image.");

        // --- 6. Add the animator script if not already present ---
        MainMenuBackgroundAnimator animator =
            bgObj.GetComponent<MainMenuBackgroundAnimator>();
        if (animator == null)
        {
            bgObj.AddComponent<MainMenuBackgroundAnimator>();
            Debug.Log("Added MainMenuBackgroundAnimator component.");
        }
        else
        {
            Debug.Log("MainMenuBackgroundAnimator already present.");
        }

        // --- 7. Mark scene dirty and save ---
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        EditorUtility.DisplayDialog("Success",
            "Animated background setup complete!\n\n" +
            "• Material created/updated at:\n  " + matPath + "\n" +
            "• Background_Menu configured with custom shader.\n" +
            "• MainMenuBackgroundAnimator component added.\n\n" +
            "Press Play to see the animation!",
            "OK");
    }

    private static GameObject FindChildRecursive(Transform parent, string name)
    {
        if (parent.gameObject.name == name)
            return parent.gameObject;

        for (int i = 0; i < parent.childCount; i++)
        {
            GameObject found = FindChildRecursive(parent.GetChild(i), name);
            if (found != null)
                return found;
        }
        return null;
    }
}
#endif
