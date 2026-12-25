using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NexusGame.Core
{
    public sealed class Inventory
    {
        private readonly Dictionary<string,int> items = new Dictionary<string,int>(StringComparer.Ordinal);
        public int Capacity { get; }
        public int Count => items.Values.Sum();
        public Inventory(int capacity) { if(capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity)); Capacity=capacity; }
        public int Get(string id) => !string.IsNullOrWhiteSpace(id) && items.TryGetValue(id,out var n) ? n : 0;
        public bool Add(string id,int quantity)
        {
            if(string.IsNullOrWhiteSpace(id)||quantity<=0||quantity>Capacity-Count) return false;
            items[id]=Get(id)+quantity; return true;
        }
        public bool Remove(string id,int quantity)
        {
            if(string.IsNullOrWhiteSpace(id)||quantity<=0||Get(id)<quantity) return false;
            var remaining=Get(id)-quantity;
            if(remaining==0) items.Remove(id); else items[id]=remaining;
            return true;
        }
    }
    public sealed class Health
    {
        public int Maximum { get; }
        public int Current { get; private set; }
        public bool Alive => Current>0;
        public Health(int maximum) { if(maximum<=0) throw new ArgumentOutOfRangeException(nameof(maximum)); Maximum=maximum; Current=maximum; }
        public void Damage(int value) { if(value<0) throw new ArgumentOutOfRangeException(nameof(value)); Current=Math.Max(0,Current-value); }
        public void Heal(int value) { if(value<0) throw new ArgumentOutOfRangeException(nameof(value)); if(Alive) Current=(int)Math.Min(Maximum,(long)Current+value); }
    }
    public sealed class Quest
    {
        public int Goal { get; }
        public int Progress { get; private set; }
        public bool Complete => Progress>=Goal;
        public Quest(int goal) { if(goal<=0)throw new ArgumentOutOfRangeException(nameof(goal)); Goal=goal; }
        public void Record() { if(!Complete) Progress++; }
    }
    public sealed class Cooldown
    {
        private double next;
        public bool TryUse(double now,double duration)
        { if(double.IsNaN(now)||double.IsInfinity(now)||double.IsNaN(duration)||double.IsInfinity(duration)||now<0||duration<0||now<next) return false; var candidate=now+duration; if(double.IsInfinity(candidate)) return false; next=candidate; return true; }
    }
    public static class ThreatMath
    {
        // Pure numeric work: safe outside main thread; never access Unity objects here.
        public static int[] Score(int[] distanceSquared,int[] health,bool parallel)
        {
            if(distanceSquared==null||health==null||distanceSquared.Length!=health.Length)throw new ArgumentException("Mismatched arrays");
            var result=new int[health.Length];
            Action<int> compute=i=>result[i]=(int)Math.Max(0,Math.Min(int.MaxValue,10000L-Math.Max(0,distanceSquared[i])+Math.Max(0,health[i])));
            if(parallel) Parallel.For(0,result.Length,compute);
            else for(int i=0;i<result.Length;i++)compute(i);
            return result;
        }
    }
}
