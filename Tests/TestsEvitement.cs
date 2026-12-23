using Microsoft.VisualStudio.TestTools.UnitTesting;
using RobotMaker.Scripts;

namespace RobotMaker.Tests;

// Urgence de l'évitement : 0 = tout droit, 1 = tourne sur place. Portée 3 u, distance d'évitement 2 u.
[TestClass]
public class TestsEvitement
{
    [TestMethod(DisplayName = "TU06 - L'urgence passe de 0 (limite de portée) à 1 (tout près)")]
    [DataRow(3f, 0f)]
    [DataRow(2f, 0.5f)]
    [DataRow(1f, 1f)]
    [DataRow(0.2f, 1f)]
    public void Urgence_SelonDistance(float distance, float attendu) =>
        Assert.AreEqual(attendu, Robot.Urgence(distance, 3f, 2f), 0.001f);

    [TestMethod(DisplayName = "TU07 - Portée plus courte que la distance d'évitement : l'urgence reste entre 0 et 1")]
    [DataRow(2f, 0f)]
    [DataRow(1.5f, 0.5f)]
    [DataRow(0.5f, 1f)]
    public void Urgence_PorteeCourte(float distance, float attendu) =>
        Assert.AreEqual(attendu, Robot.Urgence(distance, 1f, 2f), 0.001f);
}
