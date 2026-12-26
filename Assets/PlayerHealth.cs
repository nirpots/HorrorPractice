using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int Hp { get; private set; }
    public int MaxHp { get; private set; }

    public void TakeDamage(int damage)
    {
        if (IsDead()) return;

        Hp = Mathf.Max(0, Hp - damage);
        Debug.Log($"{name}이(가) {damage}의 데미지를 받았습니다.");
        Debug.Log($"{name}의 남은 HP : {Hp}");
        if (IsDead())
        {
            Debug.Log($"{name}이(가) 사망했습니다.");
        }
    }

    public void Heal(int amount)
    {
        if (IsDead()) return;
        int before = Hp;
        Hp = Mathf.Min(MaxHp, Hp + amount);
        Debug.Log($"{name}이(가) {Hp - before}만큼 회복했습니다.");
        Debug.Log($"{name}의 남은 HP : {Hp}");
    }

    public bool IsDead()
    {
        return Hp <= 0;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Hp = 100;
        MaxHp = Hp;
        Debug.Log($"{name}의 HP : {Hp}");
        TakeDamage(30);
    }

    // Update is called once per frame
    void Update()
    {

    }
}