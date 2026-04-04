using UnityEngine;
using static CarDamageSystem;

public class InstantBonusPickup : MonoBehaviour
{
    public BonusType bonusType;
    public int bonusValue;

    [Header("Эффекты")]
    public GameObject healEffect; // Партиклы (зеленые искры или вспышка)

    void Update()
    {
        // Медленное вращение и легкое покачивание вверх-вниз для заметности
        transform.Rotate(Vector3.up * 60f * Time.deltaTime);
        float y = Mathf.Sin(Time.time * 2f) * 0.2f;
        transform.localPosition += new Vector3(0, y * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        var carHealth = other.GetComponentInParent<CarDamageSystem>();

        if (carHealth != null)
        {
            {
                carHealth.InstantBonus(bonusType, bonusValue);
                Debug.Log($"Моментальный бонус {bonusType} {bonusValue}");

                if (healEffect != null)
                {
                    Instantiate(healEffect, transform.position, Quaternion.identity);
                }

                // Вызываем звук через ваш SoundManager
                // SoundManager.Instance.PlayOneShot("Heal");

                Destroy(gameObject);
            }
        }
    }
}