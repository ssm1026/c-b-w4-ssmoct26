List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


// TODO: Lag tre separate Where-queries.
artifacts.Where(r => r.Risk >= 60).ToList().ForEach(r => Console.WriteLine($"Risk above 60: {r.Name} - Risk: {r.Risk}"));
artifacts.Where(m => m.Origin == "Moon").ToList().ForEach(m => Console.WriteLine($"Artifacts originating from \"Moon\": {m.Name} - Origin: {m.Origin}"));
artifacts.Where(c => c.Name.Contains("e", StringComparison.OrdinalIgnoreCase)).ToList().ForEach(c => Console.WriteLine($"Artifacts containing \"e\":{c.Name} "));