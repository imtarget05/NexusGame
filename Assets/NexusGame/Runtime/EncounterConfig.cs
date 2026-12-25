using UnityEngine;

namespace NexusGame.Runtime
{
    [CreateAssetMenu(menuName="NexusGame/Encounter Config")]
    public sealed class EncounterConfig : ScriptableObject
    {
        [Min(1)] public int playerHealth=100;
        [Min(1)] public int enemyHealth=30;
        [Min(1)] public int attackDamage=15;
        [Min(1)] public int enemyDamage=5;
        [Min(1)] public int questGoal=5;
        [Min(1)] public int maxEnemies=8;
        [Min(0.1f)] public float attackCooldown=0.5f;
        [Min(0.1f)] public float enemySpeed=2f;
        [Min(0.1f)] public float moveSpeed=5f;
        private static bool Positive(float value)=>value>0&&!float.IsInfinity(value);
        public bool Valid=>playerHealth>0&&enemyHealth>0&&attackDamage>0&&enemyDamage>0&&questGoal>0&&maxEnemies>0&&Positive(attackCooldown)&&Positive(enemySpeed)&&Positive(moveSpeed);
    }
}
