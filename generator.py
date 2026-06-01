import module
import random
import time

# Liste de pseudos (inspirée des grands maîtres d'échecs et d'eSport)
noms_joueurs = [
    "Magnus", "Hikaru", "Faker", "S1mple", "ZywOo", 
    "Serral", "Flash", "Karmine", "Tenz", "Scump", 
    "ImperialHal", "Chovy", "Rekkles", "Garry", "Judit"
]

print("⏳ Création des joueurs en cours...")
ids_joueurs = []

# 1. Création des joueurs
for nom in noms_joueurs:
    resultat = module.add_player(nom)
    if "id" in resultat:
        ids_joueurs.append(resultat["id"])
    else:
        # Si le joueur existe déjà, on récupère son ID depuis la BDD
        conn = module.get_db()
        cursor = conn.cursor()
        cursor.execute("SELECT id FROM players WHERE name = ?", (nom,))
        ids_joueurs.append(cursor.fetchone()['id'])
        conn.close()

print(f"✅ {len(ids_joueurs)} joueurs prêts.")
print("⚔️ Simulation de 150 matchs...")

# 2. Simulation des matchs
# Résultats possibles : 1.0 (Victoire A), 0.0 (Victoire B), 0.5 (Match Nul)
resultats_possibles = [1.0, 0.0, 0.5]
# On donne 40% de chance de victoire à A, 40% à B, et 20% de match nul
poids_resultats = [0.4, 0.4, 0.2] 

for _ in range(150):
    # Choisir 2 joueurs différents au hasard
    j1, j2 = random.sample(ids_joueurs, 2)
    resultat = random.choices(resultats_possibles, weights=poids_resultats)[0]
    
    module.add_match(j1, j2, resultat)

print("🎉 Tournoi simulé avec succès ! Tu peux ouvrir ton Dashboard.")