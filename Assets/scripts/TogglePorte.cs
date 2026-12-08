using UnityEngine;

public class TogglePorte : MonoBehaviour
{
    public GameObject portetot;  // L'objet 3D à afficher/cacher
    private bool isVisible = false;

    void Start()
    {
        if (portetot != null)
            portetot.SetActive(false); // Masqué au démarrage
    }

    public void OnMouseDown()
    {
        isVisible = !isVisible;
        if (portetot != null)
            portetot.SetActive(isVisible);
    }
}
