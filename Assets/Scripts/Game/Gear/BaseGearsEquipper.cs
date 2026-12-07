using AttackSystem.Weapons;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	public class BaseGearsEquipper : BaseGearsHolder
	{
		private const float ChargeDuration = 0.3f;
		private const float TurretMaxAngle = 42f;
		private const float TurretAimTime = 0.12f;
		private const float TurretTargetInterval = 0.075f;
		private const float RecoilDuration = 0.19f;

		public Image imgIcon;

		public Image iconFrame;

		public Image hideIcon;

		private float requirePower;

		private float currentPower;

		private Tween fillTween;
		private Image turretBody;
		private Image turretDimBody;
		private Transform turretMuzzle;
		private Transform turretTarget;
		private bool hasAimingTurret;
		private float turretAngle;
		private float turretTurnVelocity;
		private float nextTurretTargetCheck;

		private Transform ShotOrigin => hasAimingTurret && turretMuzzle ? turretMuzzle : shotPosition;

		public Transform shotPosition;

		public override void AddGear(BaseGears gear)
		{
			base.AddGear(gear);
			Sprite weapon = ZombieBattleArt.Weapon(gear.gearsRecord?.Id);
			if (!weapon && gear.imgIcon)
				weapon = gear.imgIcon.sprite;
			Sprite turretUpper = imgIcon && hideIcon ? ZombieBattleArt.WeaponAimBody(weapon) : null;
			Sprite turretBase = turretUpper ? ZombieBattleArt.WeaponAimBase() : null;
			SetTurretArt(turretBase && turretUpper ? turretUpper : null);
			if (hasAimingTurret)
				weapon = turretBase;
			if (imgIcon)
			{
				imgIcon.sprite = weapon;
				imgIcon.SetNativeSize();
			}

			if (hideIcon)
			{
				hideIcon.sprite = weapon;
				hideIcon.SetNativeSize();
			}
			if (iconFrame)
				iconFrame.gameObject.SetActive(true);
			requirePower = gear.gearsRecord?.FillToActive ?? 0f;
			currentPower = 0f;
			if (imgIcon)
				imgIcon.fillAmount = 0f;
		}

		public override void RemoveGear(BaseGears gear)
		{
			if (gears != gear)
				return;

			base.RemoveGear(gear);
			SetTurretArt(null);
			if (imgIcon)
				imgIcon.sprite = null;
			if (hideIcon)
				hideIcon.sprite = null;
			if (iconFrame)
				iconFrame.gameObject.SetActive(false);
			requirePower = 0f;
		}

		private void SetTurretArt(Sprite body)
		{
			hasAimingTurret = body;
			turretTarget = null;
			turretAngle = turretTurnVelocity = nextTurretTargetCheck = 0f;
			if (hasAimingTurret && !turretBody)
			{
				turretBody = CreateTurretBody(imgIcon);
				turretDimBody = CreateTurretBody(hideIcon);
				var muzzle = new GameObject("Turret muzzle", typeof(RectTransform)).GetComponent<RectTransform>();
				muzzle.SetParent(turretBody.rectTransform, false);
				muzzle.anchorMin = muzzle.anchorMax = new Vector2(0.5f, 0.975f);
				muzzle.anchoredPosition = Vector2.zero;
				turretMuzzle = muzzle;
			}

			if (!turretBody)
				return;

			foreach (var layer in new[] { turretBody, turretDimBody })
			{
				layer.sprite = body;
				layer.rectTransform.localRotation = Quaternion.identity;
				layer.rectTransform.anchoredPosition = Vector2.zero;
				layer.gameObject.SetActive(hasAimingTurret);
			}
		}

		private static Image CreateTurretBody(Image source)
		{
			var layer = new GameObject("Turret aiming barrel", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
			var rect = layer.rectTransform;
			rect.SetParent(source.rectTransform, false);
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.one;
			rect.pivot = new Vector2(0.5f, 0.332f);
			rect.offsetMin = rect.offsetMax = Vector2.zero;
			layer.color = source.color;
			layer.type = source.type;
			layer.fillMethod = source.fillMethod;
			layer.fillOrigin = source.fillOrigin;
			layer.fillClockwise = source.fillClockwise;
			layer.maskable = source.maskable;
			layer.raycastTarget = false;
			return layer;
		}

		private void LateUpdate()
		{
			if (!hasAimingTurret || Time.deltaTime <= 0f)
				return;

			var weapon = (gears as BaseGearAttack)?.baseWeapon;
			if (Time.time >= nextTurretTargetCheck)
			{
				turretTarget = weapon ? weapon.AimTarget() : null;
				nextTurretTargetCheck = Time.time + TurretTargetInterval;
			}

			float desired = DesiredTurretAngle(turretTarget);

			turretAngle = Mathf.SmoothDampAngle(turretAngle, desired, ref turretTurnVelocity, TurretAimTime);
			var rotation = Quaternion.Euler(0f, 0f, turretAngle);
			turretBody.rectTransform.localRotation = rotation;
			turretDimBody.rectTransform.localRotation = rotation;

			float recoil = RecoilOffset(weapon);
			Vector3 shift = rotation * (Vector3.down * (recoil * turretBody.rectTransform.rect.height));
			turretBody.rectTransform.anchoredPosition = shift;
			turretDimBody.rectTransform.anchoredPosition = shift;
			turretBody.fillAmount = imgIcon.fillAmount;
			if (weapon is LaserStraightWeapon laser)
				laser.RefreshAfterTurretAim();
		}

		private float DesiredTurretAngle(Transform target)
		{
			if (!target || !target.gameObject.activeInHierarchy)
				return 0f;

			var barrel = turretBody.rectTransform;
			var mount = barrel.parent;
			Vector3 pivot = barrel.position - mount.TransformVector(barrel.anchoredPosition);
			Vector3 direction = mount.InverseTransformVector(target.position - pivot);
			return Mathf.Clamp(Mathf.Atan2(-direction.x, direction.y) * Mathf.Rad2Deg,
				-TurretMaxAngle, TurretMaxAngle);
		}

		private bool CallShot(BaseGearAttack attack)
		{
			// Wait for the barrel to follow a newly selected target before firing a straight beam.
			if (hasAimingTurret && attack.baseWeapon is LaserStraightWeapon laser && laser.RequiresAlignedMuzzle)
			{
				Transform target = laser.AimTarget();
				if (target && Mathf.Abs(Mathf.DeltaAngle(turretAngle, DesiredTurretAngle(target))) > 8f)
					return false;
			}

			return attack.CallShot(ShotOrigin);
		}

		private static float RecoilOffset(AttackSystem.BaseWeapon weapon)
		{
			if (!weapon || weapon.gamePlaySessionData?.isBattle != true)
				return 0f;

			float elapsed = Time.time - weapon.LastShotTime;
			if (weapon is LaserStraightWeapon laser && laser.IsFiring)
				return .019f + .009f * Mathf.Sin(elapsed * 46f);

			float progress = Mathf.Clamp01(elapsed / RecoilDuration);
			float strength = weapon switch
			{
				RocketLauncherWeapon => .15f,
				FireShooterWeapon => .055f,
				IceShooterFreeze or IceShooterShow => .085f,
				LightningShooter => .075f,
				_ => .10f
			};
			// A quick kick followed by a softer recovery into the same aim angle.
			float recovery = 1f - progress;
			return strength * recovery * recovery;
		}

		public void FillGear(float power)
		{
			if (!(gears is BaseGearAttack attack) || requirePower <= 0f || power <= 0f)
				return;

			if (imgIcon && imgIcon.fillAmount >= 0.95f)
			{
				if (CallShot(attack))
				{
					imgIcon.fillAmount = 0f;
					currentPower = 0f;
				}
				return;
			}

			float total = currentPower + power;
			int shots = (int)(total / requirePower);
			float remainingPower = total % requirePower;
			fillTween?.Kill();
			if (!imgIcon)
			{
				if (shots == 0)
					currentPower = total;
				else if (CallShot(attack))
					currentPower = 0f;
				return;
			}

			if (shots == 0)
			{
				currentPower = total;
				fillTween = imgIcon.DOFillAmount(currentPower / requirePower, ChargeDuration).SetLink(imgIcon.gameObject);
				return;
			}

			FireAfterCharge(shots, remainingPower).Forget();
		}

		private async UniTask FireAfterCharge(int charges, float remainingPower)
		{
			var sequence = DOTween.Sequence().SetLink(imgIcon.gameObject);
			for (int index = 0; index < charges; index++)
			{
				sequence.Append(imgIcon.DOFillAmount(1f, ChargeDuration));
				await UniTask.WaitForSeconds(ChargeDuration);
				if (!this || !imgIcon)
					return;
				if (gears is BaseGearAttack attack)
				{
					if (CallShot(attack))
					{
						imgIcon.fillAmount = 0f;
						currentPower = 0f;
					}
					return;
				}
				imgIcon.fillAmount = 0f;
			}

			currentPower = remainingPower;
			if (remainingPower > 0f && requirePower > 0f)
				sequence.Append(imgIcon.DOFillAmount(remainingPower / requirePower, ChargeDuration));
			fillTween = sequence;
		}
	}
}
