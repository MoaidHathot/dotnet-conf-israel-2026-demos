new
{
    LaunchProfile = Environment.GetEnvironmentVariable("DOTNET_LAUNCH_PROFILE"),
    RingBearer = Environment.GetEnvironmentVariable("RING_BEARER"),
    Destination = Environment.GetEnvironmentVariable("DESTINATION"),
    Arguments = args,
}.Dump();
