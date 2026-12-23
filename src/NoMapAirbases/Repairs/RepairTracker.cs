using HarmonyLib;
using UnityEngine;

namespace NoMapAirbases.Repairs;

internal static class RepairTracker
{
    private sealed record State
    {
        public required float LowestHp { get; init; }

        public int Ticks { get; set; }
        public float LastTick { get; set; }

        public List<Tick> Recent { get; } = [];
    }

    private sealed record Tick(float Time, int Cevs);

    private const float TickInterval = 5f;
    private const float TickSlack = 1f;
    private const float CycleWindow = TickInterval - 0.1f;
    private const float HistoryWindow = 3f * TickInterval;

    private static readonly AccessTools.FieldRef<Building, float> RepairTimeRef =
        AccessTools.FieldRefAccess<Building, float>("repairTime");

    private static readonly Dictionary<Building, State> States = new();

    public static IEnumerable<Building> Ticking => States.Keys.Where(b => b != null && IsTicking(b));

    public static bool IsRepairable(Building building)
    {
        return RepairTimeRef(building) < 999999f;
    }

    public static bool IsTicking(Building building)
    {
        return States.TryGetValue(building, out var state) && Time.time - state.LastTick <= TickInterval + TickSlack;
    }

    public static void OnTick(Building building)
    {
        if (!States.TryGetValue(building, out var state))
        {
            RemoveDestroyed();

            state = new State
            {
                LowestHp = LowestHp(building)
            };
            States.Add(building, state);
        }

        var now = Time.time;
        state.Ticks++;
        state.LastTick = now;
        state.Recent.RemoveAll(tick => now - tick.Time > HistoryWindow);
        state.Recent.Add(new Tick(now, 1 + state.Recent.Count(tick => now - tick.Time < CycleWindow)));
    }

    public static void Forget(Building building)
    {
        States.Remove(building);
    }

    public static (float Progress, int SecondsLeft) GetProgress(Building building, float repairRate)
    {
        var state = States[building];
        var perTick = repairRate / RepairTimeRef(building);
        var needed = state.LowestHp < 0f
            ? 1 + Mathf.CeilToInt((100f - Mathf.Max(state.LowestHp + perTick, 0f)) / perTick)
            : Mathf.CeilToInt((100f - state.LowestHp) / perTick);
        var remaining = Mathf.Max(needed - state.Ticks, 0);

        return (
            Mathf.Clamp01(state.Ticks / (float)needed),
            remaining == 0 ? 0 : Mathf.CeilToInt(Mathf.Max(FinishTime(state, remaining) - Time.time, 0f)));
    }

    private static float FinishTime(State state, int remaining)
    {
        var cevs = state.Recent
            .Where(tick => Time.time - tick.Time <= TickInterval + TickSlack)
            .Select(tick => tick.Cevs)
            .DefaultIfEmpty(1)
            .Max();
        var phase = state.Recent[state.Recent.Count - cevs + (remaining - 1) % cevs].Time;

        return phase + TickInterval * ((remaining - 1) / cevs + 1);
    }

    private static float LowestHp(Building building)
    {
        var lowest = building.partLookup.Min(p => p.hitPoints);
        return lowest > 0f ? float.NegativeInfinity : lowest;
    }

    private static void RemoveDestroyed()
    {
        foreach (var building in States.Keys.Where(b => b == null).ToList())
        {
            States.Remove(building);
        }
    }
}