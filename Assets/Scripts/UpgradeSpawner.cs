using UnityEngine;

public class UpgradeSpawner : MonoBehaviour
{
    private GameObject currentVisual;     // То, что сейчас спавнится в мире
    private CarDamageSystem.UpgradePart currentData; // Данные этого улучшения

    void OnEnable()
    {
        // Подписываемся на событие сбора любого апгрейда
        CarDamageSystem.OnUpgradeCollected += CheckAndRefresh;
        
        // Пытаемся заспавнить что-то при появлении сегмента
        SpawnRandomUpgrade();
    }

    void OnDisable()
    {
        CarDamageSystem.OnUpgradeCollected -= CheckAndRefresh;
    }

    void SpawnRandomUpgrade()
    {
        // Очищаем старое, если было
        if (currentVisual != null) Destroy(currentVisual);
        currentData = null;

        if (CarDamageSystem.Instance == null) return;

        // Берем случайное доступное улучшение через твой метод
        var upgrade = CarDamageSystem.Instance.GetRandomAvailableUpgrade();

        if (upgrade != null && upgrade.worldPickupPrefab != null)
        {
            currentData = upgrade;
            currentVisual = Instantiate(upgrade.worldPickupPrefab, transform.position, transform.rotation, transform);
            
            // Навешиваем логику подбора, если её нет на префабе
            var pickup = currentVisual.GetComponent<UpgradePickup>() ?? currentVisual.AddComponent<UpgradePickup>();
            pickup.upgradeToGive = upgrade.type;
        }
    }

    // Вызывается у всех спавнеров в сцене, когда игрок что-то подобрал
    private void CheckAndRefresh(CarDamageSystem.UpgradePart collectedPart)
    {
        // Если кто-то подобрал такой же тип, который предлагаю я — меняю его
        if (currentData != null && currentData.type == collectedPart.type)
        {
            SpawnRandomUpgrade();
        }
    }
}