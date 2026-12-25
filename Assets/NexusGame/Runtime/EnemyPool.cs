using System;
using System.Collections.Generic;
using UnityEngine;

namespace NexusGame.Runtime
{
    public sealed class EnemyPool : IDisposable
    {
        private readonly Queue<GameObject> available=new Queue<GameObject>();
        private readonly HashSet<GameObject> leased=new HashSet<GameObject>();
        private readonly Transform root;
        private readonly int capacity;
        private readonly Material material;
        private int created;
        public int ActiveCount=>leased.Count;
        public int CreatedCount=>created;
        public EnemyPool(Transform root,int capacity,Material material)
        { this.root=root?root:throw new ArgumentNullException(nameof(root)); this.capacity=capacity>0?capacity:throw new ArgumentOutOfRangeException(nameof(capacity)); this.material=material; }
        public GameObject Acquire(Vector3 position)
        {
            if(leased.Count>=capacity)return null;
            GameObject obj;
            if(available.Count>0)obj=available.Dequeue();
            else { obj=GameObject.CreatePrimitive(PrimitiveType.Capsule); obj.name="Sentinel"; obj.transform.SetParent(root); if(material)obj.GetComponent<Renderer>().sharedMaterial=material; created++; }
            obj.transform.position=position; obj.SetActive(true); leased.Add(obj); return obj;
        }
        public bool Release(GameObject obj)
        { if(!obj||!leased.Remove(obj))return false; obj.SetActive(false); available.Enqueue(obj); return true; }
        public void Dispose()
        { foreach(var obj in leased)if(obj)UnityEngine.Object.Destroy(obj); foreach(var obj in available)if(obj)UnityEngine.Object.Destroy(obj); leased.Clear(); available.Clear(); }
    }
}
