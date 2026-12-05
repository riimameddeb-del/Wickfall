# 🕯️ Wickfall

**Jeu d'action-aventure 2D en vue de dessus, développé sous Unity 6 (C#).**

Vous incarnez un **golem de cire** perdu dans l'obscurité. Votre cire est à la fois votre vie et votre lumière : chaque coup reçu la fait fondre, et votre halo se réduit. Ramassez des gouttes de cire, rallumez les braseros et éliminez les ennemis pour terminer chaque niveau.

> 🚧 **Projet en cours d'amélioration** (examen du module *Animation 2D avancée*, Licence Informatique et Multimédia, SESAME).

<!-- Ajoute ici une capture ou un GIF du jeu, par exemple :
![Aperçu de Wickfall](Docs/apercu.gif)
-->

---

## 🎮 Gameplay

- **La cire comme ressource** : une jauge unique qui sert de points de vie et qui contrôle le rayon de lumière autour du golem (éclairage 2D de l'URP).
- **Gouttes de cire** lumineuses et flottantes, à ramasser pour se soigner.
- **Braseros** : les rallumer recharge la cire et crée un **point de contrôle**.
- **Ennemis** qui détectent le joueur, le poursuivent et l'attaquent au corps à corps.
- **Combat** : coup d'épée et **tir de projectiles**.
- **Objectifs par niveau** : éliminer tous les ennemis et allumer tous les braseros pour gagner.

## ⌨️ Commandes

| Action | Clavier | Manette |
|---|---|---|
| Se déplacer | ZQSD / WASD ou flèches | Stick gauche |
| Coup d'épée | Espace | — |
| Tirer | F | Gâchette droite |
| Pause | Échap | — |

## ✨ Fonctionnalités

- Menu principal : **Jouer**, **Continuer**, **Options** (volume de la musique) et **Quitter**
- Sauvegarde du niveau atteint et bouton **Continuer** (grisé tant qu'il n'y a pas de sauvegarde)
- **Transitions en fondu** entre les scènes
- Écrans de **pause**, de **victoire** et de **défaite**, et passage au niveau suivant
- Animations du golem dans 4 directions (marche, attaque, tir) gérées par l'**Animator**
- Effet de dégâts (clignotement rouge), caméra qui suit le joueur en douceur
- Musique d'ambiance et effets sonores 8 bits

## 🛠️ Technologies

- **Unity 6** (6000.4.3f1), **Universal Render Pipeline 2D** (lumières 2D)
- **C#**, **nouveau Input System** (clavier et manette)
- **Tilemaps**, **Prefabs** (balle, ennemi, goutte de cire), **TextMesh Pro**

## 📂 Structure des scripts

| Script | Rôle |
|---|---|
| `JoueurDeplacement.cs` | Déplacement et animations du golem |
| `JoueurAttaque.cs` | Coup d'épée et zone d'impact |
| `BulletSpawner.cs` | Système de tir (instanciation et direction des balles) |
| `Cire.cs` | Jauge de cire, lumière, dégâts, mort et point de contrôle |
| `Ennemi.cs` | Détection, poursuite et attaque du joueur |
| `Brasero.cs` / `GoutteLueur.cs` / `ObjetCire.cs` | Objets du niveau |
| `GameManager.cs` | Objectifs, pause, victoire / défaite, sauvegarde |
| `MenuPrincipal.cs` | Menu, options et bouton Continuer |
| `FonduScene.cs` | Transitions en fondu entre les scènes |
| `AudioManager.cs` | Musique et effets sonores |
| `CameraSuivi.cs` / `InterfaceCire.cs` | Caméra et interface (barre de cire) |

## 🚀 Améliorations en cours

- [x] Système de tir (Prefab de balle, collisions, destruction)
- [ ] Architecture **client-serveur** avec sauvegarde de la progression dans un fichier **JSON**
- [ ] Interface d'administration (liste des scènes, position / rotation / échelle du joueur)
- [ ] Contrôle de la progression pour empêcher la triche (par exemple passer du niveau 1 au niveau 4)
- [ ] Bouton **Continuer** relié au serveur, qui restaure la scène et la position exacte du joueur

## ▶️ Lancer le projet

1. Cloner le dépôt : `git clone https://github.com/riimameddeb-del/Wickfall.git`
2. L'ouvrir avec **Unity 6000.4.3f1** (ou une version Unity 6 compatible) depuis Unity Hub.
3. Ouvrir la scène `Assets/Scenes/MainMenu.unity` et lancer ▶️.

---

👩‍💻 **Rima Meddeb** · Étudiante en Licence Informatique et Multimédia
[GitHub](https://github.com/riimameddeb-del) · [itch.io](https://riimameddeb-del.itch.io)
