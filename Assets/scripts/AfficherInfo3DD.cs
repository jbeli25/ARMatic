using UnityEngine;

public class AfficherInfo3DD : MonoBehaviour
{
    public GameObject infoTextObject;
    private bool isVisible = false;

    private void Start()
    {
        if (infoTextObject != null)
            infoTextObject.SetActive(false);
    }

    private void OnMouseDown()
    {
        isVisible = !isVisible;

        if (infoTextObject != null)
        {
            infoTextObject.SetActive(isVisible);

            if (isVisible)
            {
                string info = "📋 Informations :\n";
                info += "1. Durée de vie : 5 ans\n";
                info += "2. Remplacée : Janvier 2020\n";

                int anneeRemplacement = 2020;
                int dureeVie = 5;
                int anneeActuelle = System.DateTime.Now.Year;
                int reste = (anneeRemplacement + dureeVie) - anneeActuelle;

                info += $"3. Temps restant : {reste} an(s)";
                infoTextObject.GetComponent<TextMesh>().text = info;
            }
        }
    }
}
