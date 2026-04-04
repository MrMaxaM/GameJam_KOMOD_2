using UnityEngine;

public class RepairPickup : MonoBehaviour
{
    public enum RepairType { General, Wheel }
    public RepairType type;
    
    [Header("Эффекты")]
    public GameObject collectEffect; // Партиклы при подборе

    void Update()
    {
        // Простое вращение для красоты
        transform.Rotate(Vector3.up * 50f * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Столкновение с {other.name}");
        // Ищем систему урона в родителе (так как коллайдеры могут быть на колесах/корпусе)
        CarDamageSystem damageSystem = other.GetComponentInParent<CarDamageSystem>();

        if (damageSystem != null)
        {
            Debug.Log($"Машина обнаружена");
            bool wasRepaired = false;

            if (type == RepairType.General)
                wasRepaired = damageSystem.RepairSecondary();
            else
                wasRepaired = damageSystem.RepairWheel();

            if (wasRepaired)
            {
                if (collectEffect != null) 
                    Instantiate(collectEffect, transform.position, Quaternion.identity);
                
                // Здесь можно вызвать SoundManager.Play("Repair");
                Destroy(gameObject);
            }
        }
    }
}