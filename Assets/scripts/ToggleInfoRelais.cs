using UnityEngine;

public class ToggleInfoRelais : MonoBehaviour

{
    public GameObject planeImage;
    private bool isVisible = false;

    void Start()
    {
        if (planeImage != null)
            planeImage.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;
        if (planeImage != null)
            planeImage.SetActive(isVisible);
    }
}
