using HarmonyLib;
using UnityEngine;

namespace NoMapAirbases.Repairs;

internal static class RepairTracker
{
    private sealed record State(float LowestHp)
    {
        public int Ticks { get; set; }

        public float LastTick { get; set; }

        public Queue<float> Recent { get; } = new();
    }
    
    private const float TickInterval = 5f;
    private const float TickSlack = 1f;

    private const float RateWindow = 3f * TickInterval;

    private static readonly AccessTools.FieldRef<Building, float> RepairTimeRef =
        AccessTools.FieldRefAccess<Building, float>("repairTime");

    private static readonly Dictionary<Building, State> States = new();

    public static IEnumerable<Building> Ticking =>
        States.Where(pair => Time.time - pair.Value.LastTick <= TickInterval + TickSlack).Select(pair => pair.Key);

    public static void OnTick(Building building)
    {
        if (!States.TryGetValue(building, out var state))
        {
            RemoveDestroyed();
            state = new State(building.partLookup.Min(p => p.hitPoints));
            States.Add(building, state);
        }

        state.Ticks++;
        state.LastTick = Time.time;
        state.Recent.Enqueue(Time.time);
        while (Time.time - state.Recent.Peek() > RateWindow)
        {
            state.Recent.Dequeue();
        }
    }

    public static void OnRepaired(Building building)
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
        var span = state.LastTick - state.Recent.Peek();
        var cevs = state.Recent.Count < 2
            ? 1
            : Mathf.Max(1, Mathf.RoundToInt((state.Recent.Count - 1) * TickInterval / span));
        var secondsLeft = Mathf.Max(needed - state.Ticks, 0) * TickInterval / cevs - (Time.time - state.LastTick);

        return (
            Mathf.Clamp01(state.Ticks / (float)needed),
            Mathf.CeilToInt(Mathf.Max(secondsLeft, 0f)));
    }

    private static void RemoveDestroyed()
    {
        foreach (var building in States.Keys.Where(b => b == null).ToList())
        {
            States.Remove(building);
        }
    }
}
