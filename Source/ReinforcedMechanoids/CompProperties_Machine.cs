using System.Collections.Generic;
using Verse;

namespace ReinforcedMechanoids;

public class CompProperties_Machine : CompProperties
{
    public readonly List<string> blackListTurretGuns = [];
    public readonly float hoursActive = 24;
    public bool canPickupWeapons;
    public bool canUseTurrets;
    public bool violent;

    public CompProperties_Machine()
    {
        compClass = typeof(CompMachine);
    }
}