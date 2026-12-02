using System.Collections;
using UnityEngine;
using TMPro; // Obligatorio para TextMeshPro
#if UNITY_ANDROID
using UnityEngine.Android; // Obligatorio para permisos en runtime de Android
#endif

public class GPSUIDisplay : MonoBehaviour
{
    [Header("Referencia UI")]
    [SerializeField] private TMP_Text textoGPS; // Arrastra aquí tu TextMeshPro

    private float latitud;
    private float longitud;
    private float precision;

    private IEnumerator Start()
    {
        textoGPS.text = "Comprobando permisos de ubicación...";

        #if UNITY_ANDROID
        // 1. Solicitar permisos en tiempo de ejecución para Android
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            yield return new WaitForSeconds(1.5f);
        }

        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            textoGPS.text = "<color=red>Error:</color> Permiso de GPS denegado por el usuario.";
            yield break;
        }
        #endif

        // 2. Comprobar si el GPS del dispositivo está encendido
        if (!Input.location.isEnabledByUser)
        {
            textoGPS.text = "<color=yellow>Aviso:</color> El GPS está desactivado en el móvil.";
            yield break;
        }

        textoGPS.text = "Iniciando servicio GPS...";
        // Iniciar el servicio: precisión deseada (metros), intervalo de actualización (metros)
        Input.location.Start(1f, 1f);

        // 3. Esperar a que inicialice (máximo 20 segundos)
        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1f);
            maxWait--;
        }

        if (maxWait < 1 || Input.location.status == LocationServiceStatus.Failed)
        {
            textoGPS.text = "<color=red>Error:</color> No se pudo conectar al satélite/antena.";
            yield break;
        }

        textoGPS.text = "GPS conectado. Recibiendo datos...";
    }

    private void Update()
    {
        // 4. Actualizar el TextMeshPro cuando el servicio esté activo
        if (Input.location.status == LocationServiceStatus.Running)
        {
            latitud = Input.location.lastData.latitude;
            longitud = Input.location.lastData.longitude;
            precision = Input.location.lastData.horizontalAccuracy;

            // Formatear las variables dentro de la cadena del TextMeshPro
            textoGPS.text = $"<b>DATOS GPS</b>\n" +
                            $"Latitud: {latitud:F6}º\n" +
                            $"Longitud: {longitud:F6}º\n" +
                            $"Precisión: ±{precision:F1} m";
        }
    }

    private void OnDisable()
    {
        // Detener el sensor al salir de la pantalla para no drenar la batería
        Input.location.Stop();
    }
}