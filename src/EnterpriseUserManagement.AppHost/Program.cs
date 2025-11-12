var builder = DistributedApplication.CreateBuilder(args);

// Add SQL Server database and Redis cache resources
var sql = builder.AddSqlServer("sql").AddDatabase("sqldb");
var redis = builder.AddRedis("redis");

// Add the backend API project
var apiservice = builder.AddProject<Projects.EnterpriseUserManagement_ApiService>("apiservice")
    .WithReference(sql)
    .WithReference(redis);

// Add the frontend project
builder.AddProject<Projects.EnterpriseUserManagement_Web>("webfrontend")
    .WithReference(apiservice);

builder.Build().Run();
