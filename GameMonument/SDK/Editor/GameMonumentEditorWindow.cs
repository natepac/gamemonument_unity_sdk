using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;

public class GameMonumentEditorWindow : EditorWindow
{
	// ---------- Persistent keys ----------
	private const string PREF_API_KEY = "GameMonumentAPIKey";
	private const string PREF_COMPANY_NAME = "GameMonumentCompanyName";
	private const string PREF_SELECTED_GAME_INDEX = "GM_SelectedGameIndex";
	private const string PREF_SELECTED_CAMPAIGN_INDEX = "GM_SelectedCampaignIndex";
	private const string PREF_SELECTED_MONUMENT_INDEX = "GM_SelectedMonumentIndex";
	private const string PREF_SELECTED_GAME_SLUG = "GM_SelectedGameSlug";
	private const string PREF_SELECTED_CAMPAIGN_SLUG = "GM_SelectedCampaignSlug";
	private const string PREF_SELECTED_MONUMENT_SLUG = "GM_SelectedMonumentSlug";

	// ---------- State ----------
	private string apiKey = string.Empty;
	private string companyName = "Not Connected";

	private List<GameData> games = new List<GameData>();
	private List<CampaignData> campaigns = new List<CampaignData>();
	private List<MonumentData> monuments = new List<MonumentData>();

	private int selectedGameIndex = -1;
	private int selectedCampaignIndex = -1;
	private int selectedMonumentIndex = -1;

	private string selectedGameSlug = string.Empty;
	private string selectedCampaignSlug = string.Empty;
	private string selectedMonumentSlug = string.Empty;

	private bool isFetchingCompany = false;
	private bool isFetchingGames = false;
	private bool isFetchingCampaigns = false;
	private bool isFetchingMonuments = false;

	// ---------- Styles ----------
	private GUIStyle titleStyle;
	private GUIStyle stepTitleStyle;
	private GUIStyle subtleStyle;
	private GUIStyle badgeDone;
	private GUIStyle badgeTodo;

	// ---------- Runtime Preview ----------
	private bool hasPreviewApplied = false;
	private static Dictionary<TMP_Text, string> originalTextBackup = new Dictionary<TMP_Text, string>();

	[MenuItem("Game Monument/Setup")]
	public static void ShowWindow()
	{
		GetWindow<GameMonumentEditorWindow>("Game Monument SDK");
	}

	private void OnEnable()
	{
		apiKey = EditorPrefs.GetString(PREF_API_KEY, string.Empty);
		companyName = EditorPrefs.GetString(PREF_COMPANY_NAME, "Not Connected");

		selectedGameIndex = EditorPrefs.GetInt(PREF_SELECTED_GAME_INDEX, -1);
		selectedCampaignIndex = EditorPrefs.GetInt(PREF_SELECTED_CAMPAIGN_INDEX, -1);
		selectedMonumentIndex = EditorPrefs.GetInt(PREF_SELECTED_MONUMENT_INDEX, -1);

		selectedGameSlug = EditorPrefs.GetString(PREF_SELECTED_GAME_SLUG, string.Empty);
		selectedCampaignSlug = EditorPrefs.GetString(PREF_SELECTED_CAMPAIGN_SLUG, string.Empty);
		selectedMonumentSlug = EditorPrefs.GetString(PREF_SELECTED_MONUMENT_SLUG, string.Empty);

		BuildStyles();

		if (!string.IsNullOrEmpty(apiKey) && companyName != "Not Connected")
		{
			EditorApplication.delayCall += async () => await RehydrateState();
		}
	}

	private void OnDisable()
	{
		EditorPrefs.SetString(PREF_API_KEY, apiKey);
		EditorPrefs.SetString(PREF_COMPANY_NAME, companyName);
		EditorPrefs.SetInt(PREF_SELECTED_GAME_INDEX, selectedGameIndex);
		EditorPrefs.SetInt(PREF_SELECTED_CAMPAIGN_INDEX, selectedCampaignIndex);
		EditorPrefs.SetInt(PREF_SELECTED_MONUMENT_INDEX, selectedMonumentIndex);
		EditorPrefs.SetString(PREF_SELECTED_GAME_SLUG, selectedGameSlug);
		EditorPrefs.SetString(PREF_SELECTED_CAMPAIGN_SLUG, selectedCampaignSlug);
		EditorPrefs.SetString(PREF_SELECTED_MONUMENT_SLUG, selectedMonumentSlug);
	}

	private void BuildStyles()
	{
		titleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16 };
		stepTitleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13 };
		subtleStyle = new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Italic };
		badgeDone = new GUIStyle(EditorStyles.helpBox) { alignment = TextAnchor.MiddleCenter };
		badgeDone.normal.textColor = Color.green;
		badgeTodo = new GUIStyle(EditorStyles.helpBox) { alignment = TextAnchor.MiddleCenter };
		badgeTodo.normal.textColor = Color.gray;
	}

	private void OnGUI()
	{
		GUILayout.Space(6);
		EditorGUILayout.LabelField("Game Monument SDK", titleStyle);
		EditorGUILayout.LabelField("Connect • Select Game • Select Campaign • Select Monuments", subtleStyle);
		GUILayout.Space(8);

		DrawProgress();
		GUILayout.Space(8);

		DrawStepCompany();
		GUILayout.Space(6);
		DrawStepGame();
		GUILayout.Space(6);
		DrawStepCampaign();
		GUILayout.Space(6);
		DrawStepMonuments();
		GUILayout.Space(8);
		DrawStepRuntimePopulate();
	}

	private void DrawProgress()
	{
		EditorGUILayout.BeginHorizontal();
		DrawPill(companyName != "Not Connected", "1. Company");
		DrawPill(selectedGameIndex >= 0, "2. Game");
		DrawPill(selectedCampaignIndex >= 0, "3. Campaign");
		DrawPill(selectedMonumentIndex >= 0, "4. Monuments");
		EditorGUILayout.EndHorizontal();
	}

	private void DrawPill(bool done, string text)
	{
		GUIStyle style = done ? badgeDone : badgeTodo;
		GUILayout.Label(text, style, GUILayout.Height(22));
	}

	// -------- Step 1: Company --------
	private void DrawStepCompany()
	{
		EditorGUILayout.BeginVertical("box");
		EditorGUILayout.LabelField("Step 1 — Company", stepTitleStyle);

		string newKey = EditorGUILayout.TextField("API Key", apiKey);
		if (newKey != apiKey)
		{
			apiKey = newKey;
			EditorPrefs.SetString(PREF_API_KEY, apiKey);
		}

		EditorGUILayout.BeginHorizontal();
		if (GUILayout.Button("Save API Key", GUILayout.Width(140)))
			EditorPrefs.SetString(PREF_API_KEY, apiKey);

		GUI.enabled = !string.IsNullOrEmpty(apiKey) && !isFetchingCompany;
		if (GUILayout.Button(isFetchingCompany ? "Fetching..." : "Fetch Company Info", GUILayout.Width(160)))
			EditorApplication.delayCall += async () => await FetchCompanyInfo();
		GUI.enabled = true;
		EditorGUILayout.EndHorizontal();

		EditorGUILayout.Space(4);
		EditorGUILayout.LabelField("Company", string.IsNullOrEmpty(companyName) ? "Not Connected" : companyName);

		if (isFetchingCompany)
			EditorGUILayout.HelpBox("Fetching company info...", MessageType.Info);

		EditorGUILayout.EndVertical();
	}

	// -------- Step 2: Game --------
	private void DrawStepGame()
	{
		EditorGUILayout.BeginVertical("box");
		EditorGUILayout.LabelField("Step 2 — Select Game", stepTitleStyle);

		GUI.enabled = !string.IsNullOrEmpty(apiKey) && companyName != "Not Connected" && !isFetchingGames;
		if (GUILayout.Button(isFetchingGames ? "Fetching..." : "Fetch Games", GUILayout.Width(140)))
			EditorApplication.delayCall += async () => await FetchGames();
		GUI.enabled = true;

		if (games != null && games.Count > 0)
		{
			string[] titles = GetSafeTitles(games);
			if (titles.Length > 0)
			{
				int clamped = Mathf.Clamp(selectedGameIndex, 0, titles.Length - 1);
				int newIndex = EditorGUILayout.Popup("Game", clamped, titles);
				if (newIndex != selectedGameIndex)
				{
					selectedGameIndex = newIndex;
					selectedGameSlug = games[selectedGameIndex].slug;
					EditorPrefs.SetInt(PREF_SELECTED_GAME_INDEX, selectedGameIndex);
					EditorPrefs.SetString(PREF_SELECTED_GAME_SLUG, selectedGameSlug);
					EditorApplication.delayCall += async () => await FetchCampaigns(games[selectedGameIndex].slug);
				}
			}
		}
		EditorGUILayout.EndVertical();
	}

	// -------- Step 3: Campaign --------
	private void DrawStepCampaign()
	{
		EditorGUILayout.BeginVertical("box");
		EditorGUILayout.LabelField("Step 3 — Select Campaign", stepTitleStyle);

		GUI.enabled = selectedGameIndex >= 0 && !isFetchingCampaigns;
		if (GUILayout.Button(isFetchingCampaigns ? "Fetching..." : "Fetch Campaigns", GUILayout.Width(160)))
			EditorApplication.delayCall += async () => await FetchCampaigns(games[selectedGameIndex].slug);
		GUI.enabled = true;

		if (campaigns.Count > 0)
		{
			string[] titles = GetSafeTitles(campaigns);
			if (titles.Length > 0)
			{
				int clamped = Mathf.Clamp(selectedCampaignIndex, 0, titles.Length - 1);
				int newIndex = EditorGUILayout.Popup("Campaign", clamped, titles);
				if (newIndex != selectedCampaignIndex)
				{
					selectedCampaignIndex = newIndex;
					selectedCampaignSlug = campaigns[selectedCampaignIndex].slug;
					EditorPrefs.SetInt(PREF_SELECTED_CAMPAIGN_INDEX, selectedCampaignIndex);
					EditorPrefs.SetString(PREF_SELECTED_CAMPAIGN_SLUG, selectedCampaignSlug);
					EditorApplication.delayCall += async () => await FetchMonuments(campaigns[selectedCampaignIndex].slug);
				}
			}
		}
		EditorGUILayout.EndVertical();
	}

	// -------- Step 4: Monuments --------
	private void DrawStepMonuments()
	{
		EditorGUILayout.BeginVertical("box");
		EditorGUILayout.LabelField("Step 4 — Select Monuments", stepTitleStyle);

		GUI.enabled = selectedCampaignIndex >= 0 && !isFetchingMonuments;
		if (GUILayout.Button(isFetchingMonuments ? "Fetching..." : "Fetch Monuments", GUILayout.Width(160)))
			EditorApplication.delayCall += async () => await FetchMonuments(campaigns[selectedCampaignIndex].slug);
		GUI.enabled = true;

		if (monuments.Count > 0)
		{
			string[] titles = GetSafeTitles(monuments);
			if (titles.Length > 0)
			{
				int clamped = Mathf.Clamp(selectedMonumentIndex, 0, titles.Length - 1);
				int newIndex = EditorGUILayout.Popup("Monument", clamped, titles);
				if (newIndex != selectedMonumentIndex)
				{
					selectedMonumentIndex = newIndex;
					selectedMonumentSlug = monuments[selectedMonumentIndex].slug;
					EditorPrefs.SetInt(PREF_SELECTED_MONUMENT_INDEX, selectedMonumentIndex);
					EditorPrefs.SetString(PREF_SELECTED_MONUMENT_SLUG, selectedMonumentSlug);
				}

				EditorGUILayout.BeginHorizontal();
				if (GUILayout.Button("Create Selected Monument Container", GUILayout.Height(24)))
					CreateMonumentGameObject(monuments[selectedMonumentIndex]);
				if (GUILayout.Button("Create ALL Game Monument Containers", GUILayout.Height(24)))
					ApplyMonumentsToScene();
				EditorGUILayout.EndHorizontal();
			}
		}
		EditorGUILayout.EndVertical();
	}

	// -------- Step 5: Runtime Population --------
	private void DrawStepRuntimePopulate()
	{
		EditorGUILayout.BeginVertical("box");
		EditorGUILayout.LabelField("Step 5 — Populate Monuments at Runtime", stepTitleStyle);
		EditorGUILayout.LabelField("Test live purchase data inside the scene.", subtleStyle);

		if (GUILayout.Button("Refresh Purchases (Runtime Test)", GUILayout.Height(28)))
			EditorApplication.delayCall += RunRuntimePurchaseRefresh;

		if (hasPreviewApplied)
		{
			GUI.color = new Color(0f, 0.5f, 0f);
			if (GUILayout.Button("Restore Default Text", GUILayout.Height(24)))
				RestoreDefaultMonumentText();
			GUI.color = Color.white;
		}

		EditorGUILayout.EndVertical();
	}

	private void RunRuntimePurchaseRefresh()
	{
		MonumentRuntimeManager runtimeManager = GameObject.FindObjectOfType<MonumentRuntimeManager>();

		if (runtimeManager == null)
		{
			GameObject runtimeGO = new GameObject("MonumentRuntimeManager");
			runtimeManager = runtimeGO.AddComponent<MonumentRuntimeManager>();
			runtimeManager.apiKey = apiKey;
			Debug.Log("Created new MonumentRuntimeManager GameObject in the scene.");
		}

		// --- Backup TMP text fields before refresh ---
		originalTextBackup.Clear();
		MonumentComponent[] allMonuments = GameObject.FindObjectsOfType<MonumentComponent>();
		foreach (MonumentComponent monument in allMonuments)
		{
			foreach (var field in monument.nameFields)
				if (field.textField != null)
					originalTextBackup[field.textField] = field.textField.text;

			foreach (var field in monument.messageFields)
				if (field.textField != null)
					originalTextBackup[field.textField] = field.textField.text;
		}

		Debug.Log($"Backed up {originalTextBackup.Count} text fields before purchase preview.");

		EditorApplication.delayCall += async () =>
		{
			await runtimeManager.RefreshPurchases();
			hasPreviewApplied = true;
			Debug.Log("✅ MonumentRuntimeManager.RefreshPurchases() executed and scene updated (Preview Mode).");
		};
	}

	private void RestoreDefaultMonumentText()
	{
		if (originalTextBackup.Count == 0)
		{
			Debug.LogWarning("No original text data found to restore.");
			return;
		}

		foreach (var kvp in originalTextBackup)
		{
			if (kvp.Key == null) continue;
			kvp.Key.text = kvp.Value;
			EditorUtility.SetDirty(kvp.Key);
		}

		SceneView.RepaintAll();
		Debug.Log($"🔁 Restored {originalTextBackup.Count} text fields to their default state.");
		hasPreviewApplied = false;
	}

	// ----------------------------------
	// Utility + Fetchers
	// ----------------------------------
	private async Task RehydrateState()
	{
		if (string.IsNullOrEmpty(apiKey)) return;
		if (companyName == "Not Connected") await FetchCompanyInfo();
		await FetchGames(false);
	}

	private async Task FetchCompanyInfo()
	{
		isFetchingCompany = true;
		Repaint();
		GameMonumentAPIClient client = new GameMonumentAPIClient(apiKey);
		CompanyData company = await client.GetCompanyInfo();
		companyName = company?.name ?? "Connection Failed";
		EditorPrefs.SetString(PREF_COMPANY_NAME, companyName);
		isFetchingCompany = false;
		Repaint();
	}

	private async Task FetchGames(bool clearChildren = true)
	{
		isFetchingGames = true;
		Repaint();
		GameMonumentAPIClient client = new GameMonumentAPIClient(apiKey);
		games = await client.GetGames();
		if (clearChildren)
		{
			campaigns.Clear(); monuments.Clear();
			selectedCampaignIndex = selectedMonumentIndex = -1;
		}
		isFetchingGames = false;
		Repaint();
	}

	private async Task FetchCampaigns(string gameSlug, bool clearChildren = true)
	{
		isFetchingCampaigns = true;
		Repaint();
		GameMonumentAPIClient client = new GameMonumentAPIClient(apiKey);
		campaigns = await client.GetCampaigns(gameSlug);
		if (clearChildren) { monuments.Clear(); selectedMonumentIndex = -1; }
		isFetchingCampaigns = false;
		Repaint();
	}

	private async Task FetchMonuments(string campaignSlug, bool clearSelection = true)
	{
		isFetchingMonuments = true;
		Repaint();
		GameMonumentAPIClient client = new GameMonumentAPIClient(apiKey);
		monuments = await client.GetMonuments(campaignSlug);
		if (clearSelection) selectedMonumentIndex = -1;
		isFetchingMonuments = false;
		Repaint();
	}

	private void ApplyMonumentsToScene()
	{
		if (monuments == null || monuments.Count == 0)
		{
			Debug.LogWarning("No monuments available to apply.");
			return;
		}
		foreach (var m in monuments)
			CreateMonumentGameObject(m);
	}

	private void CreateMonumentGameObject(MonumentData monumentData)
	{
		if (monumentData == null)
		{
			Debug.LogError("Tried to create a monument object from null data!");
			return;
		}

		GameObject go = new GameObject($"Monument_{monumentData.title}");
		MonumentContainerComponent container = go.AddComponent<MonumentContainerComponent>();
		container.monumentData = monumentData;
		container.sceneMonuments = new GameObject[0];
		Selection.activeGameObject = go;
		Debug.Log($"✅ Created Monument Container for: {monumentData.title}");
	}

	private string[] GetSafeTitles(List<GameData> list)
	{
		List<string> titles = new List<string>();
		foreach (var g in list)
			if (g != null && !string.IsNullOrEmpty(g.title))
				titles.Add(g.title);
		return titles.ToArray();
	}
	private string[] GetSafeTitles(List<CampaignData> list)
	{
		List<string> titles = new List<string>();
		foreach (var c in list)
			if (c != null && !string.IsNullOrEmpty(c.title))
				titles.Add(c.title);
		return titles.ToArray();
	}
	private string[] GetSafeTitles(List<MonumentData> list)
	{
		List<string> titles = new List<string>();
		foreach (var m in list)
			if (m != null && !string.IsNullOrEmpty(m.title))
				titles.Add(m.title);
		return titles.ToArray();
	}
}
