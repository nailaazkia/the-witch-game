#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Editor utility to set up the video background for the Main Menu.
/// Converts Background_Menu from Image to RawImage, removes old shader-based
/// animation components, and adds the MainMenuVideoBackground script.
/// Use via: Tools -> Setup Video Background
/// </summary>
public class SetupVideoBackground : MonoBehaviour
{
    [MenuItem("Tools/Setup Video Background")]
    public static void Setup()
    {
        // --- 1. Check that the video file exists ---
        string videoPath = "Assets/StreamingAssets/menu_background.mp4";
        if (!System.IO.File.Exists(videoPath))
        {
            EditorUtility.DisplayDialog("Error",
                "Video file not found at:\n" + videoPath + "\n\n" +
                "Make sure 'menu_background.mp4' is in Assets/StreamingAssets/.",
                "OK");
            return;
        }

        // --- 2. Open the MainMenu scene ---
        string scenePath = "Assets/Scenes/MainMenu.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        if (!scene.IsValid())
        {
            EditorUtility.DisplayDialog("Error",
                "Could not open scene: " + scenePath, "OK");
            return;
        }

        // --- 3. Find Background_Menu GameObject ---
        GameObject bgObj = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            bgObj = FindChildRecursive(root.transform, "Background_Menu");
            if (bgObj != null) break;
        }

        if (bgObj == null)
        {
            EditorUtility.DisplayDialog("Error",
                "Could not find 'Background_Menu' in the MainMenu scene.", "OK");
            return;
        }

        // --- 4. Remove old shader-based components ---
        // Remove MainMenuBackgroundAnimator if present
        var oldAnimator = bgObj.GetComponent<MainMenuBackgroundAnimator>();
        if (oldAnimator != null)
        {
            DestroyImmediate(oldAnimator);
            Debug.Log("Removed old MainMenuBackgroundAnimator component.");
        }

        // --- 5. Switch from Image to RawImage ---
        // VideoPlayer outputs to a RenderTexture, which requires RawImage (not Image)
        Image oldImage = bgObj.GetComponent<Image>();
        RawImage rawImage = bgObj.GetComponent<RawImage>();

        if (oldImage != null && rawImage == null)
        {
            // Remove the old Image component
            // Reset material to default first (in case custom shader material was assigned)
            oldImage.material = null;
            DestroyImmediate(oldImage);
            Debug.Log("Removed old Image component.");

            // Add RawImage
            rawImage = bgObj.AddComponent<RawImage>();
            rawImage.color = Color.white;
            rawImage.raycastTarget = false; // Background doesn't need raycast
            Debug.Log("Added RawImage component.");
        }
        else if (rawImage == null)
        {
            rawImage = bgObj.AddComponent<RawImage>();
            rawImage.color = Color.white;
            rawImage.raycastTarget = false;
            Debug.Log("Added RawImage component.");
        }

        // --- 6. Add MainMenuVideoBackground script ---
        var videoBackground = bgObj.GetComponent<MainMenuVideoBackground>();
        if (videoBackground == null)
        {
            videoBackground = bgObj.AddComponent<MainMenuVideoBackground>();
            Debug.Log("Added MainMenuVideoBackground component.");
        }
        else
        {
            Debug.Log("MainMenuVideoBackground already present.");
        }

        // --- 7. Ensure RectTransform stretches to fill the screen ---
        RectTransform rect = bgObj.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // --- 8. Save ---
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        EditorUtility.DisplayDialog("Success",
            "Video background setup complete!\n\n" +
            "• Background_Menu now uses RawImage + VideoPlayer.\n" +
            "• Old shader animation components removed.\n" +
            "• Video: StreamingAssets/menu_background.mp4\n\n" +
            "Press Play to see the animated video background!",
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
