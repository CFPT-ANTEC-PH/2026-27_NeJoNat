# Rapport de test – Simulation 3D de robots

| | |
|---|---|
| Projet | 2026-27_NeJoNat (Nathan, Joao, Nelson) |
| Date d'exécution | 23.12.2026 |
| Version testée | commit `87a0cc9` + ajout des tests |
| Résultat | **15 cas automatiques sur 15 réussis** (31 exécutions), **8 cas manuels sur 8 réussis** |

## 1. Environnement et conditions

| Élément | Valeur utilisée |
|---|---|
| Système | Windows 11 Pro |
| SDK .NET | 11.0.100 (le projet cible .NET 8) |
| Framework de test | MSTest 4.0.2 |
| Moteur | Godot 4.7.2 stable .NET (tests de lancement et tests manuels) |

- Les tests automatiques ne demandent **pas** d'ouvrir Godot. Il faut le SDK .NET et, la première fois, Internet (paquets NuGet).
- Aucune donnée à préparer : les valeurs de test sont dans le code, les scènes sont lues dans le dépôt.
- Unités : 1 u = 10 cm.

Pour reproduire, à la racine du projet :

```powershell
dotnet test Tests/RobotMaker.Tests.csproj
```

## 2. Types de tests choisis

| Type | Préfixe | Pourquoi | Moyen |
|---|---|---|---|
| Unitaire | TU | vérifier les calculs du robot et la sauvegarde, vite et sans moteur 3D | MSTest |
| Configuration | TC | vérifier que les scènes respectent les dimensions et valeurs demandées | MSTest, lecture des fichiers `.tscn` |
| Lancement | TL | vérifier que le projet compile et que les scènes démarrent | Godot en ligne de commande |
| Manuel | TM | vérifier ce qui dépend de la physique, de la souris ou de l'affichage | Godot, à la main |

Les nœuds Godot (`Robot`, `CapteurAvant`...) ne peuvent pas être créés hors du moteur. Deux calculs ont donc été sortis en méthodes statiques, sans changer les formules : `Robot.VitesseSure` et `Robot.Urgence`.

## 3. Exigences couvertes

Le mandat était volontairement ouvert : réaliser un « robot maker », c'est-à-dire créer un robot et le simuler en 3D. L'équipe a donc fixé elle-même les exigences ci-dessous, reprises de la description du projet dans le [README](../README.md).

| N° | Exigence | Cas de test |
|---|---|---|
| E1 | Table de 3 m × 6 m, rebords de 10 cm | TC01, TC02 |
| E2 | Le robot s'arrête avant un obstacle | TU01 à TU05, TC05, TM01 |
| E3 | Le robot évite les obstacles progressivement | TU06, TU07, TM02 |
| E4 | Le robot suit une ligne dessinée | TC05, TC06, TM03, TM04 |
| E5 | Le robot est personnalisable et sauvegardé | TU08, TU09, TM05, TM06 |
| E6 | Physique réaliste, à l'échelle | TC03, TC04, TM07 |
| E7 | Pilotage manuel au clavier | TM08 |

## 4. Tests automatiques

| N° | Cas de test | Données | Résultat attendu | Résultat obtenu |
|---|---|---|---|---|
| TU01 | Obstacle à la distance d'arrêt ou plus près | 0,4 / 0,1 / 0 u (arrêt à 0,4 u) | vitesse autorisée = 0 | ✅ Réussi (3/3) |
| TU02 | Obstacle vu à 1,9 u | arrêt 0,4 u, décélération 6 u/s² | vitesse limitée à 3 u/s | ✅ Réussi |
| TU03 | Aucun obstacle | distance infinie | vitesse non limitée | ✅ Réussi |
| TU04 | Distance d'arrêt plus grande que la portée | arrêt 2 u, portée 1 u | arrêt ramené à 0,5 u : nul à 0,5 u, possible à 0,9 u | ✅ Réussi |
| TU05 | Capteur absent | `null` | distance infinie, pas d'erreur | ✅ Réussi |
| TU06 | Urgence d'évitement | 3 / 2 / 1 / 0,2 u (portée 3 u) | 0 / 0,5 / 1 / 1 | ✅ Réussi (4/4) |
| TU07 | Urgence avec une portée courte | 2 / 1,5 / 0,5 u (portée 1 u) | 0 / 0,5 / 1 | ✅ Réussi (3/3) |
| TU08 | Nom de fichier de sauvegarde | `Robot 1`, `Éclair`, `a/b:c?`, `../secret` | caractères interdits remplacés par `_`, reste dans `user://robots/` | ✅ Réussi (4/4) |
| TU09 | Réglages sauvegardés | liste des 15 réglages du constructeur | tous présents, sans doublon | ✅ Réussi |
| TC01 | Dimensions de la table | `Table.tscn` | 30 × 60 u | ✅ Réussi |
| TC02 | Épaisseur des 4 rebords | `Table.tscn` | 1 u (10 cm) | ✅ Réussi (4/4) |
| TC03 | Gravité | `project.godot` | 98 u/s² (9,8 m/s²) | ✅ Réussi |
| TC04 | Masse des objets | cube, cylindre, balle | 0,5 / 0,8 / 0,1 kg | ✅ Réussi (3/3) |
| TC05 | Nombre de capteurs | supports avant et bas | 3 et 5 | ✅ Réussi (2/2) |
| TC06 | Calque de la ligne | `Ligne.tscn` | calque 2, lu par les capteurs de ligne | ✅ Réussi |

```
Nombre total de tests : 31
     Réussi(s) : 31
 Durée totale : 0,3800 Secondes
```

**Contrôle des tests eux-mêmes** : trois erreurs ont été introduites volontairement, puis retirées. Chacune a été détectée.

| Erreur introduite | Test en échec |
|---|---|
| distance d'arrêt non bornée par la portée | TU04 |
| urgence maximale atteinte trop tôt | TU06, TU07 |
| table de 2 m de large | TC01 |

## 5. Tests de lancement

| N° | Cas de test | Résultat attendu | Résultat obtenu |
|---|---|---|---|
| TL01 | Compiler le C# depuis Godot | terminé sans erreur | ✅ Réussi (voir remarque) |
| TL02 | Lancer le menu, le constructeur et la carte pendant 600 images, sans affichage | aucune erreur dans la console | ✅ Réussi (3/3) |
| TL03 | Compiler en configuration `ExportRelease` | 0 erreur, tests absents du jeu | ✅ Réussi |

Remarque TL01 : la compilation s'est terminée, mais l'éditeur lancé en ligne de commande ne s'est pas refermé seul ; il a été arrêté après 60 s. Cause non recherchée.

TL02 vérifie seulement le démarrage : il ne prouve pas que le robot se comporte bien (voir tests manuels).

## 6. Tests manuels

Réalisés à la main dans Godot (`F5`).

| N° | Étapes | Résultat attendu | Résultat | Date / testeur |
|---|---|---|---|---|
| TM01 | Capteurs avant, pilotage manuel. Poser un cube devant le robot, garder `up` appuyé | le robot ralentit et s'arrête sans toucher le cube | ✅ Réussi | 23.12.2026 / Nelson |
| TM02 | Capteurs avant, automatique. Poser 3 objets, **Démarrer** | le robot tourne progressivement et ne touche rien | ✅ Réussi | 23.12.2026 / Nelson |
| TM03 | Capteurs bas, automatique. Tracer une ligne avec virages, **Démarrer** | le robot suit la ligne jusqu'au bout | ✅ Réussi | 23.12.2026 / Nelson |
| TM04 | Comme TM03, avec un croisement et un petit trou | il garde sa ligne et passe le trou | ✅ Réussi | 23.12.2026 / Nelson |
| TM05 | Constructeur : changer couleur, longueur et type de roue avant | l'aperçu change en direct | ✅ Réussi | 23.12.2026 / Nelson |
| TM06 | Créer un robot, quitter, relancer, le charger | tous les réglages sont retrouvés | ✅ Réussi | 23.12.2026 / Nelson |
| TM07 | Pousser cube, cylindre et balle avec le robot | les objets bougent, le robot ne se renverse pas | ✅ Réussi | 23.12.2026 / Nelson |
| TM08 | Pilotage manuel : `up`, `down`, `left`, `right` | le robot avance, recule, tourne des deux côtés | ✅ Réussi | 23.12.2026 / Nelson |

## 7. Analyse et suivi

| Constat | Suite donnée |
|---|---|
| Les calculs d'arrêt et d'évitement, écrits au milieu du code physique, n'étaient pas testables | Corrigé : sortis dans `VitesseSure` et `Urgence` |
| Le README décrivait des tests supprimés au commit `936698e` | Corrigé : README mis à jour |
| Les rebords ont 10 cm d'**épaisseur**, mais environ 20 cm de **hauteur** (`Table.tscn`) | Accepté : le mandat n'impose pas de hauteur, et des rebords plus hauts retiennent mieux les objets. README précisé |

**Limites** : la physique, le suivi de ligne complet et l'écriture réelle des sauvegardes ne sont pas couverts par les tests automatiques. Ils ont été vérifiés à la main (TM01 à TM08), donc à refaire après une modification importante.

**Conclusion** : tous les tests automatiques et manuels sont réussis. La solution répond aux exigences fixées par l'équipe : on peut créer un robot, le personnaliser, le sauvegarder et le simuler sur la table.
