/// <summary>
/// Estado da sessão mockada entre telas e a cena VR.
/// </summary>
public static class AppSession
{
    public static string UserDisplayName { get; set; }
    public static string UserEmail { get; set; }
    public static ScenarioDefinition SelectedScenario { get; set; }

    public static void Clear()
    {
        UserDisplayName = null;
        UserEmail = null;
        SelectedScenario = null;
    }
}
