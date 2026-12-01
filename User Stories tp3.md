User Stories tp3



En tant que joueur je veux être classé selon mon score(ELO) afin d'affronter des adversaires de mon niveau.



&#x09;Tâches:



&#x09;  -Ajouter une propriété int Elo au Player pour sauvegarder le nouveauELO du Player



&#x09;  -Ajouter ou retirer une certaine quantité de ELO aux joueurs à la fin d'une 	  	   partie selon la différence de classement des deux joueurs (plus grande 	  	   différence moins de ELO gagné et perdu)



&#x09;  -Ajouter la classe EloCalculator pour calculer la quantité de ELO a 	  	  	   ajouter/retirer à la fin d'un match



En tant que joueur, je veux pouvoir savoir quel quantité de ELO j'ai gagné ou perdu à la fin d'une partie pour savoir l'impact du match.



&#x09;Tâches:



&#x09;  -Ajouter au EndMatchEvent la propriété ELO.

&#x09;  -Ajouter au pop-up de fin de partie la quantité de ELO.

&#x09;  -Le pop-up affiche -x ELO quand le joueur perd la partie et +x ELO quand le 		   joueur gagne la partie.



En tant que joueur, je veux jouer contre des personne de mon calibre afin de me mettre au défi.

&#x09;

&#x09;Tâches: 

&#x09;

&#x09;  -Ajouter un Background task appelé MatchmakingService qui s'exécute chaque 		   seconde.



&#x09;  -Ajouter un modèle appelé PlayerInfo avec le userId, ELO et temp d'attente du 	   joueur.

&#x09;  -Remplacer UsersReadyForAMatch par PairOfPlayers.



&#x09;  -Changer la méthode LookForWaitingUser par une méthode AddToMatchmaking qui va 	   ajouter le userId et le connectionId à une liste de playerInfo dans le 	   	   MatchmakingService.



&#x09;  -Ajouter la méthode GeneratePairs qui va s'exécuter chaque seconde pour chercher 	   des PairOfPlayers Compatible selon leur niveau et le temps d'attente.



&#x09;  -Créer un groupe SignalR pour envoyé les événents du match au deux joueurs du 	   PairOfPlayers.

&#x09;

