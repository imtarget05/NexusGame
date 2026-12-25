using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NexusGame.Core;
using NexusGame.Runtime;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NexusGame.Editor
{
    public sealed class ArenaTools : EditorWindow
    {
        private EncounterConfig config;
        [MenuItem("NexusGame/Encounter Editor")]
        public static void Open()=>GetWindow<ArenaTools>("Nexus Encounter");
        private void OnGUI()
        {
            config=(EncounterConfig)EditorGUILayout.ObjectField("Config",config,typeof(EncounterConfig),false);
            if(config)
            {
                var serialized=new SerializedObject(config);serialized.Update();
                Draw(serialized,"playerHealth","enemyHealth","attackDamage","enemyDamage","questGoal","maxEnemies","attackCooldown","enemySpeed","moveSpeed");
                serialized.ApplyModifiedProperties();
                EditorGUILayout.HelpBox(config.Valid?"Config valid":"Invalid values",config.Valid?MessageType.Info:MessageType.Error);
            }
            if(GUILayout.Button("Generate original arena"))Generate();
            if(GUILayout.Button("Validate assets"))Validate();
            if(GUILayout.Button("Benchmark threat calculation"))Benchmark();
        }
        private static void Draw(SerializedObject obj,params string[] names){foreach(var name in names)EditorGUILayout.PropertyField(obj.FindProperty(name));}
        private const string Folder="Assets/NexusGame/Generated";
        private const string ScenePath=Folder+"/SentinelOutpost.unity";
        [MenuItem("NexusGame/Generate Arena")]
        public static void Generate()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/NexusGame","Generated");
            var cfg=AssetDatabase.LoadAssetAtPath<EncounterConfig>(Folder+"/Encounter.asset");
            if(!cfg){cfg=ScriptableObject.CreateInstance<EncounterConfig>();AssetDatabase.CreateAsset(cfg,Folder+"/Encounter.asset");}
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.name="Outpost platform";ground.transform.localScale=new Vector3(20,0.5f,20);ground.transform.position=new Vector3(0,-0.25f,0);
            var player=GameObject.CreatePrimitive(PrimitiveType.Capsule);player.name="Explorer";player.transform.position=new Vector3(0,1,0);
            var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");
            if(!shader)throw new InvalidOperationException("No compatible lit shader");
            var friendly=MakeMaterial("Explorer",new Color(0.1f,0.65f,0.9f),shader);
            var hostile=MakeMaterial("Sentinel",new Color(0.9f,0.4f,0.12f),shader);
            player.GetComponent<Renderer>().sharedMaterial=friendly;
            var camera=new GameObject("Main Camera");camera.tag="MainCamera";camera.AddComponent<Camera>();camera.transform.position=new Vector3(0,22,-16);camera.transform.LookAt(Vector3.zero);
            var light=new GameObject("Directional Light");var l=light.AddComponent<Light>();l.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(50,-30,0);
            var root=new GameObject("Nexus Arena");var controller=root.AddComponent<ArenaController>();controller.config=cfg;controller.player=player.transform;controller.enemyMaterial=hostile;
            root.AddComponent<LiveConfigClient>();
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new InvalidOperationException("Scene save failed");
            AssetDatabase.SaveAssets();UnityEngine.Debug.Log("Generated "+ScenePath);
        }
        private static Material MakeMaterial(string name,Color color,Shader shader)
        {
            var path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}m.color=color;EditorUtility.SetDirty(m);return m;
        }
        [MenuItem("NexusGame/Validate Assets")]
        public static void Validate()
        {
            var errors=0;
            foreach(var guid in AssetDatabase.FindAssets("t:EncounterConfig",new[]{"Assets/NexusGame"}))
            {
                var path=AssetDatabase.GUIDToAssetPath(guid);var config=AssetDatabase.LoadAssetAtPath<EncounterConfig>(path);
                if(!config||!config.Valid){UnityEngine.Debug.LogError("Invalid encounter: "+path);errors++;}
            }
            foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/NexusGame"}))
            {
                var path=AssetDatabase.GUIDToAssetPath(guid);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if(!prefab){errors++;continue;}
                foreach(var t in prefab.GetComponentsInChildren<Transform>(true))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0){UnityEngine.Debug.LogError("Missing script: "+path+"/"+t.name);errors++;}
            }
            if(!File.Exists(ScenePath)){UnityEngine.Debug.LogWarning("No generated arena; generate before build");}
            if(errors>0)throw new InvalidOperationException("NexusGame validation failed: "+errors);
            UnityEngine.Debug.Log("NexusGame asset validation passed");
        }
        [MenuItem("NexusGame/Benchmark Threat Calculation")]
        public static void Benchmark()
        {
            const int n=100000;
            var a=Enumerable.Range(0,n).Select(i=>i%9000).ToArray();
            var b=Enumerable.Range(0,n).Select(i=>i%100).ToArray();
            ThreatMath.Score(a,b,false);ThreatMath.Score(a,b,true);
            var sw=Stopwatch.StartNew();var sequential=ThreatMath.Score(a,b,false);sw.Stop();var first=sw.Elapsed.TotalMilliseconds;
            sw.Restart();var parallel=ThreatMath.Score(a,b,true);sw.Stop();
            if(!sequential.SequenceEqual(parallel))throw new InvalidOperationException("Benchmark mismatch");
            UnityEngine.Debug.Log($"NexusGame measured locally: n={n}, sequential={first:F3}ms, parallel={sw.Elapsed.TotalMilliseconds:F3}ms. Single run; not a performance claim.");
        }
        public static void BuildLinux()
        {
            Generate();Validate();
            Directory.CreateDirectory("Builds/NexusGame");
            var report=BuildPipeline.BuildPlayer(new[]{ScenePath},"Builds/NexusGame/NexusGame.x86_64",BuildTarget.StandaloneLinux64,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Build failed: "+report.summary.result);
        }
    }
}
