var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddMongoDB("mongo")
    .WithDataVolume("eshop-aspire-mongo-data")
    .AddDatabase("eshop", "EShop");

builder.AddDotnetProject("api", "../Eshop.WebAPI/Eshop.WebAPI.csproj")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
