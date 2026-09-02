using System.Linq;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;

public class Skeleton : Enemy
{
    [SerializeField] private CureScriptableObject frostRemedy;

    public override bool HealMonster(string monsterName, PlayerPocket pocket)
    {
        if (pocket.items.Any(i => i && i == frostRemedy))
        {
            if (frostRemedy.requiredFor == monsterName)
            {
                pocket.RemoveSpecific(frostRemedy);
                return true;
            }
        }
        return false;
    }
}