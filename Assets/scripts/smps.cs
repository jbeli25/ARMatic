using UnityEngine;

public class smps : MonoBehaviour
{
    public GameObject planeImage2;
    private bool isVisible = false;

    void Start()
    {
        if (planeImage2 != null)
            planeImage2.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;
        if (planeImage2 != null)
            planeImage2.SetActive(isVisible);
    }
}

