# Guide utilisateur – Robot Maker

Construis ton robot, puis regarde-le rouler sur la table. Ce guide explique comment utiliser le jeu, sans connaissances en programmation.

## Sommaire

1. [Installer et lancer](#1-installer-et-lancer)
2. [Premier robot en 5 étapes](#2-premier-robot-en-5-étapes)
3. [Menu principal](#3-menu-principal)
4. [Construire le robot](#4-construire-le-robot)
5. [Utiliser la carte](#5-utiliser-la-carte)
6. [Commandes](#6-commandes)
7. [Problèmes fréquents](#7-problèmes-fréquents)

## 1. Installer et lancer

Il n'y a pas d'installation : le jeu est dans un fichier zip.

1. Ouvrir la page [Releases](https://github.com/CFPT-ANTEC-PH/2026-27_NeJoNat/releases) du projet.
2. Télécharger le zip de la dernière version qui finit par `-windows` ou `-linux`.
3. Extraire **tout** le zip dans un dossier. Le jeu ne fonctionne pas si on sort seulement le fichier `.exe`.
4. Lancer `RobotMaker.exe` (Windows) ou `RobotMaker.x86_64` (Linux).

Si aucune version n'est proposée, le jeu se lance depuis Godot : voir l'installation dans le [README](../../README.md).

## 2. Premier robot en 5 étapes

Un robot qui suit une ligne :

1. Cliquer sur **Nouveau robot**, écrire un nom, puis **Créer**.
2. Tout en bas du panneau, dans **Capteurs**, choisir **Capteurs bas**.
3. Cliquer sur **Lancer dans la carte**.
4. Cliquer sur **Dessiner**, puis tracer une ligne sur la table avec le clic gauche maintenu. La commencer juste devant le robot.
5. Cliquer sur **Démarrer**.

![Suivi de ligne](images/suivi-ligne.jpg)

*Le robot suit la ligne tout seul.*

## 3. Menu principal

![Menu principal](images/menu.jpg)

| Bouton | Effet |
|---|---|
| **Nouveau robot** | demande un nom, puis ouvre le constructeur |
| **Charger un robot** | affiche les robots sauvegardés |
| **Quitter** | ferme le jeu |

![Nommer le robot](images/nommer-robot.jpg)

*Le nom sert à retrouver le robot plus tard.*

- **Même nom** : si un robot porte déjà ce nom, un message prévient qu'il sera remplacé.
- **Charger** : cliquer sur le nom du robot dans la liste.
- **Supprimer** : cliquer sur **✕**, puis sur **Sûr ?** dans les 3 secondes. La suppression est définitive.

## 4. Construire le robot

![Constructeur](images/constructeur-capteurs-avant.jpg)

*Les réglages sont à gauche, l'aperçu change en direct à droite.*

Les flèches **<** et **>** changent un choix, les curseurs règlent une valeur. Il faut faire défiler le panneau pour voir tous les réglages.

### Châssis

| Réglage | Effet |
|---|---|
| Couleur | couleur de la carrosserie |
| Longueur | allonge le robot vers l'avant |
| Largeur | plus large : plus stable, mais tourne moins vite |
| Masse | plus lourd : plus stable, mais accélère moins bien |

### Roues

| Réglage | Effet |
|---|---|
| Couleur | couleur des deux grandes roues |
| Taille | diamètre des grandes roues |
| Adhérence | trop faible : le robot patine et dérape |
| Roue avant | **Roue folle** : petite roue qui pivote. **Glisseur** : patin qui glisse |

### Moteur

| Réglage | Effet |
|---|---|
| Puissance | **Lent** : précis et fort. **Normal**. **Rapide** : plus dur à contrôler |
| Vitesse de virage | trop haute : virages brusques |
| Pilotage | **Automatique** : le robot décide seul. **Manuel** : on le conduit au clavier |

### Capteurs

![Réglages des capteurs](images/constructeur-reglages-capteurs.jpg)

| Réglage | Effet |
|---|---|
| Type | **Capteurs avant** : le robot évite les obstacles. **Capteurs bas** : il suit une ligne |
| Portée | jusqu'où il voit un obstacle (capteurs avant) |
| Distance d'arrêt | à quelle distance il s'arrête (capteurs avant) |

La sauvegarde est **automatique** quand on clique sur **Lancer dans la carte** ou **Menu**, ou quand on ferme la fenêtre.

## 5. Utiliser la carte

![Carte](images/carte.jpg)

*La table, avec une ligne déjà tracée. Le robot attend le départ.*

### Préparer le terrain

| Action | Comment faire |
|---|---|
| Tracer une ligne | **Dessiner**, puis clic gauche maintenu sur la table |
| Effacer la ligne | **Effacer la ligne** (efface tout le tracé) |
| Poser un objet | **Cube**, **Sphere** ou **Cylindre**, puis clic sur la table |
| Poser un autre robot | choisir un robot dans la liste, **Poser**, puis clic sur la table |
| Tout enlever | **Supprimer les objets et robots posés** (le premier robot reste) |
| Quitter l'outil | touche `Échap`, ou cliquer encore sur le bouton |

L'outil utilisé est écrit en haut du panneau.

### Faire rouler les robots

- **Démarrer** lance tous les robots. Le bouton devient **Pause**.
- **Replacer** remet chaque robot à son point de départ.

![Évitement](images/evitement-contournement.jpg)

*Avec les capteurs avant, le robot contourne les objets.*

### Voir et déplacer un robot

**Cliquer** sur un robot affiche sa vitesse, son temps, la distance parcourue et ce que voient ses capteurs.

- **Suivre** : la caméra suit le robot.
- **Supprimer** : le retire de la carte. Sa sauvegarde est gardée.

**Glisser** un robot avec le clic gauche le déplace. La molette le tourne en même temps. Si la place est occupée, il revient où il était.

### Lire l'état des capteurs

| Affichage | Signification |
|---|---|
| `··#··` | la ligne est au centre |
| `#····` | la ligne est à gauche |
| `+` | le capteur est au bord de la ligne |
| `G — · C 23 cm · D —` | obstacle à 23 cm devant, rien à gauche ni à droite |

La ligne, les objets et les robots posés disparaissent quand on quitte la carte.

## 6. Commandes

Les touches de déplacement sont `W` `A` `S` `D`. Sur un clavier français, ce sont `Z` `Q` `S` `D`, au même endroit.

| Où | Action | Commande |
|---|---|---|
| Constructeur | tourner la vue | glisser avec le clic gauche ou droit |
| Constructeur | zoomer | molette |
| Carte | regarder autour | clic droit maintenu |
| Carte | bouger la caméra | clic droit maintenu + touches de déplacement |
| Carte | monter / descendre | clic droit maintenu + `E` / `Q` (`E` / `A` sur un clavier français) |
| Carte | bouger plus vite | `Shift` en plus |
| Carte | vitesse de la caméra | molette |
| Carte, robot suivi | distance de la caméra | molette |
| Carte | conduire un robot **Manuel** | touches de déplacement, **sans** le clic droit |
| Carte | quitter l'outil | `Échap` |

## 7. Problèmes fréquents

| Problème | Solution |
|---|---|
| Le robot ne bouge pas | cliquer sur **Démarrer**. S'il est en pilotage manuel, utiliser le clavier |
| Le robot ignore la ligne | choisir **Capteurs bas** dans le constructeur, et commencer la ligne juste devant lui |
| Le robot perd la ligne | choisir le moteur **Lent**, ou tracer des virages moins serrés |
| Le robot fonce dans les objets | choisir **Capteurs avant** : les capteurs bas ne voient que la ligne |
| Le robot patine | augmenter l'**Adhérence** |
| Un clic sur la table ne fait rien | vérifier l'outil choisi en haut du panneau. Un robot ne se pose pas sur une place occupée |
| Plusieurs robots bougent ensemble au clavier | normal : tous les robots en pilotage manuel obéissent aux mêmes touches |
| Un robot est marqué « fichier illisible » | sa sauvegarde est abîmée : le supprimer et le recréer |
