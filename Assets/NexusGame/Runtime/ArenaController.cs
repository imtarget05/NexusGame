using System.Collections.Generic;
using NexusGame.Core;
using Unity.Profiling;
using UnityEngine;

namespace NexusGame.Runtime
{
    // Original prototype scene. Does not modify or depend on AnyRPG gameplay internals.
    public sealed class ArenaController : MonoBehaviour
    {
        public EncounterConfig config;
        public Transform player;
        public Material enemyMaterial;
        private EnemyPool pool;
        private Health playerHealth;
        private Quest quest;
        private Inventory inventory;
        private Cooldown attack=new Cooldown();
        private readonly Dictionary<GameObject,Health> enemies=new Dictionary<GameObject,Health>();
        private readonly List<GameObject> defeated=new List<GameObject>();
        private float nextSpawn,nextHit;
        private bool ready;
        private int seed=42;
        private Vector3 initialPlayerPosition;
        private static readonly ProfilerMarker UpdateMarker=new ProfilerMarker("NexusGame.Arena.Update");
        private void Start()
        {
            if(!config||!config.Valid||!player){Debug.LogError("NexusGame missing valid config/player",this);enabled=false;return;}
            pool=new EnemyPool(transform,config.maxEnemies,enemyMaterial);
            initialPlayerPosition=player.position;ResetMission();ready=true;
        }
        private void Update()
        {
            if(!ready)return;
            if(KeyboardControls.RestartPressed()){ResetMission();return;}
            if(!playerHealth.Alive||quest.Complete)return;
            using(UpdateMarker.Auto())
            {
                var pos=player.position+KeyboardControls.Movement()*config.moveSpeed*Time.deltaTime;
                player.position=new Vector3(Mathf.Clamp(pos.x,-9,9),pos.y,Mathf.Clamp(pos.z,-9,9));
                if(KeyboardControls.ActionPressed()&&attack.TryUse(Time.timeAsDouble,config.attackCooldown))Attack();
                if(Time.time>=nextSpawn&&enemies.Count<config.maxEnemies)
                {
                    // Deterministic perimeter sequence; no global RNG mutation.
                    float a=(seed++*137.50776f)*Mathf.Deg2Rad;
                    var enemy=pool.Acquire(new Vector3(Mathf.Cos(a)*8,1,Mathf.Sin(a)*8));
                    if(enemy)enemies.Add(enemy,new Health(config.enemyHealth));
                    nextSpawn=Time.time+1.2f;
                }
                foreach(var enemy in enemies.Keys)
                {
                    var direction=player.position-enemy.transform.position;direction.y=0;
                    if(direction.sqrMagnitude>1.6f)enemy.transform.position+=direction.normalized*config.enemySpeed*Time.deltaTime;
                    else if(Time.time>=nextHit){playerHealth.Damage(config.enemyDamage);nextHit=Time.time+0.65f;}
                }
            }
        }
        private void ResetMission()
        {
            foreach(var enemy in enemies.Keys)pool.Release(enemy);enemies.Clear();defeated.Clear();
            player.position=initialPlayerPosition;playerHealth=new Health(config.playerHealth);quest=new Quest(config.questGoal);
            inventory=new Inventory(100);attack=new Cooldown();nextSpawn=Time.time;nextHit=Time.time;seed=42;
        }
        private void Attack()
        {
            defeated.Clear();
            foreach(var pair in enemies)
            {
                if((pair.Key.transform.position-player.position).sqrMagnitude>9f)continue;
                pair.Value.Damage(config.attackDamage);
                if(!pair.Value.Alive)defeated.Add(pair.Key);
            }
            foreach(var obj in defeated){enemies.Remove(obj);pool.Release(obj);quest.Record();inventory.Add("energy-core",1);}
        }
        private void OnGUI()
        {
            if(!ready)return;
            GUILayout.BeginArea(new Rect(16,16,360,200),GUI.skin.box);
            GUILayout.Label("NEXUSGAME | Sentinel Outpost");
            GUILayout.Label("HP: "+playerHealth.Current+" / "+playerHealth.Maximum);
            GUILayout.Label("Quest: "+quest.Progress+" / "+quest.Goal+"  |  Cores: "+inventory.Get("energy-core"));
            GUILayout.Label("WASD move | SPACE pulse | R restart");
            if(quest.Complete)GUILayout.Label("MISSION COMPLETE");
            if(!playerHealth.Alive)GUILayout.Label("MISSION FAILED");
            GUILayout.EndArea();
        }
        private void OnDestroy(){pool?.Dispose();}
    }
}
