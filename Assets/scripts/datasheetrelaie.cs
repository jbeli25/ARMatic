using UnityEngine;

public class datasheetrelaie : MonoBehaviour

{
    public string url = "https://mm.digikey.com/Volume0/opasdata/d220001/medias/docus/5773/TS0011%20DATASHEET.pdf?utm_source=chatgpt.com"; // à remplacer par ton vrai lien plus tard

    void OnMouseDown()
    {
        Application.OpenURL(url);
    }
}

