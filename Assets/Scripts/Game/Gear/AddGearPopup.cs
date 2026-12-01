using Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Data;
using GameAction;
using GoogleSheetData.Scripts.Configuration;
using Other;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	public class AddGearPopup : MonoBehaviour
	{
		public UpgradeRecord upgradeRecord;

		public BuyGearSlot slot1;

		public BuyGearSlot slot2;

		public BuyGearSlot slot3;

		public BuyGearSlot slot4;

		public Button btnReset;

		public Button btnResetAds;

		public Button btnBattle;

		public Action OnClickBattle;

		public GameObject blockReRoll;

		public GameObject blockBattle;

		private GamePlaySessionData gamePlaySessionData;

		public TextMeshProUGUI tmpResetPrice;

		private Tween _resetHintTween;

		private Coroutine _hintCheckCoroutine;

		public GameObject resetHand;

		private const float HintInterval = 2f;
		private const string OpeningTutorialKey = "gameplay_tut";
		private const string SupportTutorialKey = "gameplay_tut_2";
		private const string MergeTutorialKey = "gameplay_tut_3";

		private int multiple;

		private bool isBuyCore;

		private bool isBuyWeapon;

		private bool _isTutorialInProgress;

		private bool _isTut2InProgress;

		private bool _isTut3InProgress;

		private bool _tut3WaitingForCoins;

		private int supportTutorialIndex;
		private HandMoving activeSupportHand;
		private BuyGearSlot activeSupportSlot;

		public HandMoving coreHand;

		public HandMoving weaponHand;

		public HandMoving slot1Hand;

		public HandMoving slot2Hand;

		public HandMoving slot3Hand;

		public HandMoving slot4Hand;

		public HandMoving slot5Hand;

		public GameObject battleHand;

		public Button btnBattleTutorial;

		public TextMeshProUGUI tmpTooltip;

		public string tut1Tooltip;

		public string tut2Tooltip;

		public string tut3Tooltip;

		private Tween _tooltipTween;

		public GameObject blockTut;

		public Transform showSlot;

		public Transform showWeapon;

		public Transform showTarget;

		private int currentResetPrice => 5 + multiple;

		private bool TutorialBlocksRefresh => (_isTutorialInProgress && !(isBuyCore && isBuyWeapon)) ||
			_isTut2InProgress || _isTut3InProgress;

		private void Awake()
		{
			btnReset.onClick.AddListener(RefreshWithCoins);
			btnResetAds.onClick.AddListener(RefreshFromAdButton);
			foreach (Graphic graphic in resetHand.GetComponentsInChildren<Graphic>(true))
				graphic.raycastTarget = false;
		}

		private void Start()
		{
			global::GameAction.GameAction.Subscribe<UpdateGamePlayCoinSignal>(UpdateGameCoin);
		}

		private void StartHintCheck()
		{
			StopHintCheck();
			_hintCheckCoroutine = StartCoroutine(HintCheckRoutine());
		}

		private void StopHintCheck()
		{
			if (_hintCheckCoroutine != null)
			{
				StopCoroutine(_hintCheckCoroutine);
				_hintCheckCoroutine = null;
			}
			KillHintTween();
		}

		private IEnumerator HintCheckRoutine()
		{
			var delay = new WaitForSeconds(HintInterval);
			while (true)
			{
				yield return delay;
				CheckAndPlayHint();
			}
		}

		private void CheckAndPlayHint()
		{
			if (UserData.GetUserLevelOrder() < 0 || _isTutorialInProgress)
				return;

			int remaining = (slot1.HasOffer ? 1 : 0) + (slot2.HasOffer ? 1 : 0) +
				(slot3.HasOffer ? 1 : 0) + (slot4.HasOffer ? 1 : 0);
			if (remaining <= 1)
				PlayHintAnim();
		}

		private void PlayHintAnim()
		{
			KillHintTween();
			resetHand.SetActive(true);
			_resetHintTween = btnReset.transform.DOPunchScale(Vector3.one * 0.1f, 0.5f, 6, 0.5f)
				.SetDelay(1f).SetLink(gameObject).OnComplete(KillHintTween);
		}

		private void KillHintTween()
		{
			_resetHintTween?.Kill();
			_resetHintTween = null;
			if (btnReset)
				btnReset.transform.localScale = Vector3.one;
			if (resetHand)
				resetHand.SetActive(false);
		}

		private void ShowTutHighlight(HandMoving hand)
		{
			blockTut.SetActive(true);
			showSlot.position = hand.root.position;

			bool showWeaponTarget = hand.target && hand == weaponHand;
			bool showBoardTarget = hand.target && hand != weaponHand;
			showWeapon.gameObject.SetActive(showWeaponTarget);
			showTarget.gameObject.SetActive(showBoardTarget);
			if (hand.target)
				(showWeaponTarget ? showWeapon : showTarget).position = hand.target.position;
		}

		private void HideTutHighlight()
		{
			blockTut.SetActive(false);
			showWeapon.gameObject.SetActive(false);
		}

		private void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<UpdateGamePlayCoinSignal>(UpdateGameCoin);
			_tooltipTween?.Kill();
		}

		private void UpdateGameCoin(UpdateGamePlayCoinSignal obj)
		{
			if (_tut3WaitingForCoins)
				CheckTut3Completion();
			UpdateRefreshBlocker();
		}

		private void UpdateRefreshBlocker()
		{
			if (gamePlaySessionData == null)
				return;

			bool tutorialBlocked = TutorialBlocksRefresh;
			bool canPay = gamePlaySessionData.GetCurrentCoin() >= currentResetPrice;
			blockReRoll.SetActive(tutorialBlocked || !canPay);
		}

		private void UpdateButton()
		{
			bool canStart = CanStartBattle();
			if (btnBattleTutorial)
				btnBattleTutorial.interactable = canStart;
			if (blockBattle)
				blockBattle.SetActive(!canStart);
		}

		public void ShowPopup()
		{
			multiple = 0;
			tmpResetPrice.text = currentResetPrice.ToString();
			bool canPay = gamePlaySessionData.GetCurrentCoin() >= currentResetPrice;
			btnReset.gameObject.SetActive(canPay);
			btnResetAds.gameObject.SetActive(!canPay);
			gameObject.SetActive(true);
			if (btnBattle)
			{
				btnBattle.onClick.RemoveListener(StartBattle);
				btnBattle.onClick.AddListener(StartBattle);
			}
			if (btnBattleTutorial)
			{
				btnBattleTutorial.onClick.RemoveListener(OnClickBattleTut);
				btnBattleTutorial.onClick.AddListener(OnClickBattleTut);
			}
			if (_isTutorialInProgress)
			{
				blockReRoll.SetActive(true);
				coreHand.gameObject.SetActive(true);
				ShowTutHighlight(coreHand);
			}
			else if (_isTut2InProgress)
			{
				blockReRoll.SetActive(true);
				ShowSupportTutorialStep(updateOfferLocks: false);
				StartCoroutine(ApplyInitialTutorialLocks());
			}
			else if (_isTut3InProgress)
			{
				blockReRoll.SetActive(true);
				StartCoroutine(ApplyInitialTutorialLocks());
				slot5Hand.gameObject.SetActive(true);
				ShowTutHighlight(slot5Hand);
				ShowTooltipPersist(tut3Tooltip);
			}
			UpdateButton();
			UpdateRefreshBlocker();
			StartHintCheck();
		}

		public void HidePopup()
		{
			if (_isTutorialInProgress)
			{
				coreHand.gameObject.SetActive(false);
				weaponHand.gameObject.SetActive(false);
				HideTutHighlight();
				_isTutorialInProgress = false;
			}
			if (_isTut2InProgress)
			{
				activeSupportHand.gameObject.SetActive(false);
				HideTutHighlight();
				_isTut2InProgress = false;
			}
			if (_isTut3InProgress)
			{
				slot5Hand.gameObject.SetActive(false);
				HideTutHighlight();
				HideTooltip();
				_isTut3InProgress = false;
				_tut3WaitingForCoins = false;
			}
			battleHand.SetActive(false);
			gameObject.SetActive(false);
		}

		private void OnEnable()
		{
			UpdateRefreshBlocker();
		}

		private void OnDisable()
		{
			StopHintCheck();
		}

		private void RefreshWithCoins()
		{
			if (!gameObject.activeInHierarchy || !btnReset.gameObject.activeSelf || TutorialBlocksRefresh ||
				gamePlaySessionData.GetCurrentCoin() < currentResetPrice)
				return;

			StartHintCheck();
			gamePlaySessionData.AddGamePlayCoin(-currentResetPrice);
			multiple += 2;
			tmpResetPrice.text = currentResetPrice.ToString();
			UpdateRefreshBlocker();
			RerollOffers();
			coreHand.gameObject.SetActive(false);
			weaponHand.gameObject.SetActive(false);
		}

		private void RefreshFromAdButton()
		{
			if (!gameObject.activeInHierarchy || !btnResetAds.gameObject.activeSelf || TutorialBlocksRefresh)
				return;

			RerollOffers();
		}

		private void RerollOffers()
		{
			upgradeRecord = GamePlayManager.Instance.GetCurrentLevelUpRecord();
			ResetSlot();
			InitData();
		}

		private void StartBattle()
		{
			if (OnClickBattle == null || !CanStartBattle())
				return;

			var beginBattle = OnClickBattle;
			OnClickBattle = null;
			HidePopup();
			beginBattle();
		}

		private bool CanStartBattle()
		{
			return isBuyCore && isBuyWeapon &&
				!_isTut2InProgress && (!_isTut3InProgress || _tut3WaitingForCoins);
		}

		public void InitData()
		{
			gamePlaySessionData = GameDataManager.Instance.GamePlaySessionData;
			_isTutorialInProgress = upgradeRecord.Id == "Tut_0" && !PlayerPrefs.HasKey(OpeningTutorialKey);
			if (_isTutorialInProgress)
				PlayerPrefs.SetInt(OpeningTutorialKey, 1);
			_isTut2InProgress = upgradeRecord.Id == "Tut_1" && !PlayerPrefs.HasKey(SupportTutorialKey);
			if (_isTut2InProgress)
				PlayerPrefs.SetInt(SupportTutorialKey, 1);
			_isTut3InProgress = upgradeRecord.Id == "Tut_2" && !PlayerPrefs.HasKey(MergeTutorialKey);
			if (_isTut3InProgress)
				PlayerPrefs.SetInt(MergeTutorialKey, 1);
			_tut3WaitingForCoins = false;
			supportTutorialIndex = 0;
			InitOffers();
		}

		private void InitOffers()
		{
			InitSlot(slot1, upgradeRecord.Slot1Record);
			InitSlot(slot2, upgradeRecord.Slot2Record);
			InitSlot(slot3, upgradeRecord.Slot3Record);
			InitSlot(slot4, upgradeRecord.Slot4Record);
		}

		private void Buy1()
		{
		}

		private void Buy2()
		{
		}

		private void CheckBuyGear()
		{
			if (!_isTutorialInProgress || !isBuyCore)
				return;

			if (coreHand.gameObject.activeSelf)
				CheckCoreHand();
			else if (isBuyWeapon && weaponHand.gameObject.activeSelf)
				CheckWeaponHand();
		}

		private void CheckCoreHand()
		{
			coreHand.gameObject.SetActive(false);
			if (isBuyWeapon)
				CheckWeaponHand();
			else
			{
				weaponHand.gameObject.SetActive(true);
				ShowTutHighlight(weaponHand);
			}
		}

		private void CheckWeaponHand()
		{
			weaponHand.gameObject.SetActive(false);
			HideTutHighlight();
			blockReRoll.SetActive(false);
			ShowTutorialBattleButton(tut1Tooltip);
		}

		private void OnClickBattleTut()
		{
			StartBattle();
		}

		private void ShowSupportTutorialStep(bool updateOfferLocks = true)
		{
			var supportOffers = new[] { slot1, slot2, slot3, slot4 };
			var supportHands = new[] { slot1Hand, slot2Hand, slot3Hand, slot4Hand };
			if (updateOfferLocks)
			{
				for (int i = supportTutorialIndex; i < supportOffers.Length; i++)
					supportOffers[i].SetTutorialLock(i != supportTutorialIndex);
			}
			activeSupportSlot = supportOffers[supportTutorialIndex];
			activeSupportHand = supportHands[supportTutorialIndex];
			activeSupportHand.gameObject.SetActive(true);
			ShowTutHighlight(activeSupportHand);
		}

		private void AdvanceSupportTutorial()
		{
			activeSupportHand.gameObject.SetActive(false);
			if (++supportTutorialIndex < 4)
			{
				ShowSupportTutorialStep();
				return;
			}

			_isTut2InProgress = false;
			HideTutHighlight();
			blockReRoll.SetActive(false);
			ShowTutorialBattleButton(tut2Tooltip);
		}

		private void HideTut3Hand()
		{
			slot5Hand.gameObject.SetActive(false);
			HideTutHighlight();
			SetTutorialSlotsSold(false);
			_tut3WaitingForCoins = true;
		}

		private void CheckTut3Completion()
		{
			if (CanAffordAnySlot())
				return;

			_isTut3InProgress = false;
			_tut3WaitingForCoins = false;
			HideTooltip();
			ShowTutorialBattleButton();
		}

		private bool CanAffordAnySlot()
		{
			int coins = gamePlaySessionData.GetCurrentCoin();
			return CanAffordSlot(slot2, coins) || CanAffordSlot(slot3, coins) || CanAffordSlot(slot4, coins);
		}

		private bool CanAffordSlot(BuyGearSlot slot, int coins)
		{
			return slot.HasOffer && slot.gearsRecord.BuyType == "Coin" && coins >= slot.gearsRecord.Price;
		}

		private IEnumerator ApplyInitialTutorialLocks()
		{
			yield return null;
			if ((_isTut2InProgress && supportTutorialIndex == 0) || (_isTut3InProgress && !_tut3WaitingForCoins))
				SetTutorialSlotsSold(true);
		}

		private void SetTutorialSlotsSold(bool sold)
		{
			slot2.SetTutorialLock(sold);
			slot3.SetTutorialLock(sold);
			slot4.SetTutorialLock(sold);
		}

		private void ShowTutorialBattleButton(string tooltip = null)
		{
			battleHand.transform.SetAsLastSibling();
			battleHand.SetActive(true);
			if (tooltip != null)
				ShowTooltip(tooltip);
		}

		private void ShowTooltip(string text)
		{
			ShowTooltipPersist(text);
			_tooltipTween = DOVirtual.DelayedCall(3f, HideTooltip).SetLink(gameObject);
		}

		private void ShowTooltipPersist(string text)
		{
			_tooltipTween?.Kill();
			_tooltipTween = null;
			tmpTooltip.text = text;
			tmpTooltip.transform.parent.gameObject.SetActive(true);
		}

		private void HideTooltip()
		{
			_tooltipTween?.Kill();
			_tooltipTween = null;
			tmpTooltip.transform.parent.gameObject.SetActive(false);
		}

		public void ResetSlot()
		{
			slot1?.ResetSlot();
			slot2?.ResetSlot();
			slot3?.ResetSlot();
			slot4?.ResetSlot();
		}

		private void InitSlot(BuyGearSlot slot, List<SlotRecord> slotRecords)
		{
			if (!slot || slotRecords == null)
				return;

			var manager = GameDataManager.Instance;
			var eligible = new Dictionary<string, int>();
			foreach (SlotRecord record in slotRecords)
			{
				if (record.Weight <= 0)
					continue;
				string fragmentId = manager.GetGearsRecord(record.GearId).FragmentId;
				if (string.IsNullOrEmpty(fragmentId) || manager.GetFragmentRecord(fragmentId).IsFree ||
					UserData.IsItemUnlocked(fragmentId))
					eligible.Add(record.GearId, record.Weight);
			}
			if (eligible.Count == 0)
				return;

			slot.InitUI(manager.GetGearsRecord(MyExtensions.GetRandomByWeight(eligible)));
			slot.OnBuyGear = _ =>
			{
				isBuyCore |= slot == slot1;
				isBuyWeapon |= slot == slot2 || slot == slot3;
				CheckBuyGear();
				if (_isTut2InProgress && slot == activeSupportSlot)
					AdvanceSupportTutorial();
				if (_isTut3InProgress && !_tut3WaitingForCoins && slot == slot1)
					HideTut3Hand();
				if (_tut3WaitingForCoins)
					CheckTut3Completion();
				UpdateButton();
				UpdateRefreshBlocker();
			};
		}
	}
}
