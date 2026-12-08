using UnityEngine;

[CreateAssetMenu(fileName = "ComponentInfo", menuName = "AR/Component Info", order = 1)]
public class ComponentInfo : ScriptableObject
{
    public string nom;
    public string dureeVie;
    public string dateRemplacement;
    public string tempsRestant;
}
