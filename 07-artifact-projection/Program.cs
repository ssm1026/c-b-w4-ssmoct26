List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


// TODO: Bruk Select til tre ulike projeksjoner.

artifacts.Select(a => a.Name).ToList().ForEach(n => Console.WriteLine($"Name: {n}"));
artifacts.Select(a => a.Risk).ToList().ForEach(r => Console.WriteLine($"Risk: {r}"));
artifacts.Select(a => $"{a.Name} ({a.Origin})").ToList().ForEach(Console.WriteLine);