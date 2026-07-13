using System.Collections;
using UnityEngine;
using UnityEngine.Android;
using TMPro;

/// <summary>
/// Gates AR model placement to a specific GPS location (Queen Square, Bristol).
/// If the user is within `allowedRadiusMeters` of the target coordinates,
/// the models are enabled. Otherwise, a message is shown.
/// </summary>
public class LocationGate : MonoBehaviour
{
    [Header("Target Location (Queen Square, Bristol)")]
    [Tooltip("Latitude of the target point")]
    public double targetLatitude = 51.4510;
    [Tooltip("Longitude of the target point")]
    public double targetLongitude = -2.5940;
    [Tooltip("Radius in metres the user must be within")]
    public float allowedRadiusMeters = 50f;

    [Header("Scene References")]
    [Tooltip("The root GameObject that contains the AR models (or the models themselves). Disabled until user is in range.")]
    public GameObject[] modelsToGate;
    [Tooltip("UI text shown when user is outside the allowed area")]
    public TMP_Text statusText;
    [Tooltip("UI GameObject shown when user is outside the allowed area")]
    public GameObject outOfRangePanel;

    [Header("Debug")]
    [Tooltip("Skip GPS check and always allow placement (for Editor testing)")]
    public bool skipLocationCheckInEditor = true;
    [Tooltip("Update location check every N seconds")]
    public float updateInterval = 5f;

    private bool isInRange = false;
    private bool locationServiceReady = false;

    void Start()
    {
        // Hide models until we confirm location
        SetModelsActive(false);

        if (Application.isEditor && skipLocationCheckInEditor)
        {
            Debug.Log("[LocationGate] Editor mode: skipping GPS check.");
            GrantAccess();
            return;
        }

        StartCoroutine(InitLocationService());
    }

    IEnumerator InitLocationService()
    {
        // Request permission on Android
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            // Wait a moment for user to respond
            yield return new WaitForSeconds(1f);
        }
#endif

        if (!Input.location.isEnabledByUser)
        {
            ShowStatus("Location services are disabled.\nPlease enable GPS to use this experience.");
            yield break;
        }

        ShowStatus("Finding your location...");
        Input.location.Start(5f, 5f);

        // Wait for initialisation (max 20s)
        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait <= 0 || Input.location.status == LocationServiceStatus.Failed)
        {
            ShowStatus("Could not determine your location.\nPlease check GPS signal and try again.");
            yield break;
        }

        locationServiceReady = true;
        StartCoroutine(LocationUpdateLoop());
    }

    IEnumerator LocationUpdateLoop()
    {
        while (locationServiceReady)
        {
            CheckLocation();
            yield return new WaitForSeconds(updateInterval);
        }
    }

    void CheckLocation()
    {
        if (Input.location.status != LocationServiceStatus.Running) return;

        double userLat = Input.location.lastData.latitude;
        double userLon = Input.location.lastData.longitude;

        float distance = HaversineDistance(userLat, userLon, targetLatitude, targetLongitude);

        Debug.Log($"[LocationGate] User at ({userLat:F6}, {userLon:F6}), distance to target: {distance:F1}m");

        if (distance <= allowedRadiusMeters)
        {
            if (!isInRange) GrantAccess();
        }
        else
        {
            if (isInRange) RevokeAccess();
            ShowStatus($"You are {distance:F0}m from Queen Square.\nPlease visit Queen Square, Bristol\nto experience the AR.");
        }
    }

    void GrantAccess()
    {
        isInRange = true;
        SetModelsActive(true);
        if (outOfRangePanel) outOfRangePanel.SetActive(false);
        Debug.Log("[LocationGate] Access granted.");
    }

    void RevokeAccess()
    {
        isInRange = false;
        SetModelsActive(false);
        if (outOfRangePanel) outOfRangePanel.SetActive(true);
    }

    void SetModelsActive(bool active)
    {
        if (modelsToGate == null) return;
        foreach (var go in modelsToGate)
        {
            if (go != null) go.SetActive(active);
        }
    }

    void ShowStatus(string message)
    {
        if (outOfRangePanel) outOfRangePanel.SetActive(true);
        if (statusText) statusText.text = message;
        Debug.Log($"[LocationGate] {message}");
    }

    /// <summary>
    /// Haversine formula: great-circle distance between two lat/lon points in metres.
    /// </summary>
    float HaversineDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000.0; // Earth radius in metres
        double dLat = Deg2Rad(lat2 - lat1);
        double dLon = Deg2Rad(lon2 - lon1);
        double a = System.Math.Sin(dLat / 2) * System.Math.Sin(dLat / 2) +
                   System.Math.Cos(Deg2Rad(lat1)) * System.Math.Cos(Deg2Rad(lat2)) *
                   System.Math.Sin(dLon / 2) * System.Math.Sin(dLon / 2);
        double c = 2 * System.Math.Atan2(System.Math.Sqrt(a), System.Math.Sqrt(1 - a));
        return (float)(R * c);
    }

    double Deg2Rad(double deg) => deg * System.Math.PI / 180.0;

    void OnDestroy()
    {
        if (Input.location.status == LocationServiceStatus.Running)
            Input.location.Stop();
    }
}