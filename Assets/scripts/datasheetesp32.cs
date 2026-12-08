using UnityEngine;

public class datasheetesp32 : MonoBehaviour

{
    public string url = "https://www.espressif.com/sites/default/files/documentation/esp32-wroom-32_datasheet_en.pdf"; // à remplacer par ton vrai lien plus tard

    void OnMouseDown()
    {
        Application.OpenURL(url);
    }
}


