using NoMapAirbases.Repairs;
using NoMapAirbases.Visuals.Crosses;

namespace NoMapAirbases.Visuals.Lines;

internal static class RepairLines
{
    private const float Thickness = 2f;

    private const float Alpha = 0.6f;

    private static readonly List<Line> Pool = [];

    public static void Draw(DynamicMap map)
    {
        Pool.RemoveAll(line => !line.Alive);

        var thickness = Thickness / map.mapImage.transform.localScale.x;
        var used = 0;

        var links = Plugin.Settings.ShowCevs.Value ? RepairLinks.Links : [];
        foreach (var link in links)
        {
            if (link.Cev == null || !CrossMarkers.IsCross(link.Building) || !map.TryGetIcon(link.Building, out var target))
            {
                continue;
            }

            if (used == Pool.Count)
            {
                var instance = UnityEngine.Object.Instantiate(map.mapWaypointVector, map.iconLayer.transform);
                instance.transform.SetAsFirstSibling();
                Pool.Add(new Line(instance));
            }

            var color = link.Cev.iconImage.color;
            color.a *= Alpha;

            Pool[used++].Draw(link.Cev.transform.localPosition, target.transform.localPosition, color, thickness);
        }

        for (var i = used; i < Pool.Count; i++)
        {
            Pool[i].Hide();
        }
    }
}
