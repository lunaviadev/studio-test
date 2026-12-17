using System.Collections;
using System.Linq;
using NUnit.Framework;
using Prototype.Abilities;
using Prototype.Core;
using Prototype.Enemies;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Prototype.Tests
{
    public sealed class ArenaSmokeTests
    {
        [UnitySetUp]
        public IEnumerator LoadArena()
        {
            yield return SceneManager.LoadSceneAsync("Arena", LoadSceneMode.Single);
            yield return null;
        }

        private static Health PlayerHealth() =>
            Object.FindObjectsByType<Health>(FindObjectsSortMode.None).Single(h => h.Team == Team.Player);

        [UnityTest]
        public IEnumerator Spawner_FillsArenaWithEnemies()
        {
            yield return new WaitForSeconds(0.2f);
            int enemies = Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length;
            Assert.AreEqual(3, enemies);
        }

        [UnityTest]
        public IEnumerator Enemies_AreOnNavMesh_AndCloseInOnPlayer()
        {
            yield return new WaitForSeconds(0.2f);
            Health player = PlayerHealth();
            EnemyController[] enemies = Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
            float[] before = enemies.Select(e => Vector3.Distance(e.transform.position, player.transform.position)).ToArray();

            foreach (EnemyController e in enemies)
            {
                var agent = e.GetComponent<UnityEngine.AI.NavMeshAgent>();
                Debug.Log($"[Smoke] {e.name} at {e.transform.position} onNavMesh={agent.isOnNavMesh} " +
                          $"stopped={agent.isOnNavMesh && agent.isStopped} hasPath={agent.hasPath}");
                Assert.IsTrue(agent.isOnNavMesh, $"{e.name} spawned off the NavMesh");
            }

            yield return new WaitForSeconds(1.5f);

            for (int i = 0; i < enemies.Length; i++)
            {
                float after = Vector3.Distance(enemies[i].transform.position, player.transform.position);
                Assert.Less(after, before[i] - 1f, $"enemy {i} did not approach the player ({before[i]:F1} -> {after:F1})");
            }
        }

        [UnityTest]
        public IEnumerator BothAbilities_Cast_ThenGoOnCooldown()
        {
            var caster = Object.FindAnyObjectByType<AbilityCaster>();
            int cooldownEvents = 0;
            caster.CooldownStarted += (_, __) => cooldownEvents++;

            Assert.IsTrue(caster.TryCast(0), "melee should cast");
            Assert.IsTrue(caster.TryCast(1), "projectile should cast");
            Assert.IsFalse(caster.TryCast(0), "melee should now be on cooldown");
            Assert.AreEqual(2, cooldownEvents);

            yield return new WaitForSeconds(0.5f);
        }

        [UnityTest]
        public IEnumerator Projectile_DamagesEnemyInItsPath()
        {
            Health player = PlayerHealth();
            EnemyController enemy = Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None).First();
            Health enemyHealth = enemy.GetComponent<Health>();
            enemy.enabled = false;
            enemy.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(player.transform.position + Vector3.forward * 5f);

            var caster = player.GetComponent<AbilityCaster>();
            player.transform.rotation = Quaternion.identity;
            yield return null;

            player.GetComponent<Prototype.Player.PlayerAim>().enabled = false;
            var ability = (ProjectileAbility)caster.Slots[1];
            Vector3 origin = player.transform.position + Vector3.up;
            ability.Activate(new AbilityContext(player.gameObject, Team.Player, origin, Vector3.forward));

            yield return new WaitForSeconds(0.6f);
            Assert.Less(enemyHealth.Current, enemyHealth.Max);
        }

        [UnityTest]
        public IEnumerator PlayerDeath_ShowsDeathPanel()
        {
            Health player = PlayerHealth();
            player.TryApplyDamage(new DamageInfo(9999f, Team.Enemy, null, Vector3.zero, Vector3.zero, default));
            yield return null;

            Assert.IsTrue(player.IsDead);
            GameObject panel = GameObject.Find("Death Panel");
            Assert.IsNotNull(panel, "death panel should be active");
        }
    }
}
