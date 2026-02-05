using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class MonumentComponent : MonoBehaviour
{
	[Header("Name Fields (split inscription lines)")]
	public List<MonumentTextFieldData> nameFields = new List<MonumentTextFieldData>();

	[Header("Message Fields (split inscription lines)")]
	public List<MonumentTextFieldData> messageFields = new List<MonumentTextFieldData>();

	/// <summary>
	/// Automatically finds TMP text fields in children using the naming convention:
	/// Name, Name2, Name3, Message, Message2, Message3, etc.
	/// </summary>
	public void AutoAssignFields()
	{
		nameFields.Clear();
		messageFields.Clear();

		TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);

		foreach (TMP_Text t in texts)
		{
			string lower = t.name.ToLower();

			if (lower.StartsWith("name"))
			{
				int capacity = ExtractNumberFromName(lower, 20); // default 20 chars
				nameFields.Add(new MonumentTextFieldData { textField = t, maxCharacters = capacity });
			}
			else if (lower.StartsWith("message"))
			{
				int capacity = ExtractNumberFromName(lower, 30);
				messageFields.Add(new MonumentTextFieldData { textField = t, maxCharacters = capacity });
			}
		}

		Debug.Log($"Auto-assigned {nameFields.Count} name fields and {messageFields.Count} message fields on {gameObject.name}.");
	}

	private int ExtractNumberFromName(string name, int defaultMax)
	{
		for (int i = name.Length - 1; i >= 0; i--)
		{
			if (char.IsDigit(name[i]))
			{
				string numPart = name.Substring(i).Trim();
				if (int.TryParse(numPart, out int number))
				{
					// Optional rule: scale by number, or just treat as label
					return defaultMax;
				}
			}
		}
		return defaultMax;
	}

	/// <summary>
	/// Populates all name/message TMP fields with text split across max-character limits.
	/// </summary>
	public void PopulateFields(string nameText, string messageText)
	{
		AssignToFields(nameFields, nameText);
		AssignToFields(messageFields, messageText);
	}

	private void AssignToFields(List<MonumentTextFieldData> fields, string source)
	{
		if (fields == null || fields.Count == 0)
			return;

		if (string.IsNullOrWhiteSpace(source))
		{
			foreach (MonumentTextFieldData field in fields)
			{
				if (field.textField != null)
					field.textField.text = string.Empty;
			}
			return;
		}

		// Split the input string into words
		string[] words = source.Split(new char[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
		int fieldIndex = 0;
		string currentLine = "";

		foreach (string word in words)
		{
			if (fieldIndex >= fields.Count)
				break;

			MonumentTextFieldData currentField = fields[fieldIndex];
			if (currentField == null || currentField.textField == null)
				continue;

			string wordWithSpace = (currentLine.Length > 0 ? " " : "") + word;

			// Check if adding this word would overflow current field
			if (currentLine.Length + wordWithSpace.Length > currentField.maxCharacters)
			{
				// Compare which option results in less overflow:
				//  - keeping the word in this field (truncate word)
				//  - moving it to next field (leave this one shorter)
				int overflowIfStay = (currentLine.Length + wordWithSpace.Length) - currentField.maxCharacters;
				int underflowIfMove = currentField.maxCharacters - currentLine.Length;

				// If the overflow is smaller (word fits mostly), keep it here;
				// otherwise, push to next field.
				if (overflowIfStay < underflowIfMove)
				{
					// Add partial word to current field
					currentLine += wordWithSpace.Substring(0, currentField.maxCharacters - currentLine.Length);
					currentField.textField.text = currentLine.Trim();
					currentLine = "";

					// Move remainder of word to next field
					string leftover = wordWithSpace.Substring(currentField.maxCharacters - currentLine.Length).Trim();
					fieldIndex++;
					if (fieldIndex < fields.Count)
						currentLine = leftover;
				}
				else
				{
					// Save current field and start next with this word
					currentField.textField.text = currentLine.Trim();
					fieldIndex++;
					if (fieldIndex >= fields.Count)
						break;

					currentLine = word; // start next field
				}
			}
			else
			{
				// Word fits, add it to the current line
				currentLine += wordWithSpace;
			}
		}

		// Write the last bit
		if (fieldIndex < fields.Count && fields[fieldIndex].textField != null)
		{
			fields[fieldIndex].textField.text = currentLine.Trim();
			fieldIndex++;
		}

		// Clear any remaining fields
		for (int i = fieldIndex; i < fields.Count; i++)
		{
			if (fields[i].textField != null)
				fields[i].textField.text = "";
		}
	}


#if UNITY_EDITOR
	[ContextMenu("Auto Assign TMP Fields")]
	private void ContextAutoAssign()
	{
		AutoAssignFields();
		UnityEditor.EditorUtility.SetDirty(this);
	}
#endif
}
