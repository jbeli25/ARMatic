using UnityEngine;

public class datasheetbornier : MonoBehaviour


{
    public string url = "https://drive.google.com/file/d/1e3kg-G3UXjXI4iAO9P5n7BXrPMHJ-jNe/view?usp=sharing"; // à remplacer par ton vrai lien plus tard

    void OnMouseDown()
    {
        Application.OpenURL(url);
    }
}

