using System;
using System.Reflection;
using UnityEditor;
using TMPro;
using UnityEngine;

public static class ClearTMPEventHandlers
{
	[MenuItem("Tools/TextMeshPro/Clear Stale Event Handlers")]
	public static void ClearHandlers()
	{
		int cleared = 0;
		Type eventManagerType = typeof(TMPro_EventManager);

		// Find all static fields in TMPro_EventManager
		var fields = eventManagerType.GetFields(BindingFlags.Static | BindingFlags.NonPublic);
		foreach (var field in fields)
		{
			if (field.FieldType.Name.Contains("MulticastDelegate"))
			{
				field.SetValue(null, null);
				cleared++;
			}
		}

		Debug.Log($"✅ Cleared {cleared} stale TMP event handlers.");
	}
}
