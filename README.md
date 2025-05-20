# Lundi 05 Mai 2025
Prévu Aujourd'hui:
    Aujourd'hui en arrivant à 7:45 je prévoit de faire la planification entière, le Backlog, ainsi que les scénarios de tests

Fait Aujourd'hui:
Aujourd'hui je suis arrivé en classe à 7:45.
    
- 8:05 : je commence à lire l'énoncé TPI reçu par email.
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
- 11:02 : Après une révision du planning effectif, je vais maintenant créer la classe des projectiles
- 11:19 : Fini de créer la classe des projectiles, modifié le fichier de la tesla (sulfateuse)
- 11:23 : Les projectiles se tirent.
- 11:40 : Je prends ma pause de midi.
- 12:34 : Retour en classe. Temps de coder la détection d'ennemi
- 12:42 : La tour tire seulement si elle détecte les ennemis. Je vais maintenant coder les dégâts sur les ennemis
- 12:50 : J'ajoute une balise de dégâts au fichier XML de la tesla. Je code la feature que le projectile disparaisse quand-il touche un ennemi ou la bordure d'écran.
- 12:57 : Les ennemis meurt lorsqu'ils perdent tous leurs HP, les balles disparaissent quand-elles touchent une bordure d'écran ou un ennemi. Je vais ajouter les points maintenant.
- 13:07 : Les points sont affichés en haut à droite. Chaque ennemi tué donne 1 point. Les points sont basé sur le score (points = score % 5)
- 13:11 : Après avoir modifié le planning effectif, j'ajoute la détection des 5 points pour ajouter de nouvelles tours.
- 13:13 : Quelques bugs d'affichage lors de la deuxième tour. Au lieu d'ajouter une deuxième tour, cela déplace la première tour et ne tire plus.
- 13:30 : Les bugs sont réglés, il est possible de poser plus de tours, qui font des dégâts.
- 13:32 : Je vais rendre quelques choses plus agréable à utiliser vu que je suis en avance.
- 13:34 : J'ai corrigé le fait que les tours se plaçaient toujours en haut à gauche en changeant la division en int avec un `Math.Round()`. Je vais maintenant m'assurer que l'on ne puisse pas poser une tour sur le chemin.
- 13:41 : On ne peut pas poser de tour sur le chemin maintenant.
- 13:48 : Je vais ajouter la tour de sniper. Je commence avec le fichier XML.
- 13:49 : Je crée la classe maintenant.
- 14:07 : Fini d'ajouter la classe du sniper
- 14:16 : Petite pause. 
- 14:28 : Retour en classe. Quelques bugs avec le sniper, la rotation ne marche pas correctement.
- 15:08 : Le sniper marche. La rotation est lente mais il tire au bonne endroit et suit correctement.
- 15:10 : Je vais ajouter 10% de vitesse et 1 HP en plus par vague.
- 15:19 : Je vais ajouter l'affichages des PV de la base.
- 15:37 : Ajouté un champ au fichier XML d'ennemis. Ajouté les PV de la base à la classe déjà créée.
- 15:39 : La base prends des dégâts.
- 15:45 : Je continue la documentation.

Demain je compte ajouter le menu de Game Over, la barre des HP des ennemis, le gain d'HP pour la base, et peut-être la musique. Je compte ensuite travailler plus sur la documentation.
# Jeudi 08 Mai 2025
Aujourd'hui je vais ajouter quelques simples fonctionnalités dans le jeu, et je vais essayer de continuer la documentation.

- 8:02 : Je me met à travailler.
- 8:21 : Petits problèmes avec Word, réglés.
- 9:28 : Retour au code, je vais coder le menu de game over.
- 9:48 : Ajouté un menu de game over.
- 9:51 : Retour à la documentation
- 10:31 : Je continue l'analyse organique
- 10:45 : Pause sur la documentation, retour au code. Ajout de la barre d'hp au dessus des ennemis
- 10:57 : Les textures pour la barre d'hp sont faites.
- 11:16 : Les bars d'hp sont ajoutées.
- 11:24 : Je vais ajouter l'ajout de pv à la base.
- 11:27 : PV ajoutés.
- 11:29 : Recherche d'une musique à ajouter au jeu.
- 11:38 : Musique trouvée
- 11:40 : Pause de midi
- 12:10 : Retour en classe
- 12:13 : La musique se joue.
- 12:16 : Je vais maintenant coder la fin de partie avec la touche ESC
- 12:22 : Le retour au menu marche bien.
- 12:23 : Je vais ajouter les sprites animés.
- 13:12 : Les sprites sont trop grands.
- 13:22 : Animation de déplacement terminée
- 13:38 : Animation de mort terminée
- 13:42 : Création des sprites des tours
- 14:16 : Petite pause.
- 14:31 : Retour en classe
- 14:33 : Je crée une texture pour la tour sniper
- 14:36 : Sniper top créé
- 14:41 : Créé 3 textures pour la base du sniper
- 15:06 : Animation du sniper terminée.
- 15:08 : Je vais prendre une pause de 15 minutes jusqu'à 15:23 pour passer le temps pris à midi.
- 15:23 : Je vais faire que l'on ne puisse pas poser deux tours au même endroit.
- 15:27 : Terminé. Je vais maintenant ajouter le son de mort.
- 15:35 : Créé un son de mort pour les ennemis sur https://sfxr.me/
- 15:36 : Je vais ajouter ce son dans le jeu.
- 15:40 : Le son est ajouté et marche.
- 15:42 : Je vais créer plus de sons et les ajouter
- 15:52 : Créé un son de sniper et un son de level up
- 15:56 : Les tests sont mis à jour
- 16:00 : Les deux sons sont ajoutés.

Aujourd'hui j'ai un peu avancé sur la documentation technique, et j'ai mis le jeu plus au propre. Le jeu est presque terminé.

Lundi prochain je compte finir le jeu en ajoutant le score, le temps de jeu et un bouton pour revenir au menu dans la scène de Game Over, ainsi que d'ajouter les meilleurs scores. J'avancerai ensuite sur la documentation.

# Lundi 12 Mai 2025

Aujourd'hui, comme tâche sur le jeu, il ne me manque que d'afficher le score de fin, le meilleur score ainsi que la durée de jeu. Après ça j'avancerai sur la documentation et j'améliorerai peut-être le code.

- 8:05 : Je commence à travailler sur la doc
- 8:52 : Je continue sur l'analyse organique
- 9:45 : Après avoir fait 1h40 de documentation je vais coder les dernières fonctionnalités.
- 9:55 : Ajout du score dans le menu de Game Over.
- 10:05 : Ajout du temps de jeu. 
- 10:09 : Je vais maintenant ajouter un bouton dans le menu de game over pour revenir au menu.
- 10:18 : bouton ajouté
- 10:24 : J'ajoute une verification des paramètres XML pour les ennemis.
- 10:29 : elle marche.
- 10:31 : Je vais ajouter le meilleur score
- 10:35 : j'ai créé le fichier
- 10:45 : Fini d'ajouter le meilleur score
- 10:48 : Retour à la documentation
- 11:38 : Pause de midi
- 12:38 : Retour au PC
- 12:44 : Fini l'analyse organique
- 13:50 : Fait un diagramme de classe final et le chemin de l'application.
- 13:52 : Je vais faire le glossaire.
- 14:07 : Création d'une image de menu.
- 14:15 : Pause
- 14:25 : Retour en classe
- 14:41 : Fini l'image de background, je l'ajoute au jeu maintenant
- 14:52 : Ajouté une image de fond
- 14:56 : Changé un peu l'affichage du menu
- 15:30 : je crée le manuel utilisateur
- 16:05 : Je sauvegarde tout et j'éteint le PC

Aujourd'hui j'ai travaillé sur la documentation pour une bonne partie, et j'ai fini les tâches du planning pour le code.

Demain je compte avancer entièrement sur la documentation et peut-être faire un peu de design pour l'application
# Mardi 13 Mai 2025

Aujourd'hui je vais avancer la documentation technique et le manuel utilisateur
- 8:05 : J'avance sur le manuel utilisateur.
- 8:27 : Je fais l'installation de l'environnement 
- 8:45 : Je viens de me rendre compte qu'il manque quelque chose dans le jeu, je vais coder un indicateur lorsqu'on pose une tour.
- 8:55 : Indicateur ajouté
- 9:16 : Je suis entrain de polir ma documentation technique
- 10:31 : Fini de faire la page de garde. 
- 11:18 : J'ai mis à jour la planification et créé un glossaire
- 11:35 : Je prend ma pause de midi
- 12:41 : Fin de la pause
- 13:11 : Création d'un nouveau son pour une tour (Le son déjà créé pose des problèmes)
- 13:54 : Ajout du nouveau son
- 14:52 : Je continue le manuel Utilisateur.
- 16:03 : Je sauvegarde tout.

Aujourd'hui j'ai fait beaucoup de polissage, en créant une icône, en faisant une page de garde et en changeant le son. 

Demain je compte juste travailler sur la documentation technique


# Mercredi 14 Mai 2025

Aujourd'hui je compte travailler sur la documentation technique pour ajouter quelques choses

- 8:05 : Je vais ajouter l'analyse fonctionnelle
- 8:45 : Fini l'analyse fonctionnelle
- 9:13 : Fait que l'utilisateur obtienne les points lorsqu'un ennemi meurt et pas à la fin de l'animation
- 9:40 : Je prends une pause jusqu'à 10:05
- 10:12 : Je continue la documentation technique
- 11:12 : Je viens de faire une analyse de la documentation technique avec Mme Moro pour voir ce que je peux améliorer.
- 11:27 : Je vais reformuler la description du projet
- 12:27 : Je vais ajouter les sauvegardes.
- 12:42 : Elles sont ajoutées
- 12:45 : Je vais ajouter l'arborescence des fichiers
- 12:57 : Arborescence ajoutée
- 13:08 : Je sauvegarde le PC avant la coupure de courant.
- 15:06 : Je vais ajouter le lien au github
- 15:34 : Source ajoutée
- 15:37 : Je vais relire le code pour enlever/refactoriser ce qui n'est pas nécessaire
- 15:40 : Changé pour qu'on ne puisse pas cliquer sur les boutons lorsque la fenêtre n'est pas active
- 15:47 : Fait de même avec le menu des tours
- 16:06 : Je refactorise le code
- 16:17 : Je vais voir le projet des techniciens.
- 16:22 : Je suis de retour en classe et je continue à refactoriser le code

Aujourd'hui j'ai avancé la documentation et ai un peu amélioré le code.

Demain je compte continuer à refactoriser le code, et ajouter plus de choses dans la documentation technique

# Jeudi 15 Mai 2025

Aujourd'hui je vais polir la documentation technique et refactoriser le code.

- 8:10 : Je vais continuer à refactoriser le code
- 8:44 : Je vais essayer d'expliquer l'algorithme A star dans la documentation
- 9:24 : Je continue l'explication
- 10:04 : Je fais un diagramme pour mieux expliquer
- 11:05 : J'ai fini les diagrammes
- 11:09 : Je vais chercher des liens pour l'explication de l'algorithme
- 11:13 : Je modifie le texte de la méthodologie
- 11:25 : Je change l'explication
- 11:39 : Je prend ma pause de midi
- 12:29 : Retour en classe  
- 12:49 : Je continue à refactoriser le code
- 13:16 : Je vais mettre à jour l'analyse organique
- 13:56 : Je suis encore sur l'analyse organique
- 14:00 : Fini de mettre à jour l'analyse organique
- 14:01 : Visite avec M. Leguojeu.
- 14:08 : Visite terminée
- 14:15 : Je vais finir de revoir le code
- 15:03 : Je continue le manuel utilisateur
- 16:05 : Je sauvegarde tout.

Aujourd'hui j'ai bien avancé sur la documentation technique avec l'explication de l'algorithme, j'ai aussi pas mal refactorisé le code.

Lundi prochain je compte avancer la documentation technique et finir le manuel utilisateur.
# Lundi 19 Mai 2025

Aujourd'hui je vais changer la documentation technique comme indiqué par la correction reçu Vendredi. J'avancerai ensuite la doc technique et le manuel utilisateur

- 8:05 : Je lis la correction
- 8:12 : J'améliore la documentation
- 8:19 : Je crée le graph du cycle de vie du jeu.
- 8:33 : Graph créé
- 8:40 : Cycle de vie créé
- 8:55 : Je met à jour l'explication de l'algorithme
- 9:08 : Fini une partie de la conclusion
- 9:18 : Je finis le manuel utilisateur
- 9:45 : Fini le manuel utilisateur
- 10:27 : Conclusion finie.
- 11:38 : Pause de midi
- 12:15 : Retour en classe.
- 12:20 : Je commence le résumé TPI
- 13:01 : Fini le résumé du TPI.
- 13:10 : Je continue de prendre en compte les corrections sur la version intermédiaire de la documentation technique.
- 14:15 : Je prends une petite pause.
- 14:32 : Je reviens en classe. Continue la correction.
- 15:24 : Je sauvegarde la version finale de mon projet avant d'ajouter des améliorations
- 15:55 : J'ai ajouté une amélioration, je vais push
- 16:10 : J'ai tout sauvegardé, je vais éteindre le PC

Aujourd'hui j'ai bien complété la documentation technique. J'ai ajouté une conclusion, et je fais le résumé du TPI. J'ai aussi fini le manuel utilisateur et j'ai créé une nouvelle branche pour les possibles améliorations et y ai déjà ajouté une fonctionnalité.

Demain je compte parler avec M. Garchery et ajouter des fonctionnalités pour améliorer le jeu.
# Mardi 20 Mai 2025
Aujourd'hui je compte avancer sur le code et ajouter de nouvelles fonctionnalités.

- 8:10 : Je vais ajouter un système de monnaie dans le jeu.
- 8:18 : J'ai ajouté un système de monnaie.
- 8:45 : J'ai ajouté un menu lorsqu'on clic sur une tour
- 8:58 : Ajouté un bouton dans le menu
- 9:07 : Ajouté une amélioration
- 9:20 : Je vais rendre l'amélioration plus agréable
- 9:22 : Je change le fait que l'on puisse améliorer sans assez d'argent
- 9:40 : Je prend une pause
- 10:05 : Je vais faire que le jeu ne pause pas lors d'un level-up
- 10:13 : Fini
- 10:51 : Je change les valeurs pour rendre le jeu plus difficile
- 11:01 : Je vais enlever les niveaux
- 11:25 : J'ai ajouté un coût pour ajouter une tour
- 11:40 : Pause de midi
- 12:42 : Je vais ajouter une vitesse maximale
- 12:46 : Je vais centrer les ennemis
- 12:51 : Je vais ajouter une animation dans le menu
- 13:17 : Animation terminée
- 13:25 : Je vais faire un menu hamburger dans le jeu pour acheter des tours
- 14:12 : J'ai ajouté un menu avec un bouton pour ajouter une tour, et j'ai changé le fait que le menu s'affiche lors d'un level up en donnant de la monnaie en échange

# Mercredi 21 Mai 2025

# Jeudi 22 Mai 2025
