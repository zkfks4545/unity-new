using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>모든 타워의 공통 부분. ArrowTower와 CannonTower가 상속한다.</summary>
[AutoStaticsCleanup]
public abstract partial class Tower : MonoBehaviour
{
    /// <summary>발사한 위치를 알린다.</summary>
    public static event Action<Vector3> Fired;

    // TODO(팀원 4): 사거리 안에서 가장 가까운 IDamageable을 찾는다.

    protected void NotifyFired(Vector3 position)
    {
        Fired?.Invoke(position);
    }
}
