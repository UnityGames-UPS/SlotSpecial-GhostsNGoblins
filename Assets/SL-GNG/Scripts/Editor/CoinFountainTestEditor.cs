using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CoinFountainTest))]
public class CoinFountainTestEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var preview = (CoinFountainTest)target;
        using (new EditorGUI.DisabledScope(!preview.CanPreview))
        {
            if (GUILayout.Button("Play Coin Fountain")) preview.PlayPreview();
            if (GUILayout.Button("Stop")) preview.StopPreview();
        }
    }
}

