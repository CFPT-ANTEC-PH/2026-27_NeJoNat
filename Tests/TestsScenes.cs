using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace RobotMaker.Tests;

// Vérifie que les valeurs réglées dans les scènes Godot respectent les exigences du projet (1 u = 10 cm)
[TestClass]
public class TestsScenes
{
    private const string Table = "InteractiveMap/Table/Table.tscn";

    [TestMethod(DisplayName = "TC01 - La table fait 3 m × 6 m")]
    public void Table_Dimensions()
    {
        float[] taille = Projet.Nombres(Projet.Noeud(Table, "Sol"), "size");
        Assert.AreEqual(30f, taille[0]);
        Assert.AreEqual(60f, taille[2]);
    }

    [TestMethod(DisplayName = "TC02 - Les 4 rebords font 10 cm d'épaisseur")]
    [DataRow("MurOuest", 0)]
    [DataRow("MurEst", 0)]
    [DataRow("MurNord", 2)]
    [DataRow("MurSud", 2)]
    public void Rebords_Epaisseur(string mur, int axe) =>
        Assert.AreEqual(1f, Projet.Nombres(Projet.Noeud(Table, mur), "size")[axe]);

    [TestMethod(DisplayName = "TC03 - Gravité à l'échelle : 98 u/s² = 9,8 m/s²")]
    public void Gravite_AEchelle() =>
        Assert.AreEqual(98f, Projet.Nombres(Projet.Lire("project.godot"), "3d/default_gravity")[0]);

    [TestMethod(DisplayName = "TC04 - Masses réalistes des objets (kg)")]
    [DataRow("Cube", 0.5f)]
    [DataRow("Cylindre", 0.8f)]
    [DataRow("Sphere", 0.1f)]
    public void Objets_Masse(string objet, float masse) =>
        Assert.AreEqual(masse, Projet.Nombres(Projet.Noeud($"InteractiveMap/Objects/{objet}.tscn", objet), "mass")[0]);

    [TestMethod(DisplayName = "TC05 - 3 capteurs avant et 5 capteurs de ligne")]
    [DataRow("CapteursAvant", "CapteurAvant_", 3)]
    [DataRow("CapteursDown", "CapteurRoute_", 5)]
    public void Capteurs_Nombre(string scene, string prefixe, int attendu) =>
        Assert.AreEqual(attendu, Regex.Count(Projet.Lire($"Scenes/Capteurs/{scene}.tscn"), $"\\[node name=\"{prefixe}"));

    [TestMethod(DisplayName = "TC06 - La ligne dessinée est sur le calque lu par les capteurs de ligne (2)")]
    public void Ligne_Calque() =>
        Assert.AreEqual(2f, Projet.Nombres(Projet.Noeud("InteractiveMap/Ligne/Ligne.tscn", "Ligne"), "collision_layer")[0]);
}
