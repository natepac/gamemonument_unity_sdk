using TMPro;
using UnityEngine;

[System.Serializable]
public class MonumentTextFieldData
{
	public TMP_Text textField;
	[Tooltip("Maximum number of characters this field supports.")]
	public int maxCharacters = 20;
}