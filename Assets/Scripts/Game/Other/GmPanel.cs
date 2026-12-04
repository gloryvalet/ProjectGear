#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Data;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Screens.Screen;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Other
{
	internal sealed class GmPanel : MonoBehaviour
	{
		private static readonly Color Surface = new(0.08f, 0.11f, 0.16f);
		private static readonly Color ButtonFill = new(0.17f, 0.23f, 0.32f);
		private static readonly Color Accent = new(0.12f, 0.39f, 0.58f);
		private static readonly Color Muted = new(0.72f, 0.81f, 0.89f);
		private static readonly Color Danger = new(0.56f, 0.19f, 0.20f);
		private const int TestFragmentsPerGear = 5000;
		private const string StartupScenePath = "Assets/Scenes/1.LoadingScene.unity";
		private const string ClearOnExitKey = "ProjectGear.Gm.ClearOnExit";
		private const string RestoreSceneKey = "ProjectGear.Gm.RestoreScene";
		private const string PreviousStartSceneKey = "ProjectGear.Gm.PreviousStartScene";
		private static GmPanel activePanel;

		private Button opener;
		private RectTransform overlay;
		private RectTransform clearConfirmation;
		private Font font;
		private Text balance;
		private Text levelLabel;
		private Text battleLabel;
		private Text enemyLabel;
		private Text feedback;
		private InputField amount;
		private InputField wave;
		private InputField count;
		private Button coins;
		private Button grantFragments;
		private Button enterLevel;
		private Button previousLevel;
		private Button nextLevel;
		private Button begin;
		private Button heal;
		private Button jump;
		private Button nextWave;
		private Button previousEnemy;
		private Button nextEnemy;
		private Button spawn;
		private Button win;
		private Button lose;
		private GameDataManager data;
		private LevelRecord[] levels = Array.Empty<LevelRecord>();
		private EnemyRecord[] enemies = Array.Empty<EnemyRecord>();
		private int levelIndex;
		private int enemyIndex;
		private bool spawning;
		private float nextRefresh;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			if (activePanel)
				return;

			var host = new GameObject("GM 测试界面", typeof(RectTransform), typeof(Canvas),
				typeof(CanvasScaler), typeof(GraphicRaycaster));
			DontDestroyOnLoad(host);
			host.AddComponent<GmPanel>();
		}

		private void Awake()
		{
			activePanel = this;
			var canvas = GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 32000;

			var scaler = GetComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(540, 960);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

			font = Font.CreateDynamicFontFromOSFont(new[] { "PingFang SC", "Microsoft YaHei", "Noto Sans CJK SC", "Arial" }, 24);
			opener = MakeButton(transform, "GM", new Rect(0, 0, 82, 44), () => SetOpen(true), Accent);
			RectTransform openerRect = (RectTransform)opener.transform;
			openerRect.anchorMin = openerRect.anchorMax = openerRect.pivot = Vector2.one;
			openerRect.anchoredPosition = new Vector2(-16, -112);

			overlay = Element(transform, "GM Overlay");
			Stretch(overlay);
			overlay.gameObject.AddComponent<Image>().color = new Color(0.015f, 0.025f, 0.045f, 0.72f);
			RectTransform panel = Element(overlay, "GM Panel");
			panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
			panel.sizeDelta = new Vector2(476, 732);
			panel.gameObject.AddComponent<Image>().color = Surface;
			BuildPanel(panel);
			BuildClearConfirmation();
			SetOpen(false);
			ShowForScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
			SceneManager.sceneLoaded += ShowForScene;
		}

		private void OnDestroy()
		{
			SceneManager.sceneLoaded -= ShowForScene;
			if (activePanel == this)
				activePanel = null;
			if (font)
				Destroy(font);
		}

		internal static bool BlocksTouch(Vector2 position)
		{
			return activePanel && (activePanel.overlay.gameObject.activeInHierarchy ||
				(activePanel.opener.gameObject.activeInHierarchy &&
				 RectTransformUtility.RectangleContainsScreenPoint((RectTransform)activePanel.opener.transform, position)));
		}

		private void ShowForScene(Scene scene, LoadSceneMode mode)
		{
			bool isGame = scene.name == "2.MainScene" || scene.name == "3.GamePlayScene";
			opener.gameObject.SetActive(isGame);
			if (mode == LoadSceneMode.Single)
				SetOpen(false);
		}

		private void SetOpen(bool open)
		{
			if (!open)
				clearConfirmation.gameObject.SetActive(false);
			overlay.gameObject.SetActive(open);
			if (open)
				Refresh();
		}

		private void Update()
		{
			if (overlay.gameObject.activeSelf && Time.unscaledTime >= nextRefresh)
			{
				nextRefresh = Time.unscaledTime + 0.15f;
				Refresh();
			}
		}

		private void BuildPanel(RectTransform panel)
		{
			MakeText(panel, "GM 测试", new Rect(20, 14, 330, 48), 30, TextAnchor.MiddleLeft, Color.white);
			MakeButton(panel, "关闭", new Rect(366, 17, 90, 42), () => SetOpen(false), ButtonFill);
			balance = MakeText(panel, "", new Rect(20, 67, 436, 29), 20, TextAnchor.MiddleLeft, Muted);
			MakeText(panel, "资源数量", new Rect(20, 100, 204, 40), 22, TextAnchor.MiddleLeft, Color.white);
			amount = MakeNumberField(panel, "资源数量", new Rect(244, 100, 212, 40), 100);
			MakeButton(panel, "加钻石", new Rect(20, 151, 102, 43), () => AddCurrency("Diamond", "钻石"), ButtonFill);
			MakeButton(panel, "加水晶", new Rect(130, 151, 102, 43), () => AddCurrency("Crystal", "水晶"), ButtonFill);
			MakeButton(panel, "加体力", new Rect(240, 151, 102, 43), () => AddCurrency("Energy", "体力"), ButtonFill);
			coins = MakeButton(panel, "加金币", new Rect(350, 151, 106, 43), AddBattleCoins, ButtonFill);

			MakeText(panel, "关卡", new Rect(20, 215, 436, 31), 23, TextAnchor.MiddleLeft, Color.white);
			previousLevel = MakeButton(panel, "‹", new Rect(20, 253, 42, 43), () => MoveLevel(-1), ButtonFill);
			levelLabel = MakeText(panel, "", new Rect(66, 253, 158, 43), 22, TextAnchor.MiddleCenter, Muted);
			nextLevel = MakeButton(panel, "›", new Rect(228, 253, 42, 43), () => MoveLevel(1), ButtonFill);
			enterLevel = MakeButton(panel, "直接进入", new Rect(284, 253, 172, 43), EnterLevel, Accent);

			battleLabel = MakeText(panel, "战斗", new Rect(20, 316, 436, 32), 23, TextAnchor.MiddleLeft, Color.white);
			begin = MakeButton(panel, "直接开战", new Rect(20, 353, 211, 43), BeginBattle, Accent);
			heal = MakeButton(panel, "恢复防线生命", new Rect(243, 353, 213, 43), Heal, ButtonFill);
			MakeText(panel, "目标波次", new Rect(20, 407, 112, 43), 20, TextAnchor.MiddleLeft, Muted);
			wave = MakeNumberField(panel, "目标波次", new Rect(132, 407, 66, 43), 1);
			jump = MakeButton(panel, "跳到此波", new Rect(210, 407, 119, 43), JumpToWave, ButtonFill);
			nextWave = MakeButton(panel, "下一波", new Rect(337, 407, 119, 43), NextWave, ButtonFill);

			previousEnemy = MakeButton(panel, "‹", new Rect(20, 461, 42, 43), () => MoveEnemy(-1), ButtonFill);
			enemyLabel = MakeText(panel, "", new Rect(66, 461, 228, 43), 19, TextAnchor.MiddleCenter, Muted);
			nextEnemy = MakeButton(panel, "›", new Rect(298, 461, 42, 43), () => MoveEnemy(1), ButtonFill);
			count = MakeNumberField(panel, "刷怪数量", new Rect(350, 461, 106, 43), 1);
			spawn = MakeButton(panel, "刷选定敌人", new Rect(20, 512, 436, 43), () => SpawnEnemies().Forget(), ButtonFill);

			win = MakeButton(panel, "胜利结算", new Rect(20, 569, 211, 43), () => FinishBattle(true), ButtonFill);
			lose = MakeButton(panel, "失败结算", new Rect(243, 569, 213, 43), () => FinishBattle(false), ButtonFill);
			grantFragments = MakeButton(panel, "加全部齿轮碎片", new Rect(20, 624, 211, 43), AddAllGearFragments, ButtonFill);
			MakeButton(panel, "清除存档", new Rect(243, 624, 213, 43),
				() => clearConfirmation.gameObject.SetActive(true), Danger);
			feedback = MakeText(panel, "资源、齿轮碎片和领奖会写入试玩存档。", new Rect(20, 674, 436, 43),
				17, TextAnchor.MiddleLeft, Muted);
		}

		private void BuildClearConfirmation()
		{
			clearConfirmation = Element(overlay, "GM Clear Save Confirmation");
			Stretch(clearConfirmation);
			clearConfirmation.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.76f);

			RectTransform dialog = Element(clearConfirmation, "Dialog");
			dialog.anchorMin = dialog.anchorMax = dialog.pivot = new Vector2(0.5f, 0.5f);
			dialog.sizeDelta = new Vector2(436, 246);
			dialog.gameObject.AddComponent<Image>().color = Surface;
			MakeText(dialog, "清除试玩存档？", new Rect(20, 20, 396, 45), 26, TextAnchor.MiddleLeft, Color.white);
			MakeText(dialog, "关卡进度、解锁、货币和设置都会重置。\n当前这一局会结束，游戏将从头启动。",
				new Rect(20, 72, 396, 86), 20, TextAnchor.MiddleLeft, Muted);
			MakeButton(dialog, "取消", new Rect(20, 175, 190, 47),
				() => clearConfirmation.gameObject.SetActive(false), ButtonFill);
			MakeButton(dialog, "确认清除", new Rect(226, 175, 190, 47), RequestSaveReset, Danger);
		}

		private void RequestSaveReset()
		{
			if (SessionState.GetBool(ClearOnExitKey, false))
				return;

			if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(StartupScenePath))
			{
				clearConfirmation.gameObject.SetActive(false);
				feedback.text = "找不到启动场景，存档未清除。";
				return;
			}

			SessionState.SetBool(ClearOnExitKey, true);
			SetOpen(false);
			EditorApplication.ExitPlaymode();
		}

		[InitializeOnLoadMethod]
		private static void RegisterSaveReset()
		{
			EditorApplication.playModeStateChanged -= HandleSaveReset;
			EditorApplication.playModeStateChanged += HandleSaveReset;
		}

		private static void HandleSaveReset(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.EnteredPlayMode)
			{
				RestorePlayModeStartScene();
				return;
			}

			if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(ClearOnExitKey, false))
				return;

			SessionState.EraseBool(ClearOnExitKey);
			SceneAsset startup = AssetDatabase.LoadAssetAtPath<SceneAsset>(StartupScenePath);
			if (!startup)
				return;

			// The game saves on teardown, so clear after the old Play session has stopped.
			PlayerPrefs.DeleteAll();
			PlayerPrefs.Save();

			SessionState.SetString(PreviousStartSceneKey, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
			SessionState.SetBool(RestoreSceneKey, true);
			EditorSceneManager.playModeStartScene = startup;
			EditorApplication.update += RestartAfterSaveReset;
		}

		private static void RestartAfterSaveReset()
		{
			if (EditorApplication.isCompiling || EditorApplication.isUpdating)
				return;

			EditorApplication.update -= RestartAfterSaveReset;
			EditorApplication.EnterPlaymode();
		}

		private static void RestorePlayModeStartScene()
		{
			if (!SessionState.GetBool(RestoreSceneKey, false))
				return;

			string previous = SessionState.GetString(PreviousStartSceneKey, string.Empty);
			EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(previous)
				? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
			SessionState.EraseString(PreviousStartSceneKey);
			SessionState.EraseBool(RestoreSceneKey);
		}

		private void Refresh()
		{
			if (!data)
				data = FindFirstObjectByType<GameDataManager>();
			if (data && levels.Length == 0 && data.LevelData)
				levels = data.LevelData.data.OrderBy(level => level.Order).ToArray();
			if (data && enemies.Length == 0 && data.EnemyData)
				enemies = data.EnemyData.data.ToArray();

			var gameplay = GamePlayManager.Instance;
			var session = gameplay && data ? data.GamePlaySessionData : null;
			bool inBattleScene = session?.levelRecord != null;
			bool waveReady = inBattleScene && gameplay.CanUseGmBattleCommands;
			bool battle = waveReady && session.isBattle;
			bool inMain = SceneManager.GetActiveScene().name == "2.MainScene" && levels.Length > 0;

			balance.text = $"钻石 {UserData.GetCurrency("Diamond")}    水晶 {UserData.GetCurrency("Crystal")}    体力 {UserData.GetCurrency("Energy")}";
			levelLabel.text = levels.Length > 0 ? $"第 {levels[levelIndex].Order} 关" : "加载中";
			enemyLabel.text = enemies.Length > 0 ? enemies[enemyIndex].Id : "加载中";
			battleLabel.text = inBattleScene
				? $"战斗 · 第 {session.levelRecord.Order} 关  {session.currentPhaseIndex + 1}/{session.levelRecord.Phases.Count} 波"
				: "战斗 · 进入关卡后可用";

			coins.interactable = inBattleScene;
			grantFragments.interactable = data && data.FragmentData && data.FragmentData.data.Count > 0;
			enterLevel.interactable = inMain && data.GameData?.AdsBuff != null;
			previousLevel.interactable = inMain && levelIndex > 0;
			nextLevel.interactable = inMain && levelIndex + 1 < levels.Length;
			begin.interactable = inBattleScene && gameplay.CanBeginGmBattle;
			heal.interactable = jump.interactable = wave.interactable = waveReady;
			nextWave.interactable = waveReady && session.currentPhaseIndex + 1 < session.levelRecord.Phases.Count;
			previousEnemy.interactable = battle && enemyIndex > 0;
			nextEnemy.interactable = battle && enemyIndex + 1 < enemies.Length;
			count.interactable = battle;
			spawn.interactable = battle && !spawning && enemies.Length > 0;
			win.interactable = lose.interactable = battle;
		}

		private void MoveLevel(int direction)
		{
			levelIndex = Mathf.Clamp(levelIndex + direction, 0, levels.Length - 1);
			Refresh();
		}

		private void MoveEnemy(int direction)
		{
			enemyIndex = Mathf.Clamp(enemyIndex + direction, 0, enemies.Length - 1);
			Refresh();
		}

		private void AddCurrency(string key, string label)
		{
			int current = UserData.GetCurrency(key);
			UserData.AddCurrency((int)Math.Min(ReadNumber(amount, 100, 1000000), (long)int.MaxValue - current), key);
			UserData.Save();
			feedback.text = $"{label}余额 {UserData.GetCurrency(key)}";
			Refresh();
		}

		private void AddAllGearFragments()
		{
			if (!grantFragments.interactable)
				return;

			var fragments = data.FragmentData.data;
			foreach (var record in fragments)
			{
				int current = UserData.GetFragment(record.Id);
				int added = (int)Math.Min(TestFragmentsPerGear, (long)int.MaxValue - current);
				UserData.AddFragment(record.Id, added);
			}
			UserData.Save();

			FindFirstObjectByType<MainScreen>()?.CheckToActiveUpgradeDot();
			FindFirstObjectByType<UpgradeScreen>()?.RefreshItems();
			FindFirstObjectByType<UnlockPopup>()?.RefreshFragmentBalance();
			FindFirstObjectByType<UpgradePopup>()?.RefreshFragmentBalance();

			feedback.text = $"已发放 {fragments.Count} 种齿轮碎片，每种最多 {TestFragmentsPerGear} 枚。";
		}

		private void AddBattleCoins()
		{
			var session = data.GamePlaySessionData;
			int added = (int)Math.Min(ReadNumber(amount, 100, 1000000), (long)int.MaxValue - session.GetCurrentCoin());
			session.AddGamePlayCoin(added);
			feedback.text = $"局内金币 {session.GetCurrentCoin()}";
		}

		private void EnterLevel()
		{
			if (GameManager.Instance.StartGmLevel(levels[levelIndex]))
				SetOpen(false);
		}

		private void BeginBattle()
		{
			if (GamePlayManager.Instance.BeginGmBattle())
				SetOpen(false);
		}

		private void Heal()
		{
			var gameplay = GamePlayManager.Instance;
			var session = data.GamePlaySessionData;
			if (!gameplay.CanUseGmBattleCommands)
				return;
			gameplay.Health(Mathf.Max(0, session.baseHealth - session.currentHealth));
			feedback.text = $"防线生命 {session.currentHealth}";
		}

		private void JumpToWave() => SetWave(ReadNumber(wave, 1, data.GamePlaySessionData.levelRecord.Phases.Count));
		private void NextWave() => SetWave(data.GamePlaySessionData.currentPhaseIndex + 2);

		private void SetWave(int target)
		{
			feedback.text = GamePlayManager.Instance.SetGmWave(target) ? $"正在加载第 {target} 波" : "当前无法切换波次";
			Refresh();
		}

		private async UniTask SpawnEnemies()
		{
			if (spawning)
				return;
			spawning = true;
			Refresh();
			try
			{
				var enemy = enemies[enemyIndex];
				int spawned = await GamePlayManager.Instance.enemyManager.SpawnGmEnemies(enemy, ReadNumber(count, 1, 30));
				feedback.text = spawned > 0 ? $"已生成 {spawned} 个 {enemy.Id}" : "没有空位或战斗已切换";
			}
			finally
			{
				spawning = false;
				if (this)
					Refresh();
			}
		}

		private void FinishBattle(bool victory)
		{
			if (GamePlayManager.Instance.FinishGmBattle(victory))
				SetOpen(false);
		}

		private static int ReadNumber(InputField input, int fallback, int maximum)
		{
			int value = int.TryParse(input.text, out int parsed) ? Mathf.Clamp(parsed, 1, maximum) : fallback;
			input.SetTextWithoutNotify(value.ToString());
			return value;
		}

		private Button MakeButton(Transform parent, string label, Rect rect, Action action, Color fill)
		{
			var element = Place(parent, label, rect);
			var image = element.gameObject.AddComponent<Image>();
			image.color = fill;
			var button = element.gameObject.AddComponent<Button>();
			button.targetGraphic = image;
			button.onClick.AddListener(() => action());
			Stretch(Label(element, label, 21, TextAnchor.MiddleCenter, Color.white).rectTransform);
			return button;
		}

		private InputField MakeNumberField(Transform parent, string label, Rect rect, int value)
		{
			var element = Place(parent, label, rect);
			var image = element.gameObject.AddComponent<Image>();
			image.color = new Color(0.045f, 0.07f, 0.11f);
			var input = element.gameObject.AddComponent<InputField>();
			input.targetGraphic = image;
			input.textComponent = Label(element, "", 22, TextAnchor.MiddleCenter, Color.white);
			Stretch(input.textComponent.rectTransform);
			input.contentType = InputField.ContentType.IntegerNumber;
			input.characterLimit = 7;
			input.text = value.ToString();
			return input;
		}

		private Text MakeText(Transform parent, string content, Rect rect, int size, TextAnchor align, Color color)
		{
			var text = Label(parent, content, size, align, color);
			Position(text.rectTransform, rect);
			return text;
		}

		private Text Label(Transform parent, string content, int size, TextAnchor align, Color color)
		{
			var text = Element(parent, "Label").gameObject.AddComponent<Text>();
			text.font = font;
			text.fontSize = size;
			text.alignment = align;
			text.color = color;
			text.raycastTarget = false;
			text.text = content;
			return text;
		}

		private static RectTransform Element(Transform parent, string name)
		{
			var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
			rect.SetParent(parent, false);
			return rect;
		}

		private static RectTransform Place(Transform parent, string name, Rect bounds)
		{
			var rect = Element(parent, name);
			Position(rect, bounds);
			return rect;
		}

		private static void Position(RectTransform rect, Rect bounds)
		{
			rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
			rect.anchoredPosition = new Vector2(bounds.x, -bounds.y);
			rect.sizeDelta = bounds.size;
		}

		private static void Stretch(RectTransform rect)
		{
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.one;
			rect.offsetMin = rect.offsetMax = Vector2.zero;
		}
	}
}
#endif
