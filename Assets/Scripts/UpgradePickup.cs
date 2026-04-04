using UnityEngine;
using static CarDamageSystem;

public class UpgradePickup : MonoBehaviour
{
    public UpgradeType upgradeToGive;
    
    [Header("Эффекты")]
    public GameObject collectEffect; // Партиклы при подборе

    void Update()
    {
        // Простое вращение для красоты
        transform.Rotate(Vector3.up * 50f * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Ищем систему урона в родителе (так как коллайдеры могут быть на колесах/корпусе)
        CarDamageSystem damageSystem = other.GetComponentInParent<CarDamageSystem>();

        if (damageSystem != null)
        {
            bool wasInstalled = false;

            wasInstalled = damageSystem.ActivateUpgrade(upgradeToGive);

            if (wasInstalled)
            {
                if (collectEffect != null) 
                    Instantiate(collectEffect, transform.position, Quaternion.identity);
                
                // Здесь можно вызвать SoundManager.Play("Repair");
                Destroy(gameObject);
            }
        }
    }
}