using UnityEngine;

public class OpenDataSheet : MonoBehaviour
{
    public string url = "https://5.imimg.com/data5/SELLER/Default/2023/3/296567809/OT/TM/MI/412838/meanwell-smps-rs-25-24.jpg"; // à remplacer par ton vrai lien plus tard

    void OnMouseDown()
    {
        Application.OpenURL(url);
    }
}
