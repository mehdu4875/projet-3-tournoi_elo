import sqlite3
import os

# S'assurer que le dossier 'data' existe avant de créer la base
os.makedirs('data', exist_ok=True)

# On se connecte à la base de données DANS le dossier data
db_path = os.path.join('data', 'db.sqlite')
conn = sqlite3.connect(db_path)

# On lit ton fichier schema.sql et on l'exécute
if os.path.exists('schema.sql'):
    with open('schema.sql', 'r', encoding='utf-8') as f:
        conn.executescript(f.read())
    conn.commit()
    print("Succès : La base de données a été initialisée dans le dossier 'data/' !")
else:
    print("Erreur : Le fichier schema.sql est introuvable.")

conn.close()