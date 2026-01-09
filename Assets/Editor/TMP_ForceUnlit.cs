using UnityEngine;
using UnityEditor;

public class TMP_ForceUnlit
{
    [MenuItem("Tools/TMP/Force All TMP Materials To Unlit")]
    static void ForceTMPUnlit()
    {
        // Try all known unlit TMP shaders (order matters)
        string[] possibleShaders =
        {
            "TextMeshPro/Distance Field (URP)",
            "TextMeshPro/Distance Field",
            "TextMeshPro/Mobile/Distance Field"
        };

        Shader unlitShader = null;

        foreach (string shaderName in possibleShaders)
        {
            unlitShader = Shader.Find(shaderName);
            if (unlitShader != null)
            {
                Debug.Log("Using TMP shader: " + shaderName);
                break;
            }
        }

        if (unlitShader == null)
        {
            Debug.LogError("No unlit TMP shader found. Import TMP Essential Resources.");
            return;
        }

        string[] materialGuids = AssetDatabase.FindAssets("t:Material");
        int converted = 0;

        foreach (string guid in materialGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat == null || mat.shader == null)
                continue;

            if (!mat.shader.name.Contains("TextMeshPro"))
                continue;

            if (mat.shader == unlitShader)
                continue;

            mat.shader = unlitShader;

            mat.DisableKeyword("UNDERLAY_ON");
            mat.DisableKeyword("GLOW_ON");
            mat.DisableKeyword("BEVEL_ON");
            mat.DisableKeyword("OUTLINE_ON");

            EditorUtility.SetDirty(mat);
            converted++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"TMP Force Unlit complete. Converted {converted} materials.");
    }
}
