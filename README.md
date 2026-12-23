# 2026-27_NeJoNat

# Simulation 3D de Robots - Godot

Projet de simulation 3D réalisé par **Nathan**, **Joao** et **Nelson**.

## Documentation

| Document | Pour | Lire | PDF |
|---|---|---|---|
| Guide utilisateur | utiliser le jeu | [Markdown](Doc/md/Guide_utilisateur.md) | [PDF](Doc/Guide_utilisateur.pdf) |
| Documentation technique | comprendre et modifier le code | [Markdown](Doc/md/Documentation_technique.md) | [PDF](Doc/Documentation_technique.pdf) |
| Rapport de test | voir les tests et leurs résultats | [Markdown](Doc/md/Rapport_de_test.md) | [PDF](Doc/Rapport_de_test.pdf) |

## Description du projet

Le but de ce projet est de réaliser une simulation 3D sur Godot mettant en scène des robots autonomes.

Les robots évoluent sur une table de **3 mètres par 6 mètres**, bordée de rebords de **10 centimètres** d'épaisseur (environ 20 cm de haut). Chaque robot est équipé de divers capteurs lui permettant de se déplacer et de suivre un chemin précis.

### Structure d'un robot

- 2 roues arrière **motorisées**, assurant la propulsion et le changement de direction (conduite différentielle asservie en vitesse)
- 1 roue avant, centrée, non motorisée, au choix :
  - **roue folle** : pivote toute seule dans le sens du déplacement
  - **glisseur** : capsule qui glisse au sol
- la roue avant est fixée plus haut que les roues motrices : le robot penche d'environ 3° vers l'avant (réglage `Inclinaison`), et ses capteurs avant regardent un peu vers le sol pour voir les objets bas (une planche de 5 cm à 70 cm) sans voir la table
- 1 support capteurs, au choix :
  - **capteurs avant** : 3 capteurs d'obstacle (raycast, mesure bruitée et filtrée comme un vrai capteur), avec anti-collision qui ralentit et s'arrête avant l'obstacle ; l'évitement tourne progressivement dès que l'obstacle est vu
  - **capteurs bas** : 5 capteurs de ligne analogiques (de 0 sur le sol à 1 sur la ligne, 0,5 sur son bord) qui détectent la ligne noire dessinée dans la carte interactive. Le suivi gère les virages serrés et en épingle, les trous dans le tracé et les croisements (il garde la ligne qu'il suivait)

### Personnalisation

Les robots se personnalisent dans la scène **Constructor** (Main Menu → New Robot). L'aperçu du robot se met à jour en direct :

| Catégorie | Réglages |
|---|---|
| Body | couleur, longueur, largeur, masse |
| Wheels | couleur, taille des roues motrices, adhérence, type de roue avant |
| Motor | puissance (Lent / Normal / Rapide), vitesse de virage, pilotage (Automatique / Manuel) |
| Sensors | type (avant / bas), portée, distance d'arrêt |

Le bouton **Play** ouvre la carte interactive avec le robot configuré. Les robots y attendent **▶ Démarrer** pour qu'on puisse d'abord tracer la ligne et poser les obstacles ; **↺ Replacer** les remet à leur point de départ, et **Poser** ajoute un robot sauvegardé au choix, avec ses propres réglages (son nom s'affiche au-dessus). Quand on change la taille du robot, tout suit : roues (physique comprise), collisions, supports capteurs, roue avant.

## Installation et lancement du projet

### Version requise

| Outil | Version |
|---|---|
| Godot | **4.7.2 stable, version .NET** (aussi appelée *mono*, celle qui gère le C#) |
| SDK .NET | **8.0** |

> ⚠️ La version « standard » de Godot (sans .NET) ne peut pas ouvrir le projet : les scripts sont en C#.
> La version est fixée dans `global.json` et `RobotMaker.csproj` (`Godot.NET.Sdk/4.7.2`).

### 1. Installer le SDK .NET 8

```powershell
winget install Microsoft.DotNet.SDK.8
```

Ou depuis [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0). Vérifier avec `dotnet --list-sdks` (une ligne `8.0.x` doit apparaître).

### 2. Installer GodotHub

[GodotHub](https://github.com/Rykode/Golem) (nouveau nom : **GOLEM**) est un gestionnaire de versions et de projets Godot (comme Unity Hub). Il permet d'installer la bonne version de Godot et d'ouvrir le projet avec.

**Windows** (au choix) :

```powershell
winget install Ryko.GodotHub
```

```powershell
scoop bucket add extras
scoop install godothub
```

Ou télécharger l'installateur `GodotHub-x.y.z-windows-x64-setup.exe` sur la [page des releases](https://github.com/Rykode/Golem/releases).

**macOS / Linux** : fichier `.dmg` (macOS), `.deb`, `.rpm` ou `.AppImage` (Linux) sur la même page des releases.

### 3. Installer Godot 4.7.2 .NET dans GodotHub

1. Ouvrir GodotHub → onglet **Versions** → **Available versions**.
2. Choisir **4.7.2 stable** en version **.NET** et l'installer.

### 4. Récupérer et ouvrir le projet

```powershell
git clone https://github.com/CFPT-ANTEC-PH/2026-27_NeJoNat.git
```

1. Dans GodotHub, onglet **Projects** → ajouter / importer un projet → choisir le dossier cloné (celui qui contient `project.godot`).
2. Si GodotHub indique que la version du projet n'est pas installée, il propose de l'installer : accepter.
3. Lancer le projet : l'éditeur Godot s'ouvre.
4. Au premier lancement, compiler le C# avec le bouton **Build** (marteau, en haut à droite) ou `Alt + B`, puis lancer avec **▶** (`F5`).

> Sans GodotHub : télécharger **Godot 4.7.2 .NET** sur [godotengine.org](https://godotengine.org/download/archive/4.7.2-stable/), décompresser, lancer `Godot_v4.7.2-stable_mono_win64.exe` puis **Importer** le fichier `project.godot`.

> Pour simplement jouer sans installer Godot : les versions compilées (Windows / Linux) sont dans les **Releases** du dépôt GitHub.

## Commandes

| Action | Touche |
|---|---|
| Avancer / reculer (pilotage manuel) | `W` / `S` (`Z` / `S` en AZERTY) |
| Tourner (pilotage manuel) | `A` / `D` (`Q` / `D` en AZERTY) |
| Tourner la caméra | glisser clic gauche ou droit (constructeur) / clic droit maintenu (carte) |
| Bouger la caméra (carte) | clic droit maintenu + `ZQSD` / `WASD`, `E` / `Q` monter / descendre |
| Zoom | molette |
| Infos d'un robot (carte) | clic sur le robot : vitesse, temps, distance, capteurs ; **Suivre** (caméra), **Supprimer** |
| Déplacer un robot (carte) | glisser-déposer au clic gauche, molette pendant le glisser pour le tourner (lâché sur un autre robot, un objet ou un mur : il revient où on l'a pris) |
| Désélectionner l'outil (carte) | `Échap` |

## Organisation du projet

| Dossier | Contenu |
|---|---|
| `Scenes/` | robot (`robot.tscn`), constructeur, menu principal |
| `Scenes/Capteurs/` | capteur avant, capteur de ligne et les deux supports capteurs |
| `Scenes/FrontWheels/` | roue folle (`FlyWeel.tscn`) et glisseur (`Glisseur.tscn`) |
| `Scripts/` | `Robot.cs` (conduite, réglages, dimensions), `RobotAuto.cs` (pilotage automatique), constructeur, sauvegarde, caméra |
| `InteractiveMap/` | carte interactive : dessin de ligne au sol, ajout d'objets, caméra libre |
| `Assets/` | modèles 3D (Blender) |
| `Tests/` | tests automatiques MSTest |
| `Doc/` | [documentation](#documentation) en PDF, sources Markdown et images dans `Doc/md/` |

### Échelle

**1 unité Godot = 10 cm** : la table fait 30 × 60 unités (3 m × 6 m) avec des rebords de 1 unité (10 cm) d'épaisseur, le robot environ 1,7 × 2,8 unités (17 × 28 cm). La gravité est donc de 98 unités/s² (= 9,8 m/s²).

### Physique réaliste

Masses, forces et frottements sont ceux d'objets réels :

| Élément | Valeurs |
|---|---|
| Robot | 0,5 à 3 kg (1 kg par défaut), moteurs de 3 N à la roue (Lent : plus démultiplié, 5 N ; Rapide : 4,8 N) avec régulation de vitesse PI, frottement des roues μ = 1. Il pousse tous les objets ; le robot de 0,5 kg patine un peu contre le cylindre (limite d’adhérence) |
| Cube | bloc de pin de 10 cm : 0,5 kg, frottement 0,4 |
| Cylindre | pin, 10 cm × 20 cm : 0,8 kg, frottement 0,4 |
| Balle | caoutchouc creux de 10 cm : 100 g, rebondit, résistance au roulement (≈ 45 cm parcourus lancée à 30 cm/s) |


## Tests

Les tests automatiques utilisent **MSTest**. Ils vérifient les calculs du robot (arrêt devant un obstacle, évitement), la sauvegarde et les valeurs des scènes (table, rebords, gravité, masses, capteurs). Ils se lancent sans ouvrir Godot, à la racine du projet :

```powershell
dotnet test Tests/RobotMaker.Tests.csproj
```

On peut aussi les lancer depuis l'explorateur de tests de Visual Studio en ouvrant `RobotMaker.sln`.

| Fichier | Contenu |
|---|---|
| `TestsAntiCollision.cs` | vitesse autorisée selon la distance de l'obstacle |
| `TestsEvitement.cs` | force du virage selon la distance de l'obstacle |
| `TestsSauvegarde.cs` | nom des fichiers et liste des réglages sauvegardés |
| `TestsScenes.cs` | valeurs des scènes comparées aux exigences du projet |

La physique, la souris et l'affichage se testent à la main dans Godot. L'environnement, les cas de test, les résultats attendus et obtenus et leur analyse sont dans le [rapport de test](Doc/md/Rapport_de_test.md).

## Outils utilisés

- **Godot 4.7.2 (.NET)** — moteur de jeu utilisé pour la simulation 3D et la programmation du comportement des robots
- **Blender** — modélisation 3D des robots
- **MSTest 4.0.2** — tests automatiques

## État d'avancement

- [x] Prise en main de Godot et Blender
- [x] Modélisation 3D d'un premier robot sous Blender et import dans Godot
- [x] Création d'une carte de test
- [x] Script de déplacement de base pour un robot de test
- [x] Correction du bug : les roues traversent le sol
- [x] Roue folle stable et moteurs asservis
- [x] Capteurs avant d'obstacle et anti-collision
- [x] Carte interactive (dessin de ligne, objets, caméra libre)
- [x] Capteurs de ligne (détection)
- [x] Suivi de ligne automatique
- [x] Pilotage automatique dans la carte interactive (évitement d'obstacles ou suivi de ligne selon les capteurs)
- [x] Deux types de roue avant (roue folle / glisseur)
- [x] Constructeur : personnalisation du robot (apparence, dimensions, moteur, capteurs)
- [x] Sauvegarde / chargement des robots (automatique, fichiers `user://robots/*.cfg`)
- [x] Tests automatiques MSTest et rapport de test
- [x] Tests manuels du rapport de test

## Bugs connus

| Bug | Statut | Sources |
|---|---|---|
| La gravité (9,8) n'était pas mise à l'échelle 1 unité = 10 cm : les chutes étaient environ 3 fois plus lentes qu'en vrai | Fixé : gravité 98, suspensions 10 × plus raides, amortisseurs × √10 | — |
| Les roues passent à travers le sol | Fixé | [Vidéo YouTube](https://www.youtube.com/watch?v=Wj1FfilAe2Y), [Doc VehicleBody3D](https://docs.godotengine.org/en/stable/classes/class_vehiclebody3d.html), [Asset Library](https://godotengine.org/asset-library/asset/1879) |

## Journal de bord

Le suivi détaillé de l'avancement du projet : [Journal de bord](https://docs.google.com/document/d/1H4nKOKKnprnX5YsHTaftCW5wJqea41p1ubrGYx5cAO8)

## Documentation utilisateur

[Documentation utilisateur](https://docs.google.com/document/d/10lNNpQiU1k2BTIOQJS2KYe_1XW0M6MBBL2Lx3PNQXew/edit?usp=sharing)

## Documentation technique

[Documentation technique](https://docs.google.com/document/d/1_7xTxnavxWvrhcRLs2jZQkLp72_TCSjNruLEw_Q5D38/edit?usp=sharing)
