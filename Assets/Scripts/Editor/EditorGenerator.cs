using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

[CustomEditor (typeof (CreateCharacters))]
public class EditorGenerator : Editor
{
    public override void OnInspectorGUI() {
		CreateCharacters createCharacters = (CreateCharacters)target;
		base.OnInspectorGUI();

		if (GUILayout.Button ("Generate Prototypes")) {
			createCharacters.CreateTheCharacters();
		}
	}
}
