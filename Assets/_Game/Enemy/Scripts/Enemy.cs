using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>길을 따라 걷고, 데미지를 받으면 죽는 적.</summary>
[AutoStaticsCleanup]
public partial class Enemy : MonoBehaviour, IDamageable
{
    /// <summary>적이 죽은 위치를 알린다.</summary>
    public static event Action<Vector3> Died;

    // TODO(팀원 3): 웨이포인트를 따라 이동하고, 기지에 닿으면 GameManager.LoseLife(1)을 부른다.

    public void TakeDamage(int amount)
    {
        // TODO(팀원 3): 체력을 줄이고, 0이 되면 Die를 한 번만 부른다.
    }

    private void Die()
    {
        // TODO(팀원 3): GameManager.AddGold로 처치 보상을 준다.
        Died?.Invoke(transform.position);
        Destroy(gameObject);
    }
}
