using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RobotMaker.Scripts;

namespace RobotMaker.Tests;

[TestClass]
public class TestsSauvegarde
{
    [TestMethod(DisplayName = "TU08 - Le nom du robot donne un nom de fichier valide")]
    [DataRow("Robot 1", "user://robots/Robot 1.cfg")]
    [DataRow("Éclair", "user://robots/Éclair.cfg")]
    [DataRow("a/b:c?", "user://robots/a_b_c_.cfg")]
    [DataRow("../secret", "user://robots/.._secret.cfg")]   // ne doit pas sortir du dossier
    public void Fichier_NomValide(string nom, string attendu) =>
        Assert.AreEqual(attendu, Sauvegarde.Fichier(nom));

    [TestMethod(DisplayName = "TU09 - Tous les réglages du constructeur sont sauvegardés, sans doublon")]
    public void Reglages_Complets()
    {
        string[] attendus =
        {
            "NomRobot", "CouleurChassis", "EchelleLongueur", "EchelleLargeur", "mass",   // Body
            "CouleurRoues", "EchelleRoues", "EchelleAdherence", "RoueAvant",             // Wheels
            "Moteur", "TurnFactor", "Pilotage",                                          // Motor
            "Capteurs", "PorteeCapteurs", "DistanceArret",                               // Sensors
        };
        CollectionAssert.AreEquivalent(attendus, Robot.Reglages.ToArray());
    }
}
