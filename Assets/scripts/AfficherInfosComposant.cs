using UnityEngine;
using UnityEngine.UI;

public class AfficherInfosComposant : MonoBehaviour
{
    public ComponentInfo info;
    public GameObject panneau;
    public Text textInfos;

    private bool visible = false;

    public void ToggleInfos()
    {
        visible = !visible;
        panneau.SetActive(visible);

        if (visible && info != null)
        {
            string alert = "";

            if (info.nom.ToLower().Contains("relais") &&
                info.tempsRestant.ToLower().Contains("1 jour"))
            {
                alert = "\n⚠️ Remplacer le relais immédiatement !";
            }

            textInfos.text = $"🔧 {info.nom}\n" +
                             $"🕒 Durée de vie : {info.dureeVie}\n" +
                             $"🗓️ Remplacée : {info.dateRemplacement}\n" +
                             $"⏳ Temps restant : {info.tempsRestant}" +
                             alert;
        }
    }
}
