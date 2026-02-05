using UnityEngine;
using UnityEditor;
using TMPro;

[CustomEditor(typeof(MonumentComponent))]
public class MonumentComponentEditor : Editor
{
	private MonumentComponent component;

	private bool showNames = true;
	private bool showMessages = true;

	private void OnEnable()
	{
		component = (MonumentComponent)target;
	}

	public override void OnInspectorGUI()
	{
		DrawHeader();

		EditorGUILayout.Space(4);

		DrawFieldGroup("Name Fields", component.nameFields, ref showNames);
		DrawFieldGroup("Message Fields", component.messageFields, ref showMessages);

		EditorGUILayout.Space(6);

		if (GUILayout.Button("Auto Assign TMP Fields", GUILayout.Height(24)))
		{
			component.AutoAssignFields();
			EditorUtility.SetDirty(component);
		}
	}

	private void DrawHeader()
	{
		GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel)
		{
			fontSize = 14
		};

		EditorGUILayout.LabelField("Monument Component", titleStyle);
		EditorGUILayout.HelpBox("Assign TMP fields and visualize character limits for Name and Message sections.", MessageType.Info);
	}

	private void DrawFieldGroup(string label, System.Collections.Generic.List<MonumentTextFieldData> list, ref bool foldout)
	{
		EditorGUILayout.BeginVertical("box");
		foldout = EditorGUILayout.Foldout(foldout, label, true);
		if (!foldout)
		{
			EditorGUILayout.EndVertical();
			return;
		}

		if (list == null || list.Count == 0)
		{
			EditorGUILayout.HelpBox("No TMP fields assigned.", MessageType.Warning);
			EditorGUILayout.EndVertical();
			return;
		}

		// --- Optional header row for clarity ---
		EditorGUILayout.BeginHorizontal();
		GUILayout.Label("TMP Reference", EditorStyles.boldLabel, GUILayout.Width(200));
		GUILayout.Label("Current", EditorStyles.boldLabel, GUILayout.Width(100));
		GUILayout.Label("Max", EditorStyles.boldLabel, GUILayout.Width(100));
		EditorGUILayout.EndHorizontal();

		// --- Draw each entry ---
		for (int i = 0; i < list.Count; i++)
		{
			MonumentTextFieldData field = list[i];
			if (field == null)
				continue;

			EditorGUILayout.BeginHorizontal();

			// TMP reference object field
			field.textField = (TMP_Text)EditorGUILayout.ObjectField(field.textField, typeof(TMP_Text), true, GUILayout.Width(200));

			// Determine current length safely
			int currentLength = 0;
			if (field.textField != null && field.textField.text != null)
				currentLength = field.textField.text.Length;

			// Read-only Current box (always visible, never editable)
			GUI.enabled = false;
			EditorGUILayout.TextField(currentLength.ToString(), GUILayout.Width(100));
			GUI.enabled = true;

			// Editable Max box (plain text, no slider)
			string newMaxStr = EditorGUILayout.TextField(field.maxCharacters.ToString(), GUILayout.Width(100));
			if (int.TryParse(newMaxStr, out int newMax))
			{
				if (newMax != field.maxCharacters)
				{
					field.maxCharacters = Mathf.Max(0, newMax);
					EditorUtility.SetDirty(component);
					PrefabUtility.RecordPrefabInstancePropertyModifications(component);
					SceneView.RepaintAll();
				}
			}

			EditorGUILayout.EndHorizontal();
		}

		EditorGUILayout.EndVertical();
	}

}
