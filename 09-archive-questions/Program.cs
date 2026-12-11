List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


// TODO: Bruk Any og Count til å svare på spørsmålene.
bool riskOver90 = artifacts.Any(r => r.Risk >= 90);
if (riskOver90)
{
    Console.WriteLine("1. There are artifacts with risk matching or exceeding 90");
}
else
{
    Console.WriteLine("1. No artifacts with risk matching or exceeding 90");
}


int marsOriginCounter = artifacts.Count(o => o.Origin == "Mars");
if (marsOriginCounter > 0)
{
    Console.WriteLine($"2. There are {marsOriginCounter} artifacts with \"Mars\" origin");    
}
else
{
    {
        Console.WriteLine("2. No artifacts with \"Mars\" origin found");
    }
}


int totalCount = artifacts.Count();
if (totalCount > 0)
{
    Console.WriteLine($"3. There are a total of {totalCount} artifacts");
}
else
{
    Console.WriteLine("3. No artifacts found");
}


int venusOriginCounter = artifacts.Count(o => o.Origin == "Venus");
if (venusOriginCounter > 0)
{
    Console.WriteLine($"4. There are {venusOriginCounter} artifacts with \"Venus\" origin");    
}
else
{
    {
        Console.WriteLine("4. No artifacts with \"Venus\" origin found");
    }
}