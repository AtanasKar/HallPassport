var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.HallPassport_Server>("api")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

var frontend = builder.AddViteApp("frontend", "../frontend")
    .WithReference(api)
    .WaitFor(api);

api.PublishWithContainerFiles(frontend, "wwwroot");

builder.Build().Run();
