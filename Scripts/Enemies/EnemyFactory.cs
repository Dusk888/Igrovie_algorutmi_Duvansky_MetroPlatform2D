using UnityEngine;

public enum EnemyType { Skeleton, Goblin }

public class EnemyFactory : MonoBehaviour
{
    [SerializeField] private Skeleton _skeletonPrefab;
    [SerializeField] private Goblin _goblinPrefab;

    public EnemyBase CreateEnemy(EnemyType type, Vector3 position)
    {
        EnemyBase prefab = type switch
        {
            EnemyType.Skeleton => _skeletonPrefab,
            EnemyType.Goblin => _goblinPrefab,
            _ => null
        };

        return prefab != null ? Instantiate(prefab, position, Quaternion.identity) : null;
    }
}