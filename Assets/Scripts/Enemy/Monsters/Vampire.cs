using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Vampire : Enemy
{
    [SerializeField] private CureScriptableObject emberTonic;

    public override bool HealMonster(string monsterName, PlayerPocket pocket)
    {
        if (pocket.items.Any(i => i && i == emberTonic))
        {
            if (emberTonic.requiredFor == monsterName)
            {
                pocket.RemoveSpecific(emberTonic);
                return true;
            }
        }
        return false;
    }
}
