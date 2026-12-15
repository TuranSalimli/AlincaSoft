namespace AlincaSoftApi.DTOs;

// Public payloads: one language, shaped exactly like the data the landing page renders.
public record SiteServiceDTO(string Id, string No, string Icon, string Tag, string Title, string Text, List<string> Points);

public record SiteProductDTO(string Id, string Kind, string Name, string Tag, string Status, string Accent, string Text, List<string> Features);

public record SitePartnerDTO(string Name, string Logo, string? Website, string Alt);

public record SiteStatDTO(int Value, string Suffix, string Label);

public record SiteAboutDTO(List<string> Text, List<SiteStatDTO> Stats);

public record SiteTitledTextDTO(string Title, string Text);

public record SiteMissionArmDTO(string No, string? Icon, string Title, string Sub, string Text);

public record SiteTechGroupDTO(string Id, string Label, List<string> Items);

public record SiteContentDTO(
    List<SiteTitledTextDTO> Values,
    List<SiteTitledTextDTO> Process,
    List<SiteMissionArmDTO> Arms,
    List<SiteTechGroupDTO> Tech);
