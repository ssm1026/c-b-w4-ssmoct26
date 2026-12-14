ArtifactArchive archive = new ArtifactArchive();
archive.Add(new Artifact("Echo Stone", "Moon", 73));
archive.Add(new Artifact("Broken Compass", "Earth", 12));
archive.Add(new Artifact("Glass Seed", "Mars", 48));
archive.Add(new Artifact("Signal Cube", "Moon", 91));

// TODO: Kall FindArtifacts med minst tre forskjellige lambdas.

//archive.FindArtifacts(highRisk => highRisk.Risk >= 50).ForEach(Console.WriteLine);
//Console.WriteLine("Origin:");
//string origin = Console.ReadLine();
//archive.FindArtifacts(specificOrigin => specificOrigin.Origin == origin).ForEach(Console.WriteLine);
Console.WriteLine("Search term");
string searchTerm = Console.ReadLine();
archive.FindArtifacts(artifact => artifact.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ForEach(Console.WriteLine);