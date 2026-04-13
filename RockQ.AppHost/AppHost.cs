var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.RockQ>("rockq");

builder.Build().Run();
