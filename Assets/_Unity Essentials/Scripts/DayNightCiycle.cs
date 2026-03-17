using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day Settings")]
    [Tooltip("Tempo em segundos reais para um dia completo")]
    public float dayDuration = 120f;

    [Tooltip("Rotação inicial do sol")]
    public float startAngle = 0f;

    private float rotationPerSecond;

    void Start()
    {
        rotationPerSecond = 360f / dayDuration;

        Vector3 angles = transform.eulerAngles;
        angles.x = startAngle;
        transform.eulerAngles = angles;
    }

    void Update()
    {
        transform.Rotate(Vector3.right * rotationPerSecond * Time.deltaTime);
    }
}