using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class GameMonumentAPIClient
{
	private readonly string apiKey;
	private const string baseUrl = "https://gamemonument.com/api/v1";

	public GameMonumentAPIClient(string key)
	{
		apiKey = key;
	}

	// -------------------------------
	// Generic API fetcher
	// -------------------------------
	private async Task<List<T>> GetFromAPI<T>(string url)
	{
		using (UnityWebRequest req = UnityWebRequest.Get(url))
		{
			req.SetRequestHeader("x-api-key", apiKey);
			req.SetRequestHeader("Content-Type", "application/json");

			var op = req.SendWebRequest();
			while (!op.isDone)
				await Task.Yield();

			if (req.result != UnityWebRequest.Result.Success)
			{
				Debug.LogError($"❌ API Error: {req.error}\n{req.downloadHandler.text}");
				return new List<T>();
			}

			string json = req.downloadHandler.text;
			if (string.IsNullOrEmpty(json))
			{
				Debug.LogWarning($"⚠️ Empty response for {url}");
				return new List<T>();
			}

			var list = new List<T>(JsonHelper.FromJson<T>(json));
			list.RemoveAll(item => item == null);
			return list;
		}
	}

	// -------------------------------
	// Endpoint Methods
	// -------------------------------

	public async Task<CompanyData> GetCompanyInfo()
	{
		string url = $"{baseUrl}/company";
		using (UnityWebRequest req = UnityWebRequest.Get(url))
		{
			req.SetRequestHeader("x-api-key", apiKey);
			req.SetRequestHeader("Content-Type", "application/json");

			var op = req.SendWebRequest();
			while (!op.isDone)
				await Task.Yield();

			if (req.result != UnityWebRequest.Result.Success)
			{
				Debug.LogError($"Failed to fetch company: {req.error}");
				return null;
			}

			return JsonUtility.FromJson<CompanyData>(req.downloadHandler.text);
		}
	}

	public async Task<List<GameData>> GetGames() =>
		await GetFromAPI<GameData>($"{baseUrl}/games");

	public async Task<List<CampaignData>> GetCampaigns(string gameSlug) =>
		await GetFromAPI<CampaignData>($"{baseUrl}/campaigns?game_slug={gameSlug}");

	public async Task<List<MonumentData>> GetMonuments(string campaignSlug) =>
		await GetFromAPI<MonumentData>($"{baseUrl}/monuments?campaign_slug={campaignSlug}");

	// -------------------------------
	// Purchases API (merged functionality)
	// -------------------------------

	public async Task<List<PurchasedMonumentData>> GetPurchases(
		int? gameId = null,
		int? campaignId = null,
		int? monumentId = null,
		int limit = 50,
		int offset = 0)
	{
		string url = BuildPurchasesURL(gameId, campaignId, monumentId, limit, offset);
		return await GetFromAPI<PurchasedMonumentData>(url);
	}

	private string BuildPurchasesURL(
		int? gameId = null,
		int? campaignId = null,
		int? monumentId = null,
		int limit = 50,
		int offset = 0)
	{
		List<string> parameters = new();

		if (gameId.HasValue) parameters.Add($"gameId={gameId}");
		if (campaignId.HasValue) parameters.Add($"campaignId={campaignId}");
		if (monumentId.HasValue) parameters.Add($"monumentId={monumentId}");

		parameters.Add($"limit={limit}");
		parameters.Add($"offset={offset}");

		string url = $"{baseUrl}/purchases";
		if (parameters.Count > 0)
			url += "?" + string.Join("&", parameters);

		return url;
	}
}
