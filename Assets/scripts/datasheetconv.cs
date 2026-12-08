using UnityEngine;

public class datasheetconv : MonoBehaviour
{
    public string url = "https://www.ti.com/lit/ds/symlink/lm2717.pdf?utm_source=chatgpt.com&ts=1748193865707&ref_url=https%253A%252F%252Fchatgpt.com%252F"; // à remplacer par ton vrai lien plus tard

    void OnMouseDown()
    {
        Application.OpenURL(url);
    }
}
