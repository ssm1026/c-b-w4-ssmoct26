DroneVault vault = new DroneVault();
vault.Add(new Drone("Delta"));
vault.Add(new Drone("Echo"));

List<Drone> copy = vault.GetDrones();

copy.RemoveAt(copy.Count - 1);

copy[0].Name = "Alpha";

// TODO: Eksperimenter med RemoveAt og deretter endring av Name.

Console.WriteLine($"Vault count: {vault.Count}");
vault.PrintAll();
