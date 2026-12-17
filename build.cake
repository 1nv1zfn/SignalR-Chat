var solution = "SignalR-Chat.sln";

void Npm(string command)
{
    if (StartProcess("cmd.exe", "/c npm --prefix src/Chat.Client.Web " + command) != 0)
        throw new Exception("Ошибка npm");
}

Task("Clean").Does(() => CleanDirectory("artifacts"));

Task("Restore").Does(() =>
{
    DotNetRestore(solution);
    Npm("install --no-fund --no-audit");
});

Task("Build").IsDependentOn("Clean").IsDependentOn("Restore").Does(() =>
    DotNetBuild(solution, new DotNetBuildSettings { Configuration = "Release", NoRestore = true }));

Task("Web-Clients").Does(() => Npm("run build"));

Task("Default").IsDependentOn("Build").IsDependentOn("Web-Clients");

RunTarget(Argument("target", "Default"));
