using OmidBank.Acl.ObjectStore.Endpoints.Host.Entry;

var builder = WebApplication.CreateBuilder(args);
ApiHostRunner.ConfigureServices(builder);
var app = builder.Build();
ApiHostRunner.ConfigurePipeline(app);
app.Run();

public partial class Program;
