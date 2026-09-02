using System.Linq;
using UnityEngine;

public class BlueSkeleton : Enemy
{
    [SerializeField] private CureScriptableObject arcaneElixir;

    public override bool HealMonster(string monsterName, PlayerPocket pocket)
    {
        if (pocket.items.Any(i => i && i == arcaneElixir))
        {
            if (arcaneElixir.requiredFor == monsterName)
            {
                pocket.RemoveSpecific(arcaneElixir);
                return true;
            }
        }
        return false;
    }
}
