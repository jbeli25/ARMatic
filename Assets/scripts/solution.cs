using UnityEngine;

public class solution : MonoBehaviour

{
    public GameObject sol;  // L'objet 3D à afficher/cacher
    private bool isVisible = false;

    void Start()
    {
        if (sol != null)
            sol.SetActive(false); // Masqué au démarrage
    }

    public void OnMouseDown()
    {
        isVisible = !isVisible;
        if (sol != null)
            sol.SetActive(isVisible);
    }
}

