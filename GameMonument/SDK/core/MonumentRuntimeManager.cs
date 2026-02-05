using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MonumentRuntimeManager : MonoBehaviour
{
	[Header("API Configuration")]
	public string apiKey = "";
	private GameMonumentAPIClient client;

	private List<PurchasedMonumentData> cachedPurchases = new List<PurchasedMonumentData>();

	private async void Awake()
	{
		await RefreshPurchases(); // Fetch once at scene start
	}

	public async Task RefreshPurchases()
	{
		if (string.IsNullOrEmpty(apiKey))
		{
			Debug.LogError("[MonumentRuntimeManager] No API key set.");
			return;
		}

		if (client == null)
		{
			client = new GameMonumentAPIClient(apiKey);
		}

		Debug.Log("[MonumentRuntimeManager] Fetching purchase data...");
		cachedPurchases = await client.GetPurchases();

		if (cachedPurchases == null || cachedPurchases.Count == 0)
		{
			Debug.LogWarning("[MonumentRuntimeManager] No purchases found.");
			return;
		}

		Debug.Log($"[MonumentRuntimeManager] Found {cachedPurchases.Count} purchases. Applying to scene...");

		MonumentContainerComponent[] containers = FindObjectsOfType<MonumentContainerComponent>();

		foreach (MonumentContainerComponent container in containers)
		{
			container.PopulateWithPurchases(cachedPurchases);
		}

		Debug.Log("[MonumentRuntimeManager] Monument data applied successfully.");
	}
}
