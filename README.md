# Unity Gameplay Sample — Squirell

## Présentation

Squirell est une démonstration technique développée sous Unity,
visant à intégrer plusieurs systèmes de gameplay initialement
développés dans des prototypes indépendants.

La démonstration prend la forme d'un jeu de plateforme et
d'exploration reposant sur une mécanique de poids liée au contenu
de l'inventaire du personnage.

## Démonstration jouable

https://etistyle.itch.io/squirell-sample-game

## Technologies

- Unity 2022.3.62f3
- C#
- Unity Input System
- Git / GitHub
- WebGL

## Principaux systèmes

- Déplacement, saut et gestion de la gravité.
- Machines à états du personnage et des créatures.
- Combat, santé, dégâts et effets de statut.
- Inventaire, collecte et utilisation d'objets.
- Sélection et utilisation d'outils.
- Interactions avec l'environnement et les NPC.
- Système de dialogues et éditeur nodal.
- Système de quête.
- Chargement et déchargement dynamique des scènes.
- Persistance des objets collectés.
- Gestion du clavier et de la manette.
- Interfaces utilisateur et HUD.

## Architecture logicielle

Le projet repose notamment sur les patterns et approches suivants :

- Component Pattern
- State Pattern (FSM)
- Event Channel Pattern
- Strategy Pattern
- Data-Driven Design (partiel)

L'architecture privilégie la composition des comportements,
la séparation des responsabilités et la communication
événementielle entre les systèmes.

## Fonctionnement général de l'architecture

### Inputs et gameplay

Unity Input System → PlayerInputHandler → FSM / GameManager

Les inputs sont centralisés dans le PlayerInputHandler, puis
exploités par la machine à états du personnage ou par le
GameManager selon les actions concernées.

La machine à états sollicite les différents composants du
personnage pour gérer ses comportements.

### Gestion des données

Les ScriptableObjects permettent notamment de centraliser
les paramètres de gameplay, les données des objets et
les contenus des dialogues.

Les composants et managers manipulent également des données
dynamiques propres à l'exécution du jeu.

### Communication entre les systèmes

Émetteur → GameEvent → GameEventListener → Récepteur

Les systèmes communiquent soit par des références directes,
soit par des canaux événementiels reposant sur des
ScriptableObjects.

### Rôle des managers

- **GameManager** : coordination des systèmes de gameplay,
  de la mise en pause, de la gestion des inputs contextuels
  et de la réapparition du personnage.

- **ScreenManager** : centralisation de l'ouverture, de la
  fermeture et de la navigation dans les différentes interfaces.

- **DialogueManager** : exécution des dialogues, navigation
  entre les nœuds et gestion des choix narratifs.

- **QuestManager** : gestion de l'état et de la progression
  de la quête.

- **ItemPersistantManager** : conservation des informations
  relatives aux objets collectés indépendamment du cycle
  de vie des scènes.

### Persistance et chargement des scènes

Les objets collectés sont identifiés par des GUID.
Un registre indépendant du cycle de vie des zones permet
de conserver leur état lors du rechargement des scènes.

## Points d'entrée dans le code

Pour faciliter la lecture du projet :

- `GameManager.cs` : orchestration des principaux états du jeu.
- `PlayerScript.cs` : composition des composants du personnage.
- `PlayerStateMachine.cs` : gestion des états du personnage.
- `ScreenManager.cs` : gestion des interfaces.
- `GameEvent.cs` et `GameEventListener.cs` : communication événementielle.
- `DialogueManager.cs` : exécution des dialogues.
- `DialogueGraphView.cs` : éditeur nodal de dialogues.
- `HealthComponent.cs` et `DeathStrategy.cs` : gestion de la santé
  et des comportements associés à la mort.

## Exécution du projet

1. Cloner le dépôt.
2. Ouvrir le projet avec Unity Hub.
3. Utiliser Unity 2022.3.62f3.
4. Ouvrir la scène principale `InGame`.
5. Lancer le Play Mode.

## État du projet

La démonstration est terminée et jouable.

Ce projet constitue avant tout un exercice de conception
et d'intégration de systèmes. Il ne prétend pas proposer
une architecture définitive ni un jeu commercial abouti.
