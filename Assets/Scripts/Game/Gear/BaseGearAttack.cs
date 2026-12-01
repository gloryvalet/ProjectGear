using AttackSystem;
using Cysharp.Threading.Tasks;
using Manager;
using Other;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Gear
{
	public class BaseGearAttack : BaseGearsMotion
	{
		public BaseWeapon baseWeapon;

		private string loadedWeaponAddress;
		private uint weaponRequest;

		protected override void OnGearReady()
		{
			AddWeapon();
		}

		public void AddWeapon()
		{
			LoadWeapon().Forget();
		}

		private async UniTask LoadWeapon()
		{
			uint request = ++weaponRequest;
			var gear = gearsRecord;
			if (gear == null || string.IsNullOrEmpty(gear.WeaponId))
				return;

			var manager = GameDataManager.Instance;
			if (manager.WeaponData == null)
				return;

			var weapon = manager.GetWeaponRecord(gear.WeaponId);
			var fragment = manager.FragmentData != null ? manager.GetFragmentRecord(gear.FragmentId) : null;
			string address = weapon.AdddressPath;
			if (baseWeapon && loadedWeaponAddress != null && loadedWeaponAddress != address)
			{
				Destroy(baseWeapon.gameObject);
				baseWeapon = null;
			}

			if (!baseWeapon)
			{
				var prefab = await AddressableHelper.LoadComponent<BaseWeapon>(address);
				if (!this || !prefab || request != weaponRequest || !ReferenceEquals(gearsRecord, gear))
					return;

				if (!baseWeapon)
				{
					baseWeapon = Instantiate(prefab);
					var weaponTransform = baseWeapon.transform;
					weaponTransform.SetParent(transform);
					weaponTransform.localPosition = Vector3.zero;
					weaponTransform.localScale = Vector3.one;
					loadedWeaponAddress = address;
				}
			}

			baseWeapon.gamePlaySessionData = manager.GamePlaySessionData;
			baseWeapon.SetupWeapon(weapon, fragment);
		}

		protected override void HighlightHolder()
		{
		}

		protected override BaseGearsHolder GetDropHolder(RaycastResult result)
		{
			return result.gameObject.GetComponent<BaseGearsEquipper>();
		}

		protected override bool IsBlockedHolder(BaseGearsHolder holder)
		{
			return false;
		}

		public override void TriggerGears(float addPower)
		{
			base.TriggerGears(addPower);
			if (currentHolder is BaseGearsEquipper equipper)
				equipper.FillGear(addPower);
		}

		public bool CallShot(Transform shotPosition)
		{
			return baseWeapon && baseWeapon.Shot(shotPosition);
		}

		protected override void OnMergeComplete(BaseGearsMotion newGear)
		{
			if (newGear is BaseGearAttack attack)
				attack.AddWeapon();
		}
	}
}
