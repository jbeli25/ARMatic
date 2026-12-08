using UnityEngine;

public class cnvv : MonoBehaviour
{

    public GameObject planeImage3;
    private bool isVisible = false;

    void Start()
    {
        if (planeImage3 != null)
            planeImage3.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;
        if (planeImage3 != null)
            planeImage3.SetActive(isVisible);
    }}