using UnityEngine;

public class Boss : MonoBehaviour
{
    public string BossType = "Boss";
    public int damage = 100;

    void Start()
    {
        Debug.Log("Boss:" + BossType);
        Debug.Log("Damage:" + damage);
    }

    void Update()
    {
  
    }
}
