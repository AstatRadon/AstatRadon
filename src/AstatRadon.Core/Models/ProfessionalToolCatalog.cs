namespace AstatRadon.Core.Models;

public sealed record ProfessionalTool(string Name, string Source, string Integration, string LicenseReview);

/// <summary>Engineering intake information, not a redistribution authorization.</summary>
public static class ProfessionalToolCatalog
{
    public static IReadOnlyList<ProfessionalTool> Tools { get; } = Array.AsReadOnly(new[]
    {
        new ProfessionalTool("Nmap", "https://nmap.org/book/man-legal.html", "Не включён", "Проверить NPSL и отдельные условия Npcap OEM."),
        new ProfessionalTool("Wireshark", "https://www.wireshark.org/", "Локальный анализ PCAP реализован отдельно", "GPL и лицензии компонентов установщика требуют проверки."),
        new ProfessionalTool("TShark", "https://www.wireshark.org/docs/man-pages/tshark.html", "Импорт TSV, без запуска TShark", "Проверить GPL и зависимости выбранной сборки."),
        new ProfessionalTool("ExifTool", "https://github.com/exiftool/exiftool", "Импорт JSON без запуска", "Проверить Artistic/GPL и среду Perl."),
        new ProfessionalTool("YARA", "https://github.com/VirusTotal/yara/releases/tag/v4.6.0", "Локальный статический анализ 4.6.0", "BSD-3-Clause, уведомление включено."),
        new ProfessionalTool("Ghidra", "https://github.com/NationalSecurityAgency/ghidra", "Не включён", "Apache-2.0 и лицензии модулей и Java требуют проверки."),
        new ProfessionalTool("Volatility 3", "https://github.com/volatilityfoundation/volatility3", "Не включён", "Проверить условия VSL для интеграции."),
        new ProfessionalTool("Autopsy", "https://github.com/sleuthkit/autopsy", "Не включён", "Проверить Apache-2.0 и лицензии компонентов."),
        new ProfessionalTool("CyberChef", "https://github.com/gchq/CyberChef", "Ограниченный обмен JSON-рецептами", "Проверить Apache-2.0 и сторонние компоненты."),
        new ProfessionalTool("OWASP ZAP", "https://github.com/zaproxy/zaproxy", "Не включён", "Проверить Apache-2.0 и лицензии компонентов."),
        new ProfessionalTool("ClamAV", "https://github.com/Cisco-Talos/clamav", "Не включён", "Проверить GPL и условия баз сигнатур."),
        new ProfessionalTool("Binwalk", "https://github.com/ReFirmLabs/binwalk", "Не включён", "Проверить MIT и зависимости извлечения.")
    });
}
