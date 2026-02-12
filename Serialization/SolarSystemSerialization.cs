using Tomlet;
using System;
using System.Collections.Generic;
using Godot;
using Tomlet.Models;

namespace Space.Serialization;

using Simulation;

public static class TomlConfig
{
    public static List<T> Load<T>(string filename, string arrayKey) where T : new()
    {
        string godotPath = $"res://Data/{filename}.toml";
        // 1) Read file
        using var f = FileAccess.Open(godotPath, FileAccess.ModeFlags.Read);
        if (f == null)
            throw new InvalidOperationException($"Failed to open TOML file: {godotPath}");

        var text = f.GetAsText();

        // 2) Parse to document
        TomlDocument doc;
        TomlParser parser = new();
        try
        {
            doc = parser.Parse(text);
        }
        catch (Exception e)
        {
            throw new FormatException($"TOML parse error in {godotPath}\n{e.Message}", e);
        }

        // 3) Find array-of-tables: [[arrayKey]]
        if (!doc.TryGetValue(arrayKey, out var node))
            throw new KeyNotFoundException($"TOML file {godotPath} is missing [[{arrayKey}]]");

        if (node is not TomlArray arr)
            throw new FormatException(
                $"Expected '{arrayKey}' to be an array (from [[{arrayKey}]]), but got {node.GetType().Name}");

        // 4) Convert each table entry to T
        var list = new List<T>(arr.Count);
        for (int i = 0; i < arr.Count; i++)
        {
            if (arr[i] is not TomlTable table)
                throw new FormatException(
                    $"Expected '{arrayKey}[{i}]' to be a table, but got {arr[i]?.GetType().Name ?? "null"}");

            try
            {
                // Tomlet can convert a TomlTable to a typed object
                var obj = TomletMain.To<T>(table);
                list.Add(obj);
            }
            catch (Exception e)
            {
                throw new FormatException(
                    $"Failed to deserialize {arrayKey}[{i}] into {typeof(T).Name} (file {godotPath})\n{e.Message}", e);
            }
        }

        return list;
    }
}

public static class SolarSystemSerialization
{
    public struct StellarBodyData(
        string name,
        string parent,
        double mass,
        double surfaceRadius,
        double orbitalPeriod,
        double apoapsis,
        double periapsis,
        double orbitalRotation)
    {
        public string Name = name;
        public string Parent = parent;
        public double Mass = mass;
        public double SurfaceRadius = surfaceRadius;
        public double OrbitalPeriod = orbitalPeriod;
        public double Apoapsis = apoapsis;
        public double Periapsis = periapsis;
        public double OrbitalRotation = orbitalRotation;
    }

    public static SolarSystem LoadSolarSystem(string fileName)
    {
        var bodies = TomlConfig.Load<StellarBodyData>(fileName, "bodies");

        SolarSystem system = new();
        
        foreach (var body in bodies)
        {
            system.AddStellarBody(body);
        }


        return system;
    }
}