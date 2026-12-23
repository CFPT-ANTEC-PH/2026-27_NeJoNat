using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace RobotMaker.Tests;

// Les scènes Godot (.tscn) sont des fichiers texte : on lit les valeurs dedans, sans lancer Godot.
public static class Projet
{
    // Remonte depuis le dossier de compilation des tests jusqu'à la racine (celle qui contient project.godot)
    public static string Lire(string chemin)
    {
        var dossier = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(dossier.FullName, "project.godot")))
            dossier = dossier.Parent ?? throw new DirectoryNotFoundException("project.godot introuvable");
        return File.ReadAllText(Path.Combine(dossier.FullName, chemin));
    }

    // Texte d'un nœud de la scène : de son en-tête [node name="..."] jusqu'au nœud suivant
    public static string Noeud(string scene, string nom) =>
        Lire(scene).Split("[node ").Single(bloc => bloc.StartsWith($"name=\"{nom}\""));

    // Nombres d'une propriété : « mass = 0.5 » donne [0.5], « size = Vector3(30, 0.5, 60) » donne [30, 0.5, 60]
    public static float[] Nombres(string texte, string propriete)
    {
        string valeur = Regex.Match(texte, $@"^{Regex.Escape(propriete)}\s*=\s*(?:Vector3)?(.*)$", RegexOptions.Multiline).Groups[1].Value;
        return Regex.Matches(valeur, @"-?\d+(\.\d+)?")
            .Select(m => float.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
    }
}
