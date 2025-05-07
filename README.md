# Lundi 05 Mai 2025
Prévu Aujourd'hui:
    Aujourd'hui en arrivant à 7:45 je prévoit de faire la planification entière, le Backlog, ainsi que les scénarios de tests

Fait Aujourd'hui:
    Aujourd'hui je suis arrivé en classe à 7:45.
    À 8:05 je commence à lire l'énoncé TPI reçu par email.
    - 8:50 : J'ai terminé de lire l'énoncé TPI et j'envoie aux experts et à mon formateur que je l'ai bien lù. 
    - 8:56 : Je commence maintenant le planning prévisionnel.
    - 9:12 : Je viens de me rendre compte que je devrait commencer avec le Backlog et ensuite la planification plutôt que l'inverse. Je commence donc le Backlog
    - 9:40 : Je décide de ne pas prendre la pause afin d'arriver aux 7 heures tous les jours. Je suis toujours sur le Backlog
    - 10:23 : J'ai presque fini le Backlog, je suis à 19 User Stories.
    - 10:34 : J'ai fini le Backlog avec 24 User Stories. Je reprends donc le planning
    - 11:40 : Je prends ma pause de midi.
    - 12:15 : Je suis de retour en classe, je m'attaque au planning de nouveau
    - 13:31 : J'ai presque fini le planning, je m'attaque à créer un Trello.
    - 14:21 : Je prends une petite pause afin de boire
    - 14:32 : Je suis de nouveau en classe
    - 14:39 : J'ai fini Trello
    - 14:54 : Après avoir parlé avec M. Garchery, j'attaque les scénarios de tests.
    - 15:51 : J'ai fini les scénarios de tests. Je fini le planning avant de l'envoyer
    - 16:11 : J'ai envoyé la planification prévisionnelle
À faire demain:
    Demain je compte terminer les scénarios de tests, coder la classe pour lire les fichiers XML, commencé le code pour la map et faire un peu de documentation


# Mardi 06 Mai 2025

Aujourd'hui je prévoit de continuer ce que je n'avais pas fini hier, ce matin, donc finir les scénarios de tests. 
Ensuite je compte créer le repository sur Github, puis créer la base du projet. Je vais ensuite faire les tâches prévues dans la planification.

- 8:05 : Je me remet sur les scénarios de tests
- 8:11 : Il y a un problème avec les projets Monogame qui ne se lancent pas, je cherche une solution
- 8:20 : J'ai trouvé qu'il faut passer de version monogame 3.8.3 à 3.8.1.303
- 8:27 : Je reviens sur les scénarios de tests, ils sont presque fini.
- 8:34 : J'ai fini les scénarios de tests. Je vais maintenant créer le Github.
- 8:37 : J'ai créé le Github, je vais le git clone
- 8:40 : J'ai passé de version Monogame 3.8.3 à 3.8.1.303
- 8:53 : Je compte maintenant créer la classe pour lire les fichiers XML.
- 9:07 : Après avoir regardé en ligne des exemple et avoir mieux réfléchi, je ne pense pas qu'une classe pour parser les fichiers XML soit utile. Je m'attaque à directement créer la map
- 9:21 : J'ai créé une petite image pour la base.
- 9:37 : J'ai fini de créer le fichier XML pour la map. J'ai commencé par utiliser Tiled, avec un export en XML, mais un champ était avec encoding csv. J'ai réussi à trouvé une manière de créer un fichier avec très peu de données redondantes.
- 9:43 : Je compte importer une librairie qui implémente l'algorithme A*, un algorithme de pathfinding. Avec cet algorithme, je vais construire le chemin avec les points qui sont donné dans le fichier XML. Le chemin aura une texture de sable et tout le reste dans une zone en 30x20 sera une texture d'herbe.
- 10:24 : J'ai créé 2 classes pour mes besoins. J'arrive à lire le fichier correctement et suis entrain de créer la map sur le jeu.
- 10:35 : Il y a quelques bugs avec le pathfinding
- 10:38 : Bug trouvé, j'avais accidentellement mis toutes les cases bloquées.
- 11:00 : Décidé d'enlever la taille de chaque Tile du fichier XML pour faciliter le code.
- 11:11 : J'ai réussi à afficher la map, sans afficher la base, reste plus qu'à afficher la base
- 11:27 : La map s'affiche sur l'écran à la bonne taille, avec la base.
- 11:32 : Après avoir mis à jour le planning effectif, je prends ma pause de midi, et je compte m'occuper des ennemis après la pause.
- 12:09 : Revenu en classe. Un peu de doc technique
- 13:15 : Retour au code.  Je commence à coder les vagues d'ennemis
- 13:34 : Je crée le fichier xml d'un ennemi
- 13:37 : Je crée une méthode globale afin de trouver le bon chemin.
- 13:59 : Je crée le fichier xml d'une vague
- 14:10 : Quelques erreurs quand j'essaye de lire le fichier XML des ennemis.
- 14:16 : J'ai changé le fichier XML des ennemis afin de régler le problème.
- 14:30 : Un ennemi apparait qui suit le chemin.
- 14:53 : Les vagues sont finies.
- 14:58 : Mis à jour les tests.
- 15:06 : Passé le jeu en 1440 par 960
- 15:10 : Je commence à coder les tours, je vais commencer par pauser le jeu.
- 15:19 : Le jeu est en pause
- 15:20 : Petite Pause
- 15:30 : Retour en classe
- 15:34 : Je compte prendre une pause de 30 minutes au total, vu que je suis arrivé à midi à 12:10, et ai travaillé jusqu'à la fin de la pause (12:40), cela me donne 30 minutes de pause possible, je reprendrai donc à 15:50
- 15:50 : Je reprends sur la documentation.
- 16:08 : J'ai déplacé ma documentation de Google Docs à Word, pour avoir plus d'options

Demain je compte travailler à fond sur l'ajout des tours, avec le drag and drop.  Je compte aussi avancer sur la documentation technique.

# Mercredi 07 Mai 2025

Aujourd'hui je compte finir la partie de la documentation sur laquelle je travaillais hier. Je travaillerais ensuite sur le code pour ajouter une tour dans le jeu. Si j'arrive à terminer assez rapidement j'alternerai avec la documentation et le code.

- 8:05 : Après avoir ouvert la documentation, je continue d'écrire ce que j'avais laissé hier après-midi.
- 8:50 : Lors de la révision de la documentation, j'ai décidé d'enlever la tâche S25 (Lecture des fichiers XML) du Backlog, comme je l'avais déjà enlevé de la planification effective.
- 9:00 : J'ai fini de transférer le document à Word.
- 9:03 : Je me remet au code, je vais essayer de créer un menu pour les tours.
- 9:06 : Je crée une classe pour le menu des tours.
- 9:32 : J'ai réussi à afficher le menu avec des placeholders pour les tours. Je travaille maintenant sur le drag and drop.
- 9:41 : J'ai réussi à faire du drag and drop avec un élément du menu.
- 9:44 : J'ai centré l'élément sur le curseur.
- 9:46 : Je change de tâche pour faire le changement de tour (Pour ajouter la tour il faudra créer une tour (pas encore fait))
- 9:54 : Le changement de tour est fait.
- 9:55 : Je vais maintenant coder une tour pour pouvoir finir l'ajout de tour.
- 10:16 : Je crée un fichier XML pour une tour.
- 10:31 : Fait que poser une tour permet au jeu de continuer.
- 10:49 : J'ai réussi à poser une tour sur la bonne case.
- 10:51 : Je vais maintenant ajouter des projectiles. Je commence par le fichier XML.

# Jeudi 08 Mai 2025

# Lundi 12 Mai 2025

# Mardi 13 Mai 2025

# Mercredi 14 Mai 2025

# Jeudi 15 Mai 2025

# Lundi 19 Mai 2025

# Mardi 20 Mai 2025

# Mercredi 21 Mai 2025

# Jeudi 22 Mai 2025
