# Documentation technique – Robot Maker

Simulation 3D de robots autonomes, réalisée avec Godot et C#.

| | |
|---|---|
| Projet | 2026-27_NeJoNat |
| Équipe | Nathan, Joao, Nelson |
| Moteur | Godot 4.7.2 (.NET) |
| Date | 23.12.2026 |

## Sommaire

1. [Présentation](#1-présentation)
2. [Technologies](#2-technologies)
3. [Architecture](#3-architecture)
4. [Navigation et données](#4-navigation-et-données)
5. [Le robot](#5-le-robot)
6. [Conduite et moteurs](#6-conduite-et-moteurs)
7. [Capteurs](#7-capteurs)
8. [Pilotage automatique](#8-pilotage-automatique)
9. [Carte interactive](#9-carte-interactive)
10. [Sauvegarde](#10-sauvegarde)
11. [Échelle et physique](#11-échelle-et-physique)
12. [Tests et livraison](#12-tests-et-livraison)
13. [Faire évoluer le projet](#13-faire-évoluer-le-projet)
14. [Limites connues](#14-limites-connues)
15. [Glossaire](#15-glossaire)

## 1. Présentation

Robot Maker permet de **construire un robot**, puis de le **regarder rouler** sur une table en 3D. Le mandat était ouvert : faire un « robot maker ». L'équipe a choisi elle-même les fonctions.

L'utilisateur peut :

- créer un robot, le nommer et régler son apparence, ses roues, son moteur et ses capteurs ;
- le sauvegarder et le recharger ;
- tracer une ligne au sol, poser des objets et plusieurs robots sur la table ;
- laisser le robot rouler seul (suivi de ligne ou évitement d'obstacles) ou le conduire au clavier.

![Menu principal](images/menu.jpg)

*Le menu principal.*

![Constructeur](images/constructeur-capteurs-avant.jpg)

*Le constructeur, avec un robot à capteurs avant. Les traits bleus sont les rayons des capteurs.*

![Suivi de ligne](images/suivi-ligne.jpg)

*La carte interactive : le robot suit la ligne tracée. Ses mesures s'affichent en haut à droite.*

## 2. Technologies

| Outil | Version | Rôle |
|---|---|---|
| Godot .NET | 4.7.2 | moteur 3D, physique, interface |
| C# / .NET | 8.0 | tous les scripts |
| Blender | – | modèles 3D du robot |
| MSTest | 4.0.2 | tests automatiques |
| GitHub Actions | – | export Windows et Linux, publication des versions |

Godot fournit `VehicleBody3D` et `VehicleWheel3D`, une base de véhicule avec suspensions. Ils sont prévus pour une voiture : le projet y ajoute la conduite différentielle, la régulation des moteurs et la roue folle.

## 3. Architecture

### 3.1 Dossiers

| Dossier | Contenu |
|---|---|
| `Scenes/` | robot, constructeur, menu principal, capteurs, roues avant |
| `Scripts/` | robot, pilotage automatique, constructeur, sauvegarde, caméra du constructeur |
| `InteractiveMap/` | carte : table, ligne, objets, caméra, panneau |
| `Assets/` | modèles 3D, icône, thème de l'interface |
| `Tests/` | tests MSTest |
| `Doc/` | documentation en PDF, sources Markdown dans `Doc/md/` |

### 3.2 Une scène, un script

Dans Godot, une **scène** (`.tscn`) est un arbre de nœuds et un **script** C# donne son comportement à un nœud. Les réglages marqués `[Export]` se modifient dans l'éditeur sans toucher au code.

Le même `robot.tscn` sert dans le constructeur et dans la carte. Une correction du robot s'applique donc aux deux.

```mermaid
flowchart LR
    MM["main-menu.tscn<br/>MainMenu"]
    CO["constructor.tscn<br/>Constructor"]
    CUI["constructor_ui.tscn<br/>ConstructorUI"]
    IM["InteractiveMap.tscn"]
    R["robot.tscn<br/>Robot"]
    CO --> CUI
    CO --> R
    IM --> R
    IM --> T["Table.tscn"]
    IM --> L["Ligne.tscn<br/>LineDrawer"]
    IM --> SP["ObjectSpawner.tscn<br/>ObjectSpawner"]
    IM --> UI["SidePanel.tscn<br/>SidePanel"]
    IM --> FC["FreeCamera.tscn<br/>FreeCamera"]
    IM --> D["DeplaceurRobots"]
    R --> CA["CapteursAvant.tscn<br/>3 × CapteurAvant"]
    R --> CB["CapteursDown.tscn<br/>5 × CapteurRoute"]
    MM -. "change de scène" .-> CO
    CO -. "change de scène" .-> IM
```

Trait plein : la scène contient l'autre. Pointillé : elle ouvre l'autre.

### 3.3 Classes principales

```mermaid
classDiagram
    class Robot {
        +Reglages : string[]
        +Choix : Dictionary
        +Config : Dictionary
        +Appliquer()
        +Sauver()
        +Replacer()
        +Deposer(Transform3D)
        +Chevauche(Transform3D) bool
        +VitesseSure(...) float
        +Urgence(...) float
    }
    class CapteurAvant {
        +Portee : float
        +Detecte : bool
        +Distance : float
    }
    class CapteurRoute {
        +Valeur : float
        +SurLigne : bool
    }
    class Constructor {
        +Changer(reglage, valeur)
        +Enregistrer()
        +Jouer()
    }
    class Sauvegarde {
        +Ecrire(choix)
        +Lire(fichier) Dictionary
        +Liste() List
        +Supprimer(fichier)
    }
    class SidePanel {
        +Selectionner(Robot)
    }
    class ObjectSpawner {
        +Poser(point) Node3D
        +Vider()
    }
    class DeplaceurRobots {
        +Prendre(Robot, point)
        +Lacher()
    }
    class LineDrawer {
        +AjouterSegment(a, b)
        +Effacer()
    }
    VehicleBody3D <|-- Robot
    Robot "1" --> "3" CapteurAvant
    Robot "1" --> "5" CapteurRoute
    Constructor --> Robot
    Constructor --> Sauvegarde
    SidePanel --> ObjectSpawner
    SidePanel --> LineDrawer
    SidePanel --> DeplaceurRobots
    SidePanel --> Sauvegarde
    ObjectSpawner --> Robot
    DeplaceurRobots --> Robot
```

`Robot` est une classe `partial` répartie sur deux fichiers : `Robot.cs` (réglages, dimensions, conduite) et `RobotAuto.cs` (décisions du pilotage automatique).

## 4. Navigation et données

```mermaid
sequenceDiagram
    actor U as Utilisateur
    participant M as MainMenu
    participant C as Constructor
    participant R as Robot
    participant S as Sauvegarde
    participant K as Carte
    U->>M: Nouveau robot + nom
    M->>R: Robot.Choix = nom seul
    M->>C: ouvre le constructeur
    C->>R: crée le robot, qui lit Choix
    U->>C: change un réglage
    C->>R: Set(réglage, valeur) puis Appliquer()
    U->>C: Lancer dans la carte
    C->>R: Sauver() : réglages copiés dans Choix
    C->>S: Ecrire(Choix)
    C->>K: ouvre la carte
    K->>R: crée le robot, qui lit Choix
```

Changer de scène détruit tous les nœuds. Les réglages passent donc par `Robot.Choix`, un dictionnaire **statique** qui survit au changement. Pour charger un robot, le menu remplit `Choix` avec `Sauvegarde.Lire` au lieu du nom seul.

`Robot.Config` a le même rôle pour un robot posé sur la carte depuis une sauvegarde : il passe avant `Choix`. Plusieurs robots différents peuvent ainsi rouler ensemble.

## 5. Le robot

### 5.1 Composition

```mermaid
flowchart LR
    R["Robot<br/>VehicleBody3D"]
    R --> LW["LeftWeel, RightWeel<br/>roues motrices"]
    R --> FW["FrontWeel<br/>suspension avant"]
    R --> V["FlyWeel ou Glisseur<br/>visuel de la roue avant"]
    R --> B["Base<br/>modèle du châssis"]
    R --> CB["Colision...<br/>boîtes de collision"]
    R --> CA["CapteursAvant<br/>gauche, centre, droite"]
    R --> CD["CapteursDown<br/>5 capteurs de ligne"]
```

Les deux supports capteurs et les deux roues avant sont toujours dans la scène. L'élément non choisi est caché et arrêté (`Activer`).

### 5.2 Réglages

| Réglage | Propriété | Valeurs |
|---|---|---|
| Couleur du châssis | `CouleurChassis` | 8 couleurs |
| Longueur, largeur | `EchelleLongueur`, `EchelleLargeur` | × 0,7 à × 1,6 |
| Masse | `mass` | 0,5 à 3 kg |
| Couleur des roues | `CouleurRoues` | origine + 6 couleurs |
| Taille des roues | `EchelleRoues` | × 0,7 à × 1,4 |
| Adhérence | `EchelleAdherence` | × 0,2 à × 2 |
| Roue avant | `RoueAvant` | roue folle, glisseur |
| Moteur | `Moteur` | lent, normal, rapide |
| Vitesse de virage | `TurnFactor` | 10 à 80 % |
| Pilotage | `Pilotage` | automatique, manuel |
| Capteurs | `Capteurs` | avant, bas |
| Portée | `PorteeCapteurs` | 5 à 80 cm |
| Distance d'arrêt | `DistanceArret` | 1 à 15 cm |

Avec `NomRobot`, cela fait les 15 réglages de la liste `Robot.Reglages`. Cette liste décide de ce qui est transmis et sauvegardé.

![Capteurs bas](images/constructeur-capteurs-bas.jpg)

*Le même robot en orange, avec les capteurs bas.*

### 5.3 Dimensions

`AppliquerDimensions` repart toujours des **positions d'origine** de la scène. Sans cela, les arrondis s'ajouteraient à chaque mouvement du curseur.

- Le châssis s'allonge vers l'avant ; la roue avant et les capteurs suivent.
- Il s'élargit des deux côtés ; les roues motrices et les capteurs s'écartent.
- Une roue plus grande est fixée plus haut : le châssis garde la même hauteur.
- La roue avant est montée plus haut que l'arrière (`Inclinaison`) : le robot penche d'environ 3° et ses capteurs avant voient les objets bas.

## 6. Conduite et moteurs

### 6.1 Boucle de contrôle

Godot appelle `_PhysicsProcess` à intervalle fixe, 60 fois par seconde. Le robot y refait toujours les mêmes étapes, comme le programme d'un vrai robot :

```mermaid
flowchart TB
    A(["_PhysicsProcess"]) --> G{"Robot gelé ?"}
    G -- oui --> Z["Moteurs à zéro"]
    G -- non --> P{"Pilotage"}
    P -- manuel --> K["Lire le clavier"]
    P -- automatique --> C["Lire les capteurs<br/>CommandeAuto"]
    K --> V["avance et tourne<br/>entre -1 et 1"]
    C --> V
    V --> AC["Anti-collision : limite la vitesse"]
    AC --> L["Lissage : accélération progressive"]
    L --> AR["Anti-renversement : limite le virage"]
    AR --> M["Régulation PI de chaque moteur"]
    M --> E["Adhérence latérale et roue folle"]
```

Le clavier et le pilotage automatique donnent la même chose : un couple (`avance`, `tourne`). Toutes les sécurités s'appliquent donc aux deux.

### 6.2 Conduite différentielle

Le robot n'a pas de direction. Il tourne parce que ses deux roues motrices n'ont pas la même vitesse :

```text
roue gauche = vitesse - virage
roue droite = vitesse + virage
```

| Commande | Effet |
|---|---|
| virage = 0 | tout droit |
| virage > 0 | tourne à gauche |
| vitesse = 0, virage ≠ 0 | pivote sur place |

### 6.3 Régulation des moteurs

Chaque roue a un régulateur **PI** (`ForceMoteur`). Il compare la vitesse voulue à la vitesse réelle, comme avec un encodeur :

```text
écart     = vitesse voulue - vitesse réelle
intégrale = intégrale + écart × GainIntegral × masse × dt    (bornée à ± Force)
force     = écart × Gain × masse + intégrale                 (bornée par le moteur)
```

- Le terme **proportionnel** réagit tout de suite à l'écart.
- Le terme **intégral** augmente tant que la roue reste en retard, par exemple quand le robot pousse un objet.
- Comme sur un moteur à courant continu, la force disponible baisse quand la vitesse monte.

| Moteur | Vitesse maximale | Force par roue | Vitesse en automatique (40 %) |
|---|---|---|---|
| Lent | 30 cm/s | 5 N | 12 cm/s |
| Normal | 50 cm/s | 3 N | 20 cm/s |
| Rapide | 80 cm/s | 4,8 N | 32 cm/s |

### 6.4 Sécurités

**Anti-collision** (`VitesseSure`, capteurs avant seulement) : le robot ne dépasse jamais la vitesse qui lui permet de s'arrêter à temps.

```text
vitesse sûre = racine( décélération × (distance obstacle - distance d'arrêt) )
```

La formule physique est v² = 2 × a × d. Le facteur 2 est retiré exprès : on prévoit de freiner deux fois moins fort que possible, pour garder une marge.

**Anti-renversement** : en virage, l'accélération latérale vaut vitesse × vitesse de rotation. Le virage est réduit pour rester à 25 % de l'accélération qui ferait basculer le robot.

**Adhérence latérale** (`TenirEssieu`) : une impulsion annule le glissement de côté des roues motrices, dans la limite du frottement. Sans elle, le robot pivotait vers l'avant en glissant.

## 7. Capteurs

Les capteurs utilisent le **lancer de rayon** : Godot indique le premier corps touché par une ligne invisible.

| | Capteurs avant | Capteurs bas |
|---|---|---|
| Classe | `CapteurAvant` | `CapteurRoute` |
| Nombre | 3 : centre, et environ 53° de chaque côté | 5, alignés tous les 2,5 cm |
| Mesure | distance de l'obstacle | part de noir, de 0 (sol) à 1 (ligne) |
| Rayons | 1 par capteur | 21 par capteur, sur une tache de 1,5 cm |
| Calque détecté | 1 (monde) | 2 (ligne) |
| Bruit simulé | 2 % de la distance | 1 % |

**Bruit** : une vraie mesure n'est jamais parfaite, une petite erreur aléatoire est donc ajoutée. Les capteurs avant la filtrent avec un passe-bas (`Lissage`).

**Mesure analogique** : un capteur bas à moitié sur la ligne lit 0,5. Le robot sait donc de combien il est décalé et corrige sans à-coups.

## 8. Pilotage automatique

Le type de capteurs choisit le comportement : capteurs avant → `Explorer`, capteurs bas → `SuivreLigne`.

### 8.1 Évitement d'obstacles

```mermaid
flowchart TB
    A["Lire les 3 distances"] --> B{"Obstacle vu ?"}
    B -- non --> C["Tout droit<br/>oublier le sens choisi"]
    B -- oui --> D{"Sens déjà choisi ?"}
    D -- non --> E["Choisir le côté le plus libre<br/>au hasard si égalité"]
    D -- oui --> F["Garder le même sens"]
    E --> G["Calculer l'urgence, de 0 à 1"]
    F --> G
    G --> H["Plus c'est urgent, plus<br/>il ralentit et tourne"]
```

Avec les réglages de base (portée 30 cm, distance d'évitement 20 cm) :

| Distance de l'obstacle | Urgence | Comportement |
|---|---|---|
| 30 cm | 0 | tout droit |
| 20 cm | 0,5 | ralentit et tourne |
| 10 cm ou moins | 1 | tourne sur place |

Le robot **garde le même sens** tant qu'il voit l'obstacle, sinon il hésiterait entre gauche et droite.

![Détection](images/evitement-detection.jpg)

*Le capteur central voit le cube à 23 cm : le robot ralentit à 14 cm/s.*

![Contournement](images/evitement-contournement.jpg)

*Deux secondes plus tard, il contourne le cube et a repris 20 cm/s.*

### 8.2 Suivi de ligne

```mermaid
stateDiagram-v2
    state "Recherche : avance doucement" as R
    state "Suivi : corrige l'écart" as S
    state "Ligne en travers : tout droit, lentement" as T
    state "Trou : continue tout droit" as H
    state "Pivote pour la retrouver" as P
    [*] --> R
    R --> S : ligne vue
    S --> T : environ 3 capteurs couverts
    T --> S : la ligne continue devant
    T --> P : ligne perdue après un virage
    S --> H : perdue alors qu'elle était centrée
    S --> P : perdue sur un côté
    H --> S : ligne retrouvée
    H --> P : rien après 0,8 s
    P --> S : ligne retrouvée
```

Ce diagramme résume le comportement. Le code n'a pas de variable d'état : il le déduit de quelques mémoires (`_ligneVue`, `_dernierEcart`, `_coteVirage`, `_tempsPerdu`).

**Position de la ligne** : c'est la moyenne des positions des capteurs, pondérée par ce qu'ils mesurent. Le virage est proportionnel à cet écart (`GainLigne`).

**Croisements** : si deux lignes sont visibles, les capteurs voisins forment des groupes. Le robot suit le groupe le plus proche de l'endroit où était sa ligne.

**Vitesse** : elle chute dès que la ligne part de côté, puis remonte doucement. Le robot reste ainsi prudent dans une suite de virages.

## 9. Carte interactive

![Carte](images/carte.jpg)

*La carte avant le départ : la ligne est tracée, le robot attend « Démarrer ».*

### 9.1 Rôles

| Script | Rôle |
|---|---|
| `SidePanel` | boutons, outil actif, démarrer / pause, infos du robot |
| `LineDrawer` | trace la ligne, un segment tous les 2 cm |
| `ObjectSpawner` | pose un objet ou un robot |
| `DeplaceurRobots` | sélection et glisser-déposer d'un robot |
| `FreeCamera` | caméra libre ou qui suit un robot |
| `Pick` | trouve le point ou l'objet sous la souris |
| `Roulement` | freine les objets qui roulent |

### 9.2 Calques de collision

Un calque dit **qui peut détecter quoi** :

| Calque | Nom | Contient | Lu par |
|---|---|---|---|
| 1 | monde | table, rebords, objets, robots | capteurs avant, pose d'objets, clic sur un robot |
| 2 | ligne | segments tracés | capteurs bas |
| 4 | sol | table seule | dessin de ligne, déplacement d'un robot |

Le sol est sur les calques 1 et 4 : on ne peut donc pas tracer une ligne par-dessus un cube.

### 9.3 Poser un robot

```mermaid
sequenceDiagram
    actor U as Utilisateur
    participant P as SidePanel
    participant O as ObjectSpawner
    participant K as Pick
    participant R as Robot
    U->>P: choisit un robot, clique sur Poser
    P->>O: Selection et ConfigRobot
    U->>O: clic sur la table
    O->>K: point sous la souris ?
    K-->>O: position 3D
    O->>R: crée le robot avec sa Config
    O->>R: Chevauche ?
    alt place occupée
        O->>R: suppression
    else place libre
        R-->>U: robot posé
    end
```

### 9.4 Déplacer un robot

```mermaid
stateDiagram-v2
    state "Clic sur un robot" as C
    state "Porté : gelé, sans collision" as P
    [*] --> Repos
    Repos --> C : bouton gauche enfoncé
    C --> Repos : relâché sur place, robot sélectionné
    C --> P : souris déplacée de plus de 6 pixels
    P --> P : molette, tourne de 15°
    P --> Repos : relâché, place libre, déposé
    P --> Repos : relâché, place occupée, retour au départ
```

Cliquer et glisser commencent par le même geste : c'est la distance parcourue par la souris qui les distingue.

### 9.5 Démarrer et pause

« Démarrer » change `Robot.Arret` et gèle ou libère tous les robots du groupe `robots`. Seuls les robots sont gelés, pas les objets. « Replacer » remet chaque robot à son point de départ et ses mesures à zéro.

## 10. Sauvegarde

Un robot correspond à un fichier `user://robots/<nom>.cfg`. Sous Windows, `user://` est le dossier `%APPDATA%\Godot\app_userdata\RobotMaker`.

Extrait d'un fichier :

```text
[robot]

NomRobot="Robot démo"
RoueAvant=0
Capteurs=1
Moteur=1
CouleurChassis=Color(1, 0.5, 0.1, 1)
EchelleLongueur=1.0
mass=1.0
```

- **Quand** : en quittant le constructeur, vers la carte, vers le menu ou en fermant la fenêtre.
- **Format** : `ConfigFile` de Godot, qui garde les types (couleurs, nombres) et reste lisible.
- **Nom** : les caractères interdits (`: / \ ? * " | % < >`) deviennent `_`. Un nom ne peut donc pas écrire hors du dossier.
- **Fichier illisible** : le menu l'indique et désactive le bouton, pour ne pas écraser un autre robot.

## 11. Échelle et physique

**1 unité Godot (u) = 10 cm.**

| Grandeur | Réel | Dans Godot |
|---|---|---|
| Table | 3 m × 6 m | 30 × 60 u |
| Rebords | 10 cm d'épaisseur, environ 20 cm de haut | 1 u, environ 2 u |
| Robot | environ 17 × 28 cm | 1,7 × 2,8 u |
| Gravité | 9,8 m/s² | 98 u/s² |
| Force | 1 N | 10 kg·u/s² |

La gravité doit suivre l'échelle : avec 9,8, les chutes étaient environ 3 fois trop lentes.

| Objet | Masse | Particularité |
|---|---|---|
| Cube, 10 cm | 0,5 kg | glisse (frottement 0,4) |
| Cylindre, 10 × 20 cm | 0,8 kg | roule quand il est couché |
| Balle, 10 cm | 0,1 kg | rebondit et roule |

Godot ne simule pas la résistance au roulement : une balle roulerait sans fin. `Roulement` ajoute un couple opposé à la rotation (coefficient × masse × gravité × rayon).

## 12. Tests et livraison

```mermaid
flowchart LR
    T["Tests MSTest<br/>et manuels"] --> G["Tag Git<br/>v1.0.0"]
    G --> CI["GitHub Actions<br/>export Windows et Linux"]
    CI --> R["Release<br/>GitHub"]
```

Les tests automatiques couvrent les calculs et la configuration des scènes. La physique et l'interface sont vérifiées à la main. Les cas de test et leurs résultats sont dans le [rapport de test](Rapport_de_test.md).

Le fichier `.github/workflows/release.yml` se déclenche quand un tag commençant par `v` est poussé. Il ne lance pas les tests : il faut les lancer avant de créer le tag.

L'installation est expliquée dans le [README](../../README.md), l'utilisation du jeu dans le [guide utilisateur](Guide_utilisateur.md).

## 13. Faire évoluer le projet

**Ajouter un objet à poser**

1. Créer une scène dans `InteractiveMap/Objects/`, avec un `RigidBody3D` à la racine et des enfants `MeshInstance3D` et `CollisionShape3D`.
2. L'ajouter à la liste `Objets` du nœud `SidePanel`, dans `InteractiveMap.tscn`. Son bouton se crée tout seul.

**Ajouter un réglage au robot**

1. Ajouter une propriété `[Export]` dans `Robot.cs` et son nom dans `Reglages`.
2. L'utiliser, par exemple dans `AppliquerChoix`.
3. Dans `constructor_ui.tscn`, copier une ligne avec curseur et mettre le nom de la propriété dans sa métadonnée `reglage`.
4. Compléter la liste du test TU09.

**Ajouter un comportement automatique**

Écrire une méthode qui renvoie (`avance`, `tourne`), comme `Explorer`, et l'appeler dans `CommandeAuto`. Les sécurités s'appliquent sans rien ajouter.

## 14. Limites connues

- Chaque segment de ligne est un nœud : un très long tracé peut ralentir le jeu.
- La ligne et les objets posés ne sont pas sauvegardés : ils disparaissent en quittant la carte.
- La roue avant n'a pas de collision propre : elle est petite et cachée sous le châssis.
- L'évitement ne mémorise rien : le robot n'a pas de carte et ne cherche pas de chemin.
- Un robot ne voit que les obstacles dans l'axe de ses trois rayons : un objet fin entre deux rayons peut lui échapper.

## 15. Glossaire

| Terme | Définition |
|---|---|
| Calque de collision | groupe de corps, qui permet de choisir ce qu'un rayon détecte |
| Conduite différentielle | tourner en donnant une vitesse différente à chaque roue |
| Lancer de rayon (raycast) | recherche du premier corps touché par une ligne invisible |
| Nœud | élément d'une scène Godot |
| Régulateur PI | correction selon l'écart actuel (P) et l'écart accumulé (I) |
| Roue folle | petite roue libre qui pivote dans le sens du déplacement |
| Scène | arbre de nœuds enregistré dans un fichier `.tscn` |
