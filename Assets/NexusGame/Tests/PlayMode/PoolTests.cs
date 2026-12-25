using System.Collections;
using NexusGame.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class PoolTests
{
    [UnityTest]public IEnumerator PoolReusesAndEnforcesCapacity()
    {
        var root=new GameObject("Pool test");
        using(var p=new EnemyPool(root.transform,1,null))
        {
            var first=p.Acquire(Vector3.zero);Assert.IsNotNull(first);
            Assert.IsNull(p.Acquire(Vector3.one));Assert.IsTrue(p.Release(first));Assert.IsFalse(p.Release(first));
            var second=p.Acquire(Vector3.one);Assert.AreSame(first,second);Assert.AreEqual(1,p.CreatedCount);Assert.AreEqual(Vector3.one,second.transform.position);
        }
        Object.Destroy(root);yield return null;
    }
}
