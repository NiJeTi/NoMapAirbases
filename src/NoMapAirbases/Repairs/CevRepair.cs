using Cysharp.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace NoMapAirbases.Repairs;

internal static class CevRepair
{
    private const float LinkTolerance = 2f;

    private static readonly AccessTools.FieldRef<Repairer, float> RepairRateRef =
        AccessTools.FieldRefAccess<Repairer, float>("repairRate");

    private static readonly AccessTools.FieldRef<Repairer, float> RadiusRef =
        AccessTools.FieldRefAccess<Repairer, float>("radius");

    public static bool IsCev(Unit unit)
    {
        return unit is GroundVehicle && unit.GetComponentInChildren<Repairer>() != null;
    }

    public static bool IsOwnCev(Unit unit)
    {
        return GameManager.IsLocalHQ(unit.NetworkHQ) && IsCev(unit);
    }

    public static void RequestOrder(Unit cev)
    {
        var unitCommand = ((GroundVehicle)cev).UnitCommand;
        if (!unitCommand.IsServer)
        {
            unitCommand.CmdTryGetCommand().Forget();
        }
    }

    public static bool TryGetTarget(Unit cev, out Building building, out float repairRate)
    {
        building = null!;
        repairRate = 0f;

        var repairer = cev.GetComponentInChildren<Repairer>();
        var command = ((GroundVehicle)cev).UnitCommand.GetCommandCached();
        if (command.player != null)
        {
            return false;
        }

        var position = cev.GlobalPosition();
        var radius = RadiusRef(repairer);
        foreach (var candidate in RepairTracker.Ticking)
        {
            var offset = command.position - candidate.RepairPosition;
            offset.y = 0f;

            if (!(Mathf.Abs(offset.magnitude - 2f * candidate.maxRadius) <= LinkTolerance))
            {
                continue;
            }

            if (!FastMath.InRange(candidate.RepairPosition, position, radius))
            {
                continue;
            }

            building = candidate;
            repairRate = RepairRateRef(repairer);

            return true;
        }

        return false;
    }
}
