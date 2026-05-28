using System.Globalization;
using System.Text;
using UnityEngine;

/// <summary>
/// Interpreta frases de voz (pt-BR) para sair ou abrir uma área MAAS.
/// </summary>
public static class MaasVoiceCommandResolver
{
    public enum CommandKind
    {
        None,
        ExitToScenarioSelect,
        OpenScenario
    }

    public readonly struct Command
    {
        public readonly CommandKind Kind;
        public readonly ScenarioDefinition Scenario;

        public Command(CommandKind kind, ScenarioDefinition scenario = null)
        {
            Kind = kind;
            Scenario = scenario;
        }

        public static Command None => new(CommandKind.None);
    }

    static readonly string[] ExitPhrases =
    {
        "SAIR",
        "VOLTAR",
        "VOLTAR AO MENU",
        "MENU",
        "SAIR DO JOGO",
        "SAIR DA TELA"
    };

    public static Command Resolve(string phrase, ScenarioCatalog catalog, bool allowExitCommand = true)
    {
        if (string.IsNullOrWhiteSpace(phrase))
            return Command.None;

        var normalized = Normalize(phrase);
        if (normalized.Length == 0)
            return Command.None;

        var scenario = MatchScenario(normalized, catalog);
        if (scenario != null)
            return new Command(CommandKind.OpenScenario, scenario);

        if (!allowExitCommand)
            return Command.None;

        if (IsExitPhrase(normalized))
        {
            if (normalized.Contains("CONTA") && normalized.Contains("SAIR"))
                return Command.None;

            return new Command(CommandKind.ExitToScenarioSelect);
        }

        return Command.None;
    }

    static bool IsExitPhrase(string normalized)
    {
        if (ContainsWord(normalized, "SAIR") || ContainsWord(normalized, "SAI"))
            return true;

        foreach (var exit in ExitPhrases)
        {
            if (ContainsWord(normalized, exit))
                return true;
        }

        return false;
    }

    static bool ContainsWord(string normalized, string word)
    {
        if (string.IsNullOrEmpty(word))
            return false;

        if (normalized == word)
            return true;

        if (normalized.StartsWith(word + " "))
            return true;

        if (normalized.EndsWith(" " + word))
            return true;

        return normalized.Contains(" " + word + " ");
    }

    static ScenarioDefinition MatchScenario(string normalized, ScenarioCatalog catalog)
    {
        if (catalog?.scenarios == null)
            return null;

        var best = MatchScenarioInText(normalized, catalog, 0);
        if (best.scenario != null)
            return best.scenario;

        foreach (var token in normalized.Split(' '))
        {
            if (token.Length < 4)
                continue;

            var hit = MatchScenarioInText(token, catalog, 0);
            if (hit.scenario != null)
                return hit.scenario;
        }

        return null;
    }

    static (ScenarioDefinition scenario, int length) MatchScenarioInText(
        string text, ScenarioCatalog catalog, int minLength)
    {
        ScenarioDefinition best = null;
        var bestLen = minLength;

        foreach (var scenario in catalog.scenarios)
        {
            if (scenario == null)
                continue;

            var title = Normalize(scenario.displayName);
            if (title.Length >= 4 && text.Contains(title) && title.Length > bestLen)
            {
                best = scenario;
                bestLen = title.Length;
            }

            if (scenario.scenarioId != null && scenario.scenarioId.StartsWith("maas_"))
            {
                var idTail = Normalize(scenario.scenarioId.Substring(5).Replace('_', ' '));
                if (idTail.Length >= 4 && text.Contains(idTail) && idTail.Length > bestLen)
                {
                    best = scenario;
                    bestLen = idTail.Length;
                }
            }
        }

        foreach (var area in MaasAreaDefinitions.All)
        {
            var title = Normalize(area.Title);
            if (title.Length < 4)
                continue;

            if (!text.Contains(title) || title.Length <= bestLen)
                continue;

            foreach (var scenario in catalog.scenarios)
            {
                if (scenario != null && scenario.scenarioId == area.Id)
                {
                    best = scenario;
                    bestLen = title.Length;
                    break;
                }
            }
        }

        return (best, bestLen);
    }

    public static string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var formD = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var c in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        var noAccent = sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        var words = noAccent.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", words);
    }
}
