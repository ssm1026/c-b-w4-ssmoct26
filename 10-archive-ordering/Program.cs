List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


// TODO: Where -> OrderBy -> Select.
// TODO: Lag også en egen OrderBy på Risk.
var lines = artifacts
    .Where(r => r.Risk >= 30)
    .OrderBy(n => n.Name)
    .Select(p => $"Name: {p.Name}, Risk: {p.Risk}, Origin: {p.Origin}")
    .ToList();

     File.WriteAllLines("artifacts.txt", lines);
     string line = File.ReadAllText("artifacts.txt");

Console.WriteLine(line);

var sortedResults = lines
    .OrderBy(line => int.Parse(
        line.Split("Risk: ")[1].Split(',')[0]))
    .ToList();

Console.WriteLine(string.Join(Environment.NewLine, sortedResults));
