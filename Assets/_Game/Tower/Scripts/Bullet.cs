using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>적에게 날아가 데미지를 주는 총알.</summary>
[AutoStaticsCleanup]
public partial class Bullet : MonoBehaviour
{
    /// <summary>명중한 위치를 알린다.</summary>
    public static event Action<Vector3> Hit;

    // TODO(팀원 4): 목표로 날아가고, 닿으면 HitTarget을 한 번만 부른다.

    private void HitTarget(IDamageable target, int damage)
    {
        target.TakeDamage(damage);
        Hit?.Invoke(transform.position);
        Destroy(gameObject);
    }
}
