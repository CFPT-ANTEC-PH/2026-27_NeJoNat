using Microsoft.VisualStudio.TestTools.UnitTesting;
using RobotMaker.Scripts;

namespace RobotMaker.Tests;

// Unités : 1 u = 10 cm. Réglages par défaut du robot : arrêt à 0,4 u, portée 3 u, décélération 6 u/s².
[TestClass]
public class TestsAntiCollision
{
    [TestMethod(DisplayName = "TU01 - Obstacle à la distance d'arrêt ou plus près : vitesse nulle")]
    [DataRow(0.4f)]
    [DataRow(0.1f)]
    [DataRow(0f)]
    public void ObstacleTropPres_VitesseNulle(float distance) =>
        Assert.AreEqual(0f, Robot.VitesseSure(distance, 0.4f, 3f, 6f), 0.001f);

    [TestMethod(DisplayName = "TU02 - Obstacle à 1,9 u : vitesse limitée à 3 u/s")]
    public void ObstacleVu_VitesseLimitee() =>
        Assert.AreEqual(3f, Robot.VitesseSure(1.9f, 0.4f, 3f, 6f), 0.001f);   // racine de 6 × (1,9 - 0,4) = 3

    [TestMethod(DisplayName = "TU03 - Aucun obstacle : vitesse non limitée")]
    public void AucunObstacle_PasDeLimite() =>
        Assert.AreEqual(float.PositiveInfinity, Robot.VitesseSure(float.PositiveInfinity, 0.4f, 3f, 6f));

    [TestMethod(DisplayName = "TU04 - Distance d'arrêt plus grande que la portée : ramenée à la moitié de la portée")]
    public void ArretPlusGrandQuePortee_Borne()
    {
        Assert.AreEqual(0f, Robot.VitesseSure(0.5f, 2f, 1f, 6f), 0.001f);
        Assert.IsGreaterThan(0f, Robot.VitesseSure(0.9f, 2f, 1f, 6f));
    }

    [TestMethod(DisplayName = "TU05 - Capteur absent : aucun obstacle signalé")]
    public void CapteurAbsent_DistanceInfinie() =>
        Assert.AreEqual(float.PositiveInfinity, Robot.DistanceCapteur(null));
}
