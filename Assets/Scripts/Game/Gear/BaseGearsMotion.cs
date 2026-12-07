using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Data;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Other;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Gear
{
	public class BaseGearsMotion : BaseGears, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
	{
		private static readonly Vector3 DragOffset = new Vector3(0f, 1.5f, 0f);

		protected Vector3 startPosition;

		protected Transform startParent;

		public UnityAction OnBuyGears;

		public bool isBuyingGears;

		public GamePlaySessionData gamePlaySessionData;

		protected BaseGearsHolder lastTimeHighlight;

		protected BaseGears lastHightlightGears;

		private RectTransform boardDragParent;
		private CanvasGroup boardDragGroup;
		private bool previousBlocksRaycasts;
		private uint mergeVersion;

		internal bool IsMergePending { get; private set; }
		private readonly List<RaycastResult> boardDropHits = new();

		private void Awake()
		{
		}

		public override void DespawnGears()
		{
			mergeVersion++;
			IsMergePending = false;
			OnBuyGears = null;
			isBuyingGears = false;
			if (boardDragParent && boardDragGroup)
				boardDragGroup.blocksRaycasts = previousBlocksRaycasts;
			boardDragParent = null;
			boardDragGroup = null;
			startParent = null;
			base.DespawnGears();
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			OnBeginDragGear(eventData);
		}

		public virtual void OnBeginDragGear(PointerEventData eventData)
		{
			if (IsMergePending || !currentHolder || gamePlaySessionData?.canHandelGear != true || !GearsManager.instance)
				return;

			var dragParent = GearsManager.instance.draggingHolder as RectTransform;
			if (!dragParent)
				return;

			startParent = transform.parent;
			startPosition = transform.position;
			boardDragParent = dragParent;
			boardDragGroup = GetComponent<CanvasGroup>();
			if (!boardDragGroup)
				boardDragGroup = gameObject.AddComponent<CanvasGroup>();
			previousBlocksRaycasts = boardDragGroup.blocksRaycasts;
			boardDragGroup.blocksRaycasts = false;
			if (this is not CoreGears && gearsRecord != null)
				GamePlayManager.Instance?.gamePlayUIView?.ShowSellPrice(gearsRecord.Sell);
			PrepareDragPose();
			GearsManager.instance.HighlightGears(this);
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
			OnDragGear(eventData);
		}

		public void OnDragGear(PointerEventData eventData)
		{
			if (boardDragParent)
				MoveDraggedGear(boardDragParent, eventData);
		}

		internal virtual void PrepareDragPose()
		{
			transform.SetAsLastSibling();
			transform.position += DragOffset;
		}

		internal virtual void FinishDragPose()
		{
		}

		internal void MoveDraggedGear(RectTransform dragParent, PointerEventData eventData)
		{
			if (transform.parent != dragParent)
				transform.SetParent(dragParent, true);
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(dragParent,
				eventData.position, eventData.pressEventCamera, out Vector3 pointer))
				transform.position = pointer + DragOffset;
		}

		protected virtual void HighlightHolder()
		{
		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
			OnEndDragGear(eventData);
		}

		public virtual async void OnEndDragGear(PointerEventData eventData)
		{
			if (!boardDragParent)
				return;

			boardDragParent = null;
			FinishDragPose();
			var view = GamePlayManager.Instance?.gamePlayUIView;
			bool canSell = this is not CoreGears && gearsRecord != null;
			if (canSell)
				view?.ShowSellPrice(null);
			GearsManager.instance?.UnHighlightGears();

			BaseGearsHolder target = null;
			bool canHandleGear = gamePlaySessionData?.canHandelGear == true && currentHolder;
			if (canHandleGear)
				target = FindDropHolder(boardDropHits);
			boardDragGroup.blocksRaycasts = previousBlocksRaycasts;
			if (target && target != currentHolder)
			{
				if (target.IsAddGear)
				{
					var sourceHolder = currentHolder;
					var dragRecord = gearsRecord;
					if (await TryMergeInto(target) || !this || !isActiveAndEnabled ||
						currentHolder != sourceHolder || !ReferenceEquals(gearsRecord, dragRecord))
						return;
				}
				else
				{
					Vector3 releasePosition = transform.position;
					currentHolder.RemoveGear(this);
					PlaceInEmptyHolder(target);
					view?.ShowGearTip(gearsRecord?.NewTip, releasePosition);
					return;
				}
			}

			if (gamePlaySessionData?.canHandelGear == true && currentHolder && canSell && view && view.sellCanvas &&
				Vector2.Distance(transform.position, view.sellCanvas.transform.position) <= 1f)
			{
				SellGears();
				return;
			}

			transform.SetParent(startParent, true);
			transform.position = startPosition;
		}

		protected void UnHighlightCurrentGears()
		{
		}

		protected virtual void SellGears()
		{
			gamePlaySessionData.AddGamePlayCoin(gearsRecord.Sell);
			currentHolder.RemoveGear(this);
			DespawnGears();
			GamePlayManager.Instance?.gamePlayUIView?.UpdateTmpPower();
		}

		protected bool CheckDropAble()
		{
			return false;
		}

		protected virtual BaseGearsHolder GetDropHolder(RaycastResult result)
		{
			return result.gameObject.GetComponent<BaseGearsHolder>();
		}

		protected virtual bool IsBlockedHolder(BaseGearsHolder holder)
		{
			return holder is BaseGearsEquipper;
		}

		internal void PlaceInEmptyHolder(BaseGearsHolder holder)
		{
			holder.AddGear(this);
			OnDropSuccess(holder);
			GearsManager.instance?.ChainVisual.Drop(this, merged: false);
		}

		protected virtual void OnDropSuccess(BaseGearsHolder holder)
		{
		}

		protected void CheckToMergeGears(BaseGearsHolder holder)
		{
			TryMergeInto(holder).Forget();
		}

		internal BaseGearsHolder FindDropHolder(List<RaycastResult> hits)
		{
			if (!EventSystem.current)
				return null;

			var dropPoint = new PointerEventData(EventSystem.current)
			{
				position = RectTransformUtility.WorldToScreenPoint(Camera.main, transform.position)
			};
			EventSystem.current.RaycastAll(dropPoint, hits);
			int holderLayer = LayerMask.NameToLayer("HoldPosition");
			BaseGearsHolder holder = null;
			foreach (RaycastResult hit in hits)
			{
				if (hit.gameObject.layer != holderLayer)
					continue;

				var candidate = GetDropHolder(hit);
				if (!candidate)
					continue;

				if (!IsBlockedHolder(candidate))
					holder = candidate;
				break;
			}
			hits.Clear();
			return holder;
		}

		internal async UniTask<bool> TryMergeInto(BaseGearsHolder holder,
			Func<bool> canCommitPurchase = null, Action completePurchase = null)
		{
			if (IsMergePending || !holder || !holder.CanMergeWith(this))
				return false;

			var replaced = holder.GetGear();
			if (TargetGearIsBusy(replaced))
				return false;

			var sourceRecord = gearsRecord;
			var sourceHolder = currentHolder;
			var session = gamePlaySessionData;
			var manager = GameDataManager.Instance;
			var nextRecord = manager.GetGearsRecord(sourceRecord.MergeId);
			if (nextRecord.Id != sourceRecord.MergeId)
				return false;

			Vector3 tipPosition = holder.transform.position;
			uint version = ++mergeVersion;
			IsMergePending = true;
			try
			{
				var prefab = await AddressableHelper.LoadComponent<BaseGearsMotion>(nextRecord.Id);
				if (!this || !isActiveAndEnabled || !prefab || !holder || version != mergeVersion ||
					!ReferenceEquals(gearsRecord, sourceRecord) || currentHolder != sourceHolder ||
					session?.canHandelGear != true || manager.GamePlaySessionData != session ||
					holder.GetGear() != replaced || !holder.CanMergeWith(this))
					return false;
				if (TargetGearIsBusy(replaced) || (canCommitPurchase != null && !canCommitPurchase()))
					return false;

				completePurchase?.Invoke();
				var merged = prefab.Spawn(Vector3.zero, Quaternion.identity, holder.transform);
				merged.transform.localScale = Vector3.one;
				if (merged.TryGetComponent<CanvasGroup>(out var raycastGroup))
					raycastGroup.blocksRaycasts = true;
				merged.gamePlaySessionData = session;
				merged.InitGearsData(nextRecord);

				OnMergeComplete(merged);
				currentHolder?.RemoveGear(this);
				holder.RemoveGear(replaced);
				holder.AddGear(merged);
				GearsManager.instance?.ChainVisual.Drop(merged, merged: true);

				GamePlayManager.Instance?.gamePlayUIView?.ShowGearTip(sourceRecord.MergeTip, tipPosition);
				manager.GameData.MergeCount++;
				if (nextRecord.Level == 4)
					manager.GameData.UpgradeGearToMaxCount++;
				replaced.DespawnGears();
				DespawnGears();
				return true;
			}
			finally
			{
				if (version == mergeVersion)
					IsMergePending = false;
			}
		}

		private static bool TargetGearIsBusy(BaseGears gear)
		{
			return gear is BaseGearsMotion motion && (motion.boardDragParent || motion.IsMergePending);
		}

		protected virtual void OnMergeComplete(BaseGearsMotion newGear)
		{
		}

		protected bool CheckToBuyGear()
		{
			return false;
		}

		protected Vector2 GetPointerPosition()
		{
			return default;
		}
	}
}
