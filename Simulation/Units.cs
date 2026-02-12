using System;

namespace Space.Simulation;

public static class Units
{
    // Time units.
    
    public const double Nanosecond = 1e-9; // ns
    public const double Microsecond = 1e-6; // us
    public const double Millisecond = 1e-3; // ms
    public const double Second = 1; // s
    public const double Kilosecond = 1e3; // ks
    public const double Megasecond = 1e6; // Ms
    public const double Gigasecond = 1e9; // Gs
    public const double Terasecond = 1e12; // Ts
    public const double Petasecond = 1e15; // Ps
    
    public const double Minute = 60 * Second;
    public const double Hour = 60 * Minute;
    public const double Day = 24 * Hour;
    public const double Year = 365 * Day;
    public const double Decade = 10 * Year;
    public const double Century = 100 * Year;
    public const double Millenium = 1000 * Year;
    
    // Length units.

    public const double Nanometer = 1e-9; // nm
    public const double Micrometer = 1e-6; // um
    public const double Millimeter = 1e-3; // mm
    public const double Meter = 1; // m
    public const double Kilometer = 1e3; // km
    public const double Megameter = 1e6; // Mm
    public const double Gigameter = 1e9; // Gm
    public const double Terameter = 1e12; // Tm
    public const double Petameter = 1e15; // Pm
    public const double Exameter = 1e18; // Em
    public const double Zettameter = 1e21; // Zm
    public const double Yottameter = 1e24; // Ym

    public const double AstronomicalUnit = 149597870700 * Meter;
    public const double AU = AstronomicalUnit;
    public const double LightYear = 9460730472580800 * Meter;
    public const double Parsec = (648000 / Math.PI) * AU;
    public const double Kiloparsec = 1000 * Parsec;
    public const double Megaparsec = 1000 * Kiloparsec;
    public const double Gigaparsec = 1000 * Megaparsec;
    
    // Mass units.
    
    public const double Microgram = 1e-9; // ug
    public const double Milligram = 1e-6; // mg
    public const double Gram = 1e-3; // g
    public const double Kilogram = 1; // kg
    public const double Megagram = 1e3; // Mg
    public const double Gigagram = 1e6; // Gg
    public const double Teragram = 1e9; // Tg
    public const double Petagram = 1e12; // Pg
    public const double Exagram = 1e15; // Eg
    public const double Zettagram = 1e18; // Zg
    public const double Yottagram = 1e21; // Yg
    public const double Ronnagram = 1e24; // Rg
    public const double Quettagram = 1e27; // Qg
    
    public const double EarthMass = 5.9722e24 * Kilogram;
    public const double SolarMass = 1.988416e30 * Kilogram;
    
    // Force units.
    
    public const double Nanonewton = 1e-9; // nN
    public const double Micronewton = 1e-6; // uN
    public const double Millinewton = 1e-3; // mN
    public const double Newton = 1; // N
    public const double Kilonewton = 1e3; // kN
    public const double Meganewton = 1e6; // MN
    public const double Giganewton = 1e9; // GN
}