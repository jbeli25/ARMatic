using UnityEngine;

public class ToggleESP32Image : MonoBehaviour
{
    public GameObject imageESP32; // L’image à afficher/cacher
    public GameObject planeImage;
    private bool isVisible = false;

    void Start()
    {
        // L'image est cachée au démarrage
        if (imageESP32 != null)
            imageESP32.SetActive(false);
        if (planeImage != null)
            planeImage.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;
        imageESP32.SetActive(isVisible);
        if (planeImage != null)
            planeImage.SetActive(isVisible);
    }
}
