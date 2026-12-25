using NexusGame.Core;
Check("inventory bounds",()=>{var i=new Inventory(2);return i.Add("core",2)&&!i.Add("core",1)&&i.Count==2;});
Check("invalid id",()=>new Inventory(2).Get(null)==0);
Check("inventory removal",()=>{var i=new Inventory(5);i.Add("core",3);return !i.Remove("core",4)&&i.Remove("core",2)&&i.Get("core")==1;});
Check("health clamps",()=>{var h=new Health(10);h.Damage(2);h.Heal(int.MaxValue);return h.Current==10;});
Check("health terminal",()=>{var h=new Health(10);h.Damage(11);h.Heal(10);return !h.Alive&&h.Current==0;});
Check("quest saturates",()=>{var q=new Quest(2);q.Record();q.Record();q.Record();return q.Complete&&q.Progress==2;});
Check("cooldown",()=>{var c=new Cooldown();return c.TryUse(0,.5)&&!c.TryUse(.4,.5)&&c.TryUse(.5,.5);});
Check("invalid cooldown",()=>{var c=new Cooldown();return !c.TryUse(double.MaxValue,double.MaxValue)&&!c.TryUse(double.NaN,1)&&c.TryUse(1,1);});
Check("parallel equivalence",()=>ThreatMath.Score(new[]{10,20,30},new[]{90,20,100},false).SequenceEqual(ThreatMath.Score(new[]{10,20,30},new[]{90,20,100},true)));
Console.WriteLine("All core checks passed.");
static void Check(string name,Func<bool> test){if(!test())throw new InvalidOperationException("FAIL: "+name);Console.WriteLine("PASS: "+name);}
