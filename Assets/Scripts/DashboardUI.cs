using UnityEngine;
using UnityEngine.UI;
using TMPro; // Оставь, если используешь TextMeshPro
using VehicleBehaviour;

public class DashboardUI : MonoBehaviour
{
    [Header("Ссылки")]
    public WheelVehicle vehicle;       // Твоя машина
    
    [Header("Спидометр (Скорость)")]
    public RectTransform speedNeedle;  
    public float maxSpeed = 100f;      
    public float speedStartAngle = 220f;    
    public float speedEndAngle = -40f;      

    [Header("Топливомер (Boost)")]
    public RectTransform fuelNeedle;   
    public float fuelStartAngle = 220f; // Можно сделать симметрично спидометру
    public float fuelEndAngle = -40f;   

    void Update()
    {
        if (vehicle == null) return;

        // 1. Обновляем спидометр
        if (speedNeedle != null)
        {
            float currentSpeed = Mathf.Abs(vehicle.Speed);
            RotateNeedle(speedNeedle, currentSpeed, maxSpeed, speedStartAngle, speedEndAngle);
        }

        // 2. Обновляем топливомер
        if (fuelNeedle != null)
        {
            // Используем текущий Boost и максимально возможный бак из скрипта машины
            RotateNeedle(fuelNeedle, vehicle.Boost, vehicle.MaxBoost, fuelStartAngle, fuelEndAngle);
        }
    }

    // Универсальный метод для любой стрелки
    void RotateNeedle(RectTransform needle, float currentValue, float maxValue, float start, float end)
    {
        // Нормализуем значение от 0 до 1
        float t = Mathf.InverseLerp(0, maxValue, currentValue);

        // Интерполяция угла
        float angle = Mathf.Lerp(start, end, t);

        // Применяем вращение
        needle.eulerAngles = new Vector3(0, 0, angle);
    }
}