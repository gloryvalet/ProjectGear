using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using AttackSystem.EnemyAttack.Common;
using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack
{
	public class AlchemistSkill : ActiveByMoveSkill
	{
		public string skillID;

		private readonly HashSet<EnemyPack> addedEnemy = new();

		public ParticleSystem addEffect;
		public LineRenderer addLine;
		public float laserSize;
		public GameObject beam1;
		public GameObject beam2;

		private void Start()
		{
			addLine.startWidth = laserSize;
			addLine.endWidth = laserSize;
		}

		public override async void CastSkill()
		{
			base.CastSkill();

			var target = enemyManager.FindRandomNormalEnemy(enemyPack);
			if (target == null || addedEnemy.Contains(target))
				return;

			Vector3 origin = transform.position;
			Vector3 destination = target.center.position;
			addLine.positionCount = 2;
			addLine.SetPosition(0, origin);
			addLine.SetPosition(1, destination);
			beam1.transform.position = origin;
			beam2.transform.position = destination;
			beam1.SetActive(true);
			beam2.SetActive(true);
			addEffect.transform.position = destination;
			addEffect.Play();

			await UniTask.WaitForSeconds(0.5f);
			if (!this || !isInitialized)
				return;

			var session = GameDataManager.Instance.GamePlaySessionData;
			if (session?.enemyPacks?.Contains(target) == true && target.currentHealth > 0)
			{
				enemyManager.GrantEnemySkill(target, skillID);
				addedEnemy.Add(target);
			}

			addLine.positionCount = 0;
			beam1.SetActive(false);
			beam2.SetActive(false);
		}
	}
}
