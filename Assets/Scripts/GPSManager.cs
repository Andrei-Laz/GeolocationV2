using System.Collections;
using UnityEngine;

public class GPSManager : MonoBehaviour
{
    public static GPSManager Instance { get; private set; }

    public float Latitude { get; private set; }
    public float Longitude { get; private set; }
    public bool IsLocationReady { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private IEnumerator Start()
    {
        // 1. Comprobar si el usuario tiene el servicio de ubicación activo
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("El GPS no está habilitado en el dispositivo.");
            yield break;
        }

        // 2. Iniciar el servicio (precisión deseada en metros, distancia de actualización en metros)
        Input.location.Start(5f, 5f);

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait < 1 || Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogError("No se pudo determinar la ubicación.");
            yield break;
        }

        // 3. Ubicación lista
        IsLocationReady = true;
        Latitude = Input.location.lastData.latitude;
        Longitude = Input.location.lastData.longitude;
    }

    private void Update()
    {
        if (IsLocationReady && Input.location.status == LocationServiceStatus.Running)
        {
            Latitude = Input.location.lastData.latitude;
            Longitude = Input.location.lastData.longitude;
        }
    }

    // Fórmula de Haversine para calcular distancia en metros entre dos coordenadas
    public float GetDistanceFrom(float targetLat, float targetLon)
    {
        float R = 6371000f; // Radio terrestre en metros
        float dLat = Mathf.Deg2Rad * (targetLat - Latitude);
        float dLon = Mathf.Deg2Rad * (targetLon - Longitude);

        float a = Mathf.Sin(dLat / 2) * Mathf.Sin(dLat / 2) +
                  Mathf.Cos(Mathf.Deg2Rad * Latitude) * Mathf.Cos(Mathf.Deg2Rad * targetLat) *
                  Mathf.Sin(dLon / 2) * Mathf.Sin(dLon / 2);

        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));
        return R * c;
    }
}
