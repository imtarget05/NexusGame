using NUnit.Framework;
using NexusGame.Core;
using NexusGame.Runtime;
using UnityEngine;

public sealed class GameRulesTests
{
    [Test]public void InventoryRejectsOverflow(){var inv=new Inventory(5);Assert.IsTrue(inv.Add("core",5));Assert.IsFalse(inv.Add("core",1));Assert.AreEqual(5,inv.Count);}
    [Test]public void InventoryRejectsInvalidRemoval(){var inv=new Inventory(5);inv.Add("core",2);Assert.IsFalse(inv.Remove("core",3));Assert.AreEqual(2,inv.Get("core"));}
    [Test]public void InventoryRemovesQuantity(){var inv=new Inventory(5);inv.Add("core",2);Assert.IsTrue(inv.Remove("core",2));Assert.AreEqual(0,inv.Count);}
    [Test]public void HealthClampsDamage(){var h=new Health(10);h.Damage(20);Assert.AreEqual(0,h.Current);Assert.IsFalse(h.Alive);}
    [Test]public void HealthCannotRevive(){var h=new Health(10);h.Damage(10);h.Heal(10);Assert.AreEqual(0,h.Current);}
    [Test]public void HealthCapsHealing(){var h=new Health(10);h.Damage(2);h.Heal(int.MaxValue);Assert.AreEqual(10,h.Current);}
    [Test]public void QuestProgressSaturates(){var q=new Quest(2);q.Record();q.Record();q.Record();Assert.IsTrue(q.Complete);Assert.AreEqual(2,q.Progress);}
    [Test]public void CooldownRejectsEarlyUse(){var c=new Cooldown();Assert.IsTrue(c.TryUse(0,.5));Assert.IsFalse(c.TryUse(.4,.5));Assert.IsTrue(c.TryUse(.5,.5));}
    [Test]public void ParallelEqualsSequential(){var a=new[]{2,4,1};var b=new[]{10,20,30};CollectionAssert.AreEqual(ThreatMath.Score(a,b,false),ThreatMath.Score(a,b,true));}
    [Test]public void ConfigRejectsZeroHealth(){var c=ScriptableObject.CreateInstance<EncounterConfig>();try{c.playerHealth=0;Assert.IsFalse(c.Valid);}finally{Object.DestroyImmediate(c);}}
}
