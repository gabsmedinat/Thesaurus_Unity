## Projet : Thesaurus
Bienvenue dans l'équipe ! Ce projet est développé sous Unity. Pour éviter les problèmes de fichiers volumineux ou de liens brisés, merci de suivre attentivement ces étapes pour cloner et configurer le projet sur votre machine.

# 🛠 Prérequis
Unity Hub : Installé sur votre poste.

Git : Installé et configuré.

Version d'Unity : Assurez-vous d'avoir la version requise par le projet (Unity Hub vous proposera de l'installer si elle manque).

# 📥 1. Cloner le dépôt
Ouvrez votre terminal (ou Git Bash) et exécutez la commande suivante :

Bash
git clone https://github.com/gabsmedinat/Thesaurus_Unity.git
# 🚀 2. Ouvrir le projet
Lancez Unity Hub.

Cliquez sur le bouton Add (ou la flèche à côté) et choisissez Add project from disk.

Naviguez vers le dossier où vous avez cloné le dépôt et sélectionnez le dossier racine Thesaurus.

Note importante : Lors de la première ouverture, Unity prendra quelques minutes pour l'importation. C'est normal : le dossier Library est ignoré par Git pour économiser de l'espace, et Unity est en train de le régénérer localement.

# ⚠️ Règles de collaboration
Ne supprimez jamais les fichiers .meta : Chaque asset possède un fichier .meta associé. Si ces fichiers sont supprimés ou non poussés sur Git, les liens entre nos prefabs seront brisés.

Travaillez avec des Prefabs : Pour éviter les conflits de fusion (merge conflicts) dans la scène principale, privilégiez la création de Prefabs pour vos tâches spécifiques.

Fichiers ignorés : Un fichier .gitignore est déjà en place. Ne forcez jamais l'ajout des dossiers Library/, Temp/ ou Logs/ dans le dépôt.