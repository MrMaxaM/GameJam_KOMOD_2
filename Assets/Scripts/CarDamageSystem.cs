using UnityEngine;
using System.Collections.Generic;
using VehicleBehaviour;
using System.Linq;

public class CarDamageSystem : MonoBehaviour
{
    public static CarDamageSystem Instance;
    private WheelVehicle vehicle;

    [System.Serializable]
    public class DamageablePart
    {
        public string partName;
        public GameObject partOnCar;      // Объект, который висит на машине
        public GameObject physicsPrefab; // Префаб, который вылетит при поломке
    }

    public enum UpgradeType { MaxHealth, EnginePower, BoostForce, BoostDuration }
    public enum BonusType { Health, Fuel }

    [System.Serializable]
    public class UpgradePart : DamageablePart // Наследуемся от базовой детали
    {
        public UpgradeType type;
        public float bonusValue;
        public GameObject worldPickupPrefab;
        [HideInInspector] public bool isActive = false;
    }

    [Header("Настройки здоровья")]
    public float maxHealthPool = 100f;
    public float currentHealth;

    [Header("Тайминги")]
    public float invulnerabilityDuration = 1.0f; // Секунда покоя
    public float nextDamageTime;

    [Header("Списки деталей")]
    public List<DamageablePart> secondaryParts; // Капот, двери, багажник
    public List<DamageablePart> wheelParts;     // Колеса (отлетают последними)

    private List<DamageablePart> brokenSecondaryParts = new List<DamageablePart>();
    private List<DamageablePart> brokenWheelParts = new List<DamageablePart>();

    private List<UpgradePart> brokenUpgradeParts = new List<UpgradePart>();
    public static event System.Action<UpgradePart> OnUpgradeCollected;

    [Header("Эффекты")]
    public GameObject boltPrefab; // Префаб гайки/болта
    public int boltsPerPart = 3;
    public ParticleSystem breakParticle;

    [Header("Улучшения")]
    public List<UpgradePart> potentialUpgrades; // Заполни в инспекторе (изначально скрыты)

    private Rigidbody carRb;

    void Awake()
    {
        Instance = this;

        currentHealth = maxHealthPool;
        carRb = GetComponent<Rigidbody>();
        vehicle = GetComponent<WheelVehicle>();

        // Даем фору при старте сцены
        nextDamageTime = Time.time + invulnerabilityDuration;
    }

    // Метод для получения урона (от пуль или коллизий)
    public void ApplyDamage(float amount)
    {
        // Если мы в фазе неуязвимости — игнорируем любой урон
        if (Time.time < nextDamageTime) return;

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            LoseRandomPart();
            currentHealth = maxHealthPool; // Сброс пула после потери детали

            // Включаем неуязвимость СРАЗУ после потери детали
            nextDamageTime = Time.time + invulnerabilityDuration;
        }
    }

    private void LoseRandomPart()
    {
        if (secondaryParts.Count > 0)
        {
            int index = Random.Range(0, secondaryParts.Count);
            TalkManager.Instance.SayComment($"{secondaryParts[index].partName} отвалилась!");
            DetachPart(secondaryParts[index]);
            secondaryParts.RemoveAt(index);
        }
        else if (wheelParts.Count > 2)
        {
            int index = Random.Range(0, wheelParts.Count);
            TalkManager.Instance.SayComment($"Эй, осторожнее! Как мы без колеса?");
            DetachPart(wheelParts[index]);
            wheelParts.RemoveAt(index);
        }
        if (wheelParts.Count <= 2) 
        {
            GameSessionManager.Instance.TriggerGameOver();
            breakParticle.Play();
            TalkManager.Instance.SayComment($"Ну всё, приехали!");
            Debug.Log("Машине П***А!");
            return; 
        }
    }

    private void DetachPart(DamageablePart part)
    {
        if (part.partOnCar == null) return;

        // 1. Создаем физическую копию
        GameObject debris = Instantiate(part.physicsPrefab, part.partOnCar.transform.position, part.partOnCar.transform.rotation);
        
        // Настройка слоев, чтобы мусор не толкал машину
        // Рекомендую создать слой "Debris" и в Physics Settings отключить коллизию со слоем "Player"
        debris.layer = LayerMask.NameToLayer("Ignore Raycast"); 

        Rigidbody drb = debris.GetComponent<Rigidbody>();
        if (drb != null)
        {
            // Передаем импульс от машины + небольшой подброс
            Vector3 explosionDir = (debris.transform.position - transform.position).normalized;
            drb.linearVelocity = carRb.linearVelocity;
            drb.AddForce((explosionDir + Vector3.up) * 5f, ForceMode.Impulse);
        }

        // 2. Спавним болты
        for (int i = 0; i < boltsPerPart; i++)
        {
            SpawnBolt(part.partOnCar.transform.position);
        }

        if (wheelParts.Contains(part) || brokenWheelParts.Contains(part)) 
        {
            brokenWheelParts.Add(part);
        }
        else if (part is UpgradePart upgrade)
        {
            RemoveUpgradeBonus(upgrade.type, upgrade.bonusValue);
            upgrade.isActive = false;
            brokenUpgradeParts.Add(upgrade);
        } 
        else 
        {
            // Только обычные декоративные детали попадают сюда
            brokenSecondaryParts.Add(part);
        }

        // 3. Отключаем оригинал и удаляем мусор через 5 секунд
        part.partOnCar.SetActive(false);

        Destroy(debris, 5f);
    }

    private void SpawnBolt(Vector3 position)
    {
        if (boltPrefab == null) return;
        GameObject bolt = Instantiate(boltPrefab, position, Random.rotation);
        Rigidbody brb = bolt.GetComponent<Rigidbody>();
        if (brb)
        {
            brb.AddForce(Random.onUnitSphere * 3f, ForceMode.Impulse);
        }
        Destroy(bolt, 3f);
    }

    // Обработка столкновений
    private void OnCollisionEnter(Collision collision)
    {
        // Игнорируем столкновения с полом по тегу или слою
        if (collision.collider.tag == "Road") return;

        // Рассчитываем урон от относительной скорости
        float collisionSpeed = collision.relativeVelocity.magnitude;
        
        if (collisionSpeed > 8f) // Порог, чтобы не ломаться при парковке
        {
            SoundManager.Instance.PlaySFX(SoundManager.Instance.crashSound);
            float damage = Mathf.Min(collisionSpeed * 2f, maxHealthPool);
            ApplyDamage(damage);
        }
    }

    // МЕТОДЫ ДЛЯ РЕМОНТА
    public bool RepairSecondary()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.repairSound);
        if (brokenSecondaryParts.Count == 0) return false;

        int index = Random.Range(0, brokenSecondaryParts.Count);
        DamageablePart part = brokenSecondaryParts[index];

        part.partOnCar.SetActive(true);
        secondaryParts.Add(part); // Возвращаем в список тех, что могут снова отвалиться
        brokenSecondaryParts.RemoveAt(index);
        
        TalkManager.Instance.SayComment($"О, {part.partName}!");
        Debug.Log($"Отремонтировано: {part.partName}");
        return true;
    }

    public bool RepairWheel()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.repairSound);
        if (brokenWheelParts.Count == 0) return false;

        int index = Random.Range(0, brokenWheelParts.Count);
        DamageablePart part = brokenWheelParts[index];

        part.partOnCar.SetActive(true);
        wheelParts.Add(part);
        brokenWheelParts.RemoveAt(index);

        TalkManager.Instance.SayComment("Фух, теперь мы с колесом!");
        Debug.Log("Колесо заменено!");
        return true;
    }

    // Метод активации (вызывается при подборе бонуса)
    public bool ActivateUpgrade(UpgradeType type)
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.repairSound);
        // Ищем первое неактивное улучшение этого типа
        UpgradePart upgrade = potentialUpgrades.Find(u => u.type == type && !u.isActive);

        if (upgrade != null)
        {
            upgrade.isActive = true;
            upgrade.partOnCar.SetActive(true);
            
            // Добавляем в общий список деталей, чтобы оно могло отвалиться!
            secondaryParts.Add(upgrade); 
            OnUpgradeCollected?.Invoke(upgrade);
            
            ApplyUpgradeBonus(upgrade.type, upgrade.bonusValue);
            Debug.Log($"Активировано улучшение: {upgrade.partName}");

            return true;
        }

        return false;
    }

    // Применяем бонусы к контроллеру машины
    private void ApplyUpgradeBonus(UpgradeType type, float value)
    {
        switch (type)
        {
            case UpgradeType.MaxHealth:
                maxHealthPool += value;
                currentHealth += value; // Сразу лечим на это значение
                TalkManager.Instance.SayComment($"Супер, немного прочности не помешает");
                break;
            case UpgradeType.EnginePower:
                vehicle.motorBonus += value;
                TalkManager.Instance.SayComment($"Теперь это корыто полетит как птица!");
                break;
            case UpgradeType.BoostDuration:
                vehicle.MaxBoost += value;
                vehicle.Boost += value;
                TalkManager.Instance.SayComment($"Бак побольше - супер!");
                break;
            case UpgradeType.BoostForce:
                vehicle.BoostForce += value;
                TalkManager.Instance.SayComment($"Ого, похоже на ракетный двигатель!");
                break;
        }
    }

        private void RemoveUpgradeBonus(UpgradeType type, float value)
    {
        switch (type)
        {
            case UpgradeType.MaxHealth:
                maxHealthPool -= value;
                currentHealth -= value; 
                TalkManager.Instance.SayComment($"Чёрт, теперь она развалится ещё быстрее!");
                break;
            case UpgradeType.EnginePower:
                vehicle.motorBonus -= value;
                TalkManager.Instance.SayComment($"Ну вот, теперь будем как черепахи...");
                break;
            case UpgradeType.BoostDuration:
                vehicle.MaxBoost -= value;
                vehicle.Boost -= value;
                TalkManager.Instance.SayComment($"Эй, большой бак отвалился!");
                break;
            case UpgradeType.BoostForce:
                vehicle.BoostForce -= value;
                TalkManager.Instance.SayComment($"Блин, тот сперускоритель отлетел!");
                break;
        }
    }

    // Моментальный бонус
    public void InstantBonus(BonusType type, float value)
    {
        switch (type)
        {
            case BonusType.Health:
                currentHealth = maxHealthPool; // Сразу лечим на это значение
                break;
            case BonusType.Fuel:
                vehicle.Boost = vehicle.MaxBoost;
                break;
        }
    }

    public UpgradePart GetRandomAvailableUpgrade()
    {
        // Теперь мы смотрим только на флаг активности, это надежнее
        var available = potentialUpgrades.Where(u => !u.isActive).ToList();

        if (available.Count == 0) return null; // Всё уже собрано
        
        return available[Random.Range(0, available.Count)];
    }
}