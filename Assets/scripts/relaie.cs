using UnityEngine;

public class relaie : MonoBehaviour
{
    public GameObject planeImage1;
    private bool isVisible = false;

    void Start()
    {
        if (planeImage1 != null)
            planeImage1.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;
        if (planeImage1 != null)
            planeImage1.SetActive(isVisible);
    }
}
