var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.AngApp_Server>("angapp-server");

builder.AddJavaScriptApp(
        "angapp-client",
        "../angapp.client")
    .WithRunScript("start")
    .WithHttpsEndpoint(env: "DEV_SERVER_PORT")
    .WithReference(api)
    .WaitFor(api);

//builder.AddJavaScriptApp(
//        "angapp-client",
//        "../angapp.client",
//        "start")
//    .WithNpm()
//    .WithHttpEndpoint(env: "DEV_SERVER_PORT")
//    .WithReference(api)
//    .WaitFor(api);

builder.Build().Run();
