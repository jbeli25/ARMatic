using UnityEngine;
using Vuforia;

public class AlerteOnDetection : MonoBehaviour
{
    public GameObject alerteTexte; // L’objet à activer (texte, panneau, etc.)

    void Start()
    {
        if (alerteTexte != null)
            alerteTexte.SetActive(false); // caché au début

        var observer = GetComponent<ObserverBehaviour>();
        if (observer)
        {
            observer.OnTargetStatusChanged += OnStatusChanged;
        }
    }

    private void OnStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (alerteTexte == null) return;

        // Si la target est détectée et suivie
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            alerteTexte.SetActive(true);
        }
        else
        {
            alerteTexte.SetActive(false);
        }
    }
}
