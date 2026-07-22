using UnityEngine;

[CreateAssetMenu(fileName = "NewCure", menuName = "Items/Cure")]
public class CureScriptableObject : ItemScriptableObject
{
    public string requiredFor;
}
