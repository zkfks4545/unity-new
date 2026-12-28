/// <summary>약속 ②: 데미지를 받을 수 있는 대상. Enemy와 시험용 가짜 적이 함께 구현한다.</summary>
public interface IDamageable
{
    void TakeDamage(int amount);
}
