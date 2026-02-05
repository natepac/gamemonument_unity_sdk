using UnityEngine;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class MonumentContainerComponent : MonoBehaviour
{
	[Header("Monument Data (read-only)")]
	public MonumentData monumentData;

	[Header("Scene Prefab References")]
	public GameObject[] sceneMonuments;

	public void PopulateWithPurchases(List<PurchasedMonumentData> purchases)
	{
		if (purchases == null || purchases.Count == 0)
			return;

		List<PurchasedMonumentData> relevant = purchases.FindAll(p => p.monumentId == monumentData.id);
		if (relevant.Count == 0)
			return;

		for (int i = 0; i < sceneMonuments.Length && i < relevant.Count; i++)
		{
			GameObject prefab = sceneMonuments[i];
			if (prefab == null)
				continue;

			MonumentComponent monument = prefab.GetComponent<MonumentComponent>();
			if (monument == null)
			{
				Debug.LogWarning($"No MonumentComponent on {prefab.name}");
				continue;
			}

			PurchasedMonumentData purchase = relevant[i];
			monument.PopulateFields(purchase.ownerName, purchase.personalMessage);
		}

		Debug.Log($"[MonumentContainerComponent] Populated {relevant.Count} purchase(s) for '{monumentData.title}'.");
	}


}
