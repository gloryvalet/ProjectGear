using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameAction;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Other;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gear
{
	public class BuyGearSlot : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
	{
		public GearsRecord gearsRecord;

		public Transform gearsHolder;

		public TextMeshProUGUI tmpPrice;

		public TextMeshProUGUI tmpDescription;

		public GameObject coinIcon;

		public GameObject adsIcon;

		private BaseGearsMotion gearMotion;
		private uint offerVersion;
		private bool loadingOffer;

		private bool isDragging;
		private bool tutorialLocked;
		private RectTransform dragParent;
		private CanvasGroup previewRaycastGroup;
		private readonly List<RaycastResult> dropHits = new();

		public Color hideColor;

		public Color showColor;

		public Image imgCoin;

		public Image imgFrame;

		public GameObject weaponBack;

		public Sprite[] frame;

		public Action<BaseGearsMotion> OnBuyGear;

		public GameObject soldObj;

		public bool HasGear => gearMotion != null;

		internal bool HasOffer => loadingOffer || HasGear;

		public void InitUI(GearsRecord gearsRecord)
		{
			ResetSlot();
			this.gearsRecord = gearsRecord;
			if (tmpPrice)
				tmpPrice.text = gearsRecord.Price.ToString();
			if (tmpDescription)
				tmpDescription.text = gearsRecord.Description;
			if (coinIcon)
				coinIcon.SetActive(gearsRecord.BuyType == "Coin");
			if (adsIcon)
				adsIcon.SetActive(gearsRecord.BuyType == "Ads");
			if (soldObj)
				soldObj.SetActive(false);
			if (imgFrame)
			{
				imgFrame.gameObject.SetActive(true);
				int frameIndex = gearsRecord.Level - 1;
				if (frame != null && frameIndex >= 0 && frameIndex < frame.Length)
					imgFrame.sprite = frame[frameIndex];
			}
			UpdateUICoin(GameDataManager.Instance.GamePlaySessionData.GetCurrentCoin());
			global::GameAction.GameAction.Subscribe<UpdateGamePlayCoinSignal>(OnUpdateCoin);
			InitGears(gearsRecord, offerVersion).Forget();
		}

		private void OnDisable()
		{
			CancelPendingPreview();
			if (isDragging && gearMotion)
				gearMotion.FinishDragPose();
			isDragging = false;
			ReturnPreviewToSlot();
		}

		private void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<UpdateGamePlayCoinSignal>(OnUpdateCoin);
		}

		private void OnUpdateCoin(UpdateGamePlayCoinSignal obj)
		{
			UpdateUICoin(obj.NewCoin);
		}

		private void UpdateUICoin(int coin)
		{
			if (gearsRecord == null)
				return;

			Color priceColor = coin < gearsRecord.Price ? hideColor : showColor;
			if (tmpPrice)
				tmpPrice.color = priceColor;
			if (imgCoin)
				imgCoin.color = priceColor;
		}

		private void ResetUI()
		{
			if (tmpDescription)
				tmpDescription.text = string.Empty;
			if (coinIcon)
				coinIcon.SetActive(false);
			if (adsIcon)
				adsIcon.SetActive(false);
			global::GameAction.GameAction.Unsubscribe<UpdateGamePlayCoinSignal>(OnUpdateCoin);
		}

		private async UniTask InitGears(GearsRecord record, uint version)
		{
			var manager = GameDataManager.Instance;
			var session = manager.GamePlaySessionData;
			loadingOffer = true;
			var prefab = await AddressableHelper.LoadComponent<BaseGearsMotion>(record.Id);
			if (!this || version != offerVersion || !ReferenceEquals(gearsRecord, record))
				return;

			loadingOffer = false;
			if (!prefab || !gearsHolder || manager.GamePlaySessionData != session)
				return;

			gearMotion = prefab.Spawn(Vector3.zero, Quaternion.identity, gearsHolder);
			gearMotion.transform.localPosition = Vector3.zero;
			gearMotion.transform.localScale = Vector3.one;
			gearMotion.gamePlaySessionData = session;
			gearMotion.InitGearsData(record);
			gearMotion.isBuyingGears = true;
			previewRaycastGroup = gearMotion.GetComponent<CanvasGroup>();
			if (!previewRaycastGroup)
				previewRaycastGroup = gearMotion.gameObject.AddComponent<CanvasGroup>();
			previewRaycastGroup.blocksRaycasts = false;
			if (weaponBack)
				weaponBack.SetActive(record.GearsType == "Attack");
			SetTutorialLock(tutorialLocked);
		}

		private void BuyGears()
		{
			var purchasedGear = gearMotion;
			ResetUI();
			gearMotion = null;
			previewRaycastGroup = null;
			if (soldObj)
				soldObj.SetActive(true);
			OnBuyGear?.Invoke(purchasedGear);
		}

		public void ResetSlot()
		{
			CancelPendingPreview();
			ResetUI();
			if (isDragging)
				GearsManager.instance?.UnHighlightGears();
			isDragging = false;
			tutorialLocked = false;
			previewRaycastGroup = null;
			if (gearMotion)
			{
				gearMotion.gameObject.SetActive(false);
				Destroy(gearMotion.gameObject);
				gearMotion = null;
			}

			gearsRecord = null;
			if (weaponBack)
				weaponBack.SetActive(false);
			if (tmpPrice)
				tmpPrice.text = string.Empty;
		}

		private void CancelPendingPreview()
		{
			offerVersion++;
			loadingOffer = false;
		}

		internal void SetTutorialLock(bool locked)
		{
			tutorialLocked = locked;
			if (gearMotion)
				gearMotion.gameObject.SetActive(!locked);
			if (soldObj)
				soldObj.SetActive(locked || !HasOffer);
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (isDragging && dragParent && gearMotion)
				gearMotion.MoveDraggedGear(dragParent, eventData);
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (tutorialLocked || !gearMotion || gearMotion.IsMergePending || gearsRecord?.BuyType != "Coin" ||
				gearMotion.gamePlaySessionData?.canHandelGear != true ||
				gearMotion.gamePlaySessionData.GetCurrentCoin() < gearsRecord.Price)
				return;

			dragParent = GearsManager.instance && GearsManager.instance.draggingHolder
				? GearsManager.instance.draggingHolder as RectTransform : gearsHolder as RectTransform;
			if (!dragParent)
				return;

			isDragging = true;
			gearMotion.PrepareDragPose();
			GearsManager.instance?.HighlightGears(gearMotion);
		}

		public async void OnEndDrag(PointerEventData eventData)
		{
			if (!isDragging || !gearMotion)
				return;

			isDragging = false;
			gearMotion.FinishDragPose();
			var view = GamePlayManager.Instance?.gamePlayUIView;
			if (gearMotion is not CoreGears)
				view?.ShowSellPrice(null);
			GearsManager.instance?.UnHighlightGears();
			var session = gearMotion.gamePlaySessionData;
			BaseGearsHolder holder = null;
			if (session.canHandelGear && session.GetCurrentCoin() >= gearsRecord.Price)
				holder = gearMotion.FindDropHolder(dropHits);

			if (holder && holder.IsAddGear)
			{
				var sourceGear = gearMotion;
				int price = gearsRecord.Price;
				uint version = offerVersion;
				if (await sourceGear.TryMergeInto(holder,
					() => this && isActiveAndEnabled && !tutorialLocked && offerVersion == version &&
						gearMotion == sourceGear && session.GetCurrentCoin() >= price,
					() =>
					{
						BuyGears();
						sourceGear.isBuyingGears = false;
						session.AddGamePlayCoin(-price);
					}))
					return;
				if (!this || !sourceGear || gearMotion != sourceGear || offerVersion != version)
					return;
			}
			else if (holder)
			{
				var purchasedGear = gearMotion;
				int price = gearsRecord.Price;
				Vector3 dropPosition = purchasedGear.transform.position;
				previewRaycastGroup.blocksRaycasts = true;
				BuyGears();
				purchasedGear.isBuyingGears = false;
				purchasedGear.PlaceInEmptyHolder(holder);
				view?.ShowGearTip(purchasedGear.gearsRecord.NewTip, dropPosition);
				session.AddGamePlayCoin(-price);
				return;
			}

			ReturnPreviewToSlot();
		}

		private void ReturnPreviewToSlot()
		{
			if (!gearMotion || !gearsHolder)
				return;

			if (gearMotion.transform.parent != gearsHolder)
				gearMotion.transform.SetParent(gearsHolder, false);
			gearMotion.transform.localPosition = Vector3.zero;
		}
	}
}
