using UnityEngine;

/// <summary>
/// Onze áreas MAAS (mock) para seleção vertical na app.
/// </summary>
public static class MaasAreaDefinitions
{
    public readonly struct Area
    {
        public readonly string Id;
        public readonly string Code;
        public readonly string Title;
        public readonly string Description;
        public readonly Color Accent;

        public Area(string id, string code, string title, string description, Color accent)
        {
            Id = id;
            Code = code;
            Title = title;
            Description = description;
            Accent = accent;
        }
    }

    public static readonly Area[] All =
    {
        new("maas_espiritual", "01", "Espiritual",
            "Conexão com o divino, propósito de vida e paz interior.",
            new Color(0.62f, 0.48f, 0.95f)),
        new("maas_parentes", "02", "Parentes",
            "Relação direta com pais, irmãos e familiares de origem.",
            new Color(0.95f, 0.55f, 0.32f)),
        new("maas_conjugal", "03", "Conjugal",
            "Relação de cumplicidade, amor e harmonia com o parceiro(a).",
            new Color(0.95f, 0.38f, 0.55f)),
        new("maas_filhos", "04", "Filhos",
            "Qualidade do tempo, educação e conexão com os filhos.",
            new Color(0.98f, 0.82f, 0.35f)),
        new("maas_social", "05", "Social",
            "Vida social, amizades, lazer e momentos de descontração.",
            new Color(0.35f, 0.82f, 0.95f)),
        new("maas_saude", "06", "Saúde",
            "Disposição física, alimentação, sono e cuidados médicos.",
            new Color(0.38f, 0.88f, 0.52f)),
        new("maas_servir", "07", "Servir",
            "Atos de caridade, contribuição com o próximo e generosidade.",
            new Color(0.95f, 0.72f, 0.28f)),
        new("maas_intelectual", "08", "Intelectual",
            "Leituras, estudos, cursos e busca por novos conhecimentos.",
            new Color(0.32f, 0.58f, 0.95f)),
        new("maas_financeiro", "09", "Financeiro",
            "Gestão do dinheiro, investimentos, reservas e independência.",
            new Color(0.28f, 0.78f, 0.55f)),
        new("maas_profissional", "10", "Profissional",
            "Realização na carreira, ambiente de trabalho e metas cumpridas.",
            new Color(0.42f, 0.55f, 0.88f)),
        new("maas_emocional", "11", "Emocional",
            "Autocontrole, autoconhecimento e gestão de sentimentos.",
            new Color(0.95f, 0.45f, 0.42f)),
    };
}
