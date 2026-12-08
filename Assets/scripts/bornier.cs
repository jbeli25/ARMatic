using UnityEngine;

public class bornier : MonoBehaviour
{

    public GameObject planeImage4;
    private bool isVisible = false;

    void Start()
    {
        if (planeImage4 != null)
            planeImage4.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;
        if (planeImage4 != null)
            planeImage4.SetActive(isVisible);
    }}