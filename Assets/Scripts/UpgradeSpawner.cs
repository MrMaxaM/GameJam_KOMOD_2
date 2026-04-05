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

    void Update()
    {
        // Если визуального объекта нет, а система уже готова — пробуем заспавнить еще раз
        if (currentVisual == null && CarDamageSystem.Instance != null)
        {
            SpawnRandomUpgrade();
        }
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
        // Если собранный апгрейд — это ТОТ САМЫЙ, который мы заспавнили здесь
        if (currentData != null && currentData == collectedPart)
        {
            // Очищаем ссылку и выключаем этот спавнер, чтобы он больше ничего не создавал
            currentData = null;
            if (currentVisual != null) Destroy(currentVisual);
            
            this.enabled = false; // Выключаем скрипт на этом объекте
            return;
        }

        // В остальных случаях (если подобрали в другом месте), 
        // пробуем обновить предложенный апгрейд на что-то другое
        SpawnRandomUpgrade();
    }
}