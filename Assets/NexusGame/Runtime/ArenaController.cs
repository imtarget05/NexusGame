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
        private bool paused;
        private int seed=42;
        private Vector3 initialPlayerPosition;
        private Vector3 touchMove;
        private bool touchPulseRequested;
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
            if(paused||!playerHealth.Alive||quest.Complete){touchMove=Vector3.zero;touchPulseRequested=false;return;}
            using(UpdateMarker.Auto())
            {
                var input=KeyboardControls.Movement()+touchMove;
                if(input.sqrMagnitude>1f)input.Normalize();
                var pos=player.position+input*config.moveSpeed*Time.deltaTime;
                player.position=new Vector3(Mathf.Clamp(pos.x,-9,9),pos.y,Mathf.Clamp(pos.z,-9,9));
                if((KeyboardControls.ActionPressed()||touchPulseRequested)&&attack.TryUse(Time.timeAsDouble,config.attackCooldown))Attack();
                touchPulseRequested=false;
                touchMove=Vector3.zero;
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
            inventory=new Inventory(100);attack=new Cooldown();nextSpawn=Time.time;nextHit=Time.time;seed=42;paused=false;
            touchMove=Vector3.zero;touchPulseRequested=false;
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
            float w=Mathf.Min(360f,Screen.width-32f);
            GUILayout.BeginArea(new Rect(16,16,w,210),GUI.skin.box);
            GUILayout.Label("NEXUSGAME | Sentinel Outpost (Offline-Ready)");
            GUILayout.Label("HP: "+playerHealth.Current+" / "+playerHealth.Maximum+"  |  Enemies: "+enemies.Count);
            GUILayout.Label("Quest: "+quest.Progress+" / "+quest.Goal+"  |  Cores: "+inventory.Get("energy-core"));
            GUILayout.Label("WASD / Touch D-Pad: move | SPACE / Pulse | R: restart");
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(paused?"Resume":"Pause"))paused=!paused;
            if(GUILayout.Button("Restart"))ResetMission();
            GUILayout.EndHorizontal();
            if(paused)GUILayout.Label("PAUSED");
            if(quest.Complete)GUILayout.Label("MISSION COMPLETE — Tap Restart to play again");
            if(!playerHealth.Alive)GUILayout.Label("MISSION FAILED — Tap Restart to retry");
            GUILayout.EndArea();

            // Mobile touch D-pad (bottom-left) and Pulse button (bottom-right)
            float btn=Mathf.Clamp(Screen.height*0.09f,48f,72f);
            float padX=24f,padY=Screen.height-(btn*3f)-24f;
            if(GUI.RepeatButton(new Rect(padX+btn,padY,btn,btn),"▲"))touchMove+=Vector3.forward;
            if(GUI.RepeatButton(new Rect(padX,padY+btn,btn,btn),"◄"))touchMove+=Vector3.left;
            if(GUI.RepeatButton(new Rect(padX+btn*2f,padY+btn,btn,btn),"►"))touchMove+=Vector3.right;
            if(GUI.RepeatButton(new Rect(padX+btn,padY+btn*2f,btn,btn),"▼"))touchMove+=Vector3.back;
            if(GUI.Button(new Rect(Screen.width-btn*1.9f-24f,Screen.height-btn*1.5f-24f,btn*1.9f,btn*1.5f),"PULSE"))touchPulseRequested=true;
        }
        private void OnDestroy(){pool?.Dispose();}
    }
}
