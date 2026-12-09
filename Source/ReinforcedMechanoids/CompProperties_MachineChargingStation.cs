using System.Collections.Generic;
using RimWorld;
using VEF.Pawns;
using Verse;

namespace ReinforcedMechanoids;

public class CompProperties_MachineChargingStation : CompProperties_PawnDependsOn
{
    public readonly List<string> blackListTurretGuns = new();
    public readonly float hoursToRecharge = 24;
    public readonly bool showSetArea = true;
    public readonly int skillLevel = 5;
    public readonly ThingDef spawnWithWeapon = null;
    public readonly bool turret = false;
    public List<WorkGiverDef> disallowedWorkGivers;
    public bool draftable = false;
    public float extraChargingPower;

    public CompProperties_MachineChargingStation()
    {
        compClass = typeof(CompMachineChargingStation);
    }
}