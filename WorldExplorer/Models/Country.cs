using System;
using System.Collections.Generic;
using System.Text;

namespace WorldExplorer.Models
{
    public class Country
{
    public string Cca2 { get; set; } = "";
    public string Cca3 { get; set; } = "";
    public CountryName Name { get; set; } = new();
    public List<string>? Capital { get; set; }
    public string? Region { get; set; }
    public string? Subregion { get; set; }
    public long Population { get; set; }
    public double Area { get; set; }
    public Flags? Flags { get; set; }
    public List<string>? Languages { get; set; }
    public List<Currency>? Currencies { get; set; }
    public List<string>? Borders { get; set; }
    public List<string>? Continents { get; set; }
    public List<double>? Latlng { get; set; }
    public bool Landlocked { get; set; }
    public bool Sovereign { get; set; }
    public bool UnMember { get; set; }

    // makes it so the ui doesnt have to do a null check
    public string CapitalDisplay => Capital is { Count: > 0 } ? string.Join(", ", Capital) : "No capital";
    public string LanguagesDisplay => Languages is { Count: > 0 } ? string.Join(", ", Languages) : "Not listed";
    public string CurrenciesDisplay => Currencies is { Count: > 0 }
        ? string.Join(", ", Currencies.Select(c => $"{c.Name} ({c.Symbol})")) : "Not listed";
    public string FlagUrl => !string.IsNullOrEmpty(Flags?.Png) ? Flags.Png : "flag_placeholder.png";
    public string CommonName => Name.Common;
}

public class CountryName
{
    public string Common { get; set; } = "";
    public string Official { get; set; } = "";
}

public class Flags
{
    public string? Png { get; set; }
    public string? Svg { get; set; }
}

public class Currency
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Symbol { get; set; } = "";
}
}
