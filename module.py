import ctypes
import os
import sqlite3

# --- 0. LE CHEMIN ABSOLU INVINCIBLE ---
# Récupère le dossier exact où est rangé ce fichier module.py
BASE_DIR = os.path.dirname(os.path.abspath(__file__))

# --- 1. CONFIGURATION CTYPES ---
# On colle BASE_DIR avec le nom de la DLL
dll_path = os.path.join(BASE_DIR, "calculs.dll")

try:
    calculs = ctypes.CDLL(dll_path)
    # Les argtypes sont DANS le try pour éviter un crash si la DLL est introuvable
    calculs.expected_score.argtypes = [ctypes.c_int, ctypes.c_int]
    calculs.expected_score.restype = ctypes.c_float

    calculs.new_elo.argtypes = [ctypes.c_int, ctypes.c_float, ctypes.c_float, ctypes.c_int]
    calculs.new_elo.restype = ctypes.c_int
except OSError:
    # Fallback : si la DLL C n'est pas là, Python prendra le relais
    calculs = None


# --- 2. WRAPPERS CTYPES ---
def expected_score(elo_a: int, elo_b: int) -> float:
    if calculs is not None:
        return float(calculs.expected_score(elo_a, elo_b))
    
    # Calcul Python pur (sécurité)
    try:
        diff = (elo_b - elo_a) / 400.0
        return 1.0 / (1.0 + 10 ** diff)
    except Exception:
        return 0.5

def new_elo(current: int, expected: float, actual: float, k: int = 32) -> int:
    if calculs is not None:
        return int(calculs.new_elo(current, expected, actual, k))
    
    # Calcul Python pur (sécurité)
    try:
        new_rating = current + k * (actual - expected)
        return int(round(new_rating))
    except Exception:
        return current


# --- 3. LOGIQUE MÉTIER & BASE DE DONNÉES ---
# On colle BASE_DIR avec le dossier 'data' et 'db.sqlite'
DB_PATH = os.path.join(BASE_DIR, 'data', 'db.sqlite')

def get_db():
    conn = sqlite3.connect(DB_PATH)
    conn.row_factory = sqlite3.Row # Permet d'accéder aux colonnes par leur nom (comme un dictionnaire)
    return conn

def add_player(name: str) -> dict:
    conn = get_db()
    cursor = conn.cursor()
    try:
        # L'Elo par défaut est 1200
        cursor.execute("INSERT INTO players (name) VALUES (?)", (name,))
        player_id = cursor.lastrowid
        conn.commit()
        return {"id": player_id, "name": name, "elo": 1200}
    except sqlite3.IntegrityError:
        return {"error": "Ce nom de joueur existe déjà."}
    finally:
        conn.close()

def add_match(player_a_id: int, player_b_id: int, result: float, k: int = 32) -> dict:
    conn = get_db()
    cursor = conn.cursor()
    
    # Récupérer les joueurs
    cursor.execute("SELECT id, name, elo FROM players WHERE id IN (?, ?)", (player_a_id, player_b_id))
    players = {row['id']: dict(row) for row in cursor.fetchall()}
    
    if player_a_id not in players or player_b_id not in players:
        return {"error": "Un ou les deux joueurs n'existent pas."}

    elo_a_before = players[player_a_id]['elo']
    elo_b_before = players[player_b_id]['elo']
    
    # Calculs via la DLL (ou Python si la DLL manque)
    exp_a = expected_score(elo_a_before, elo_b_before)
    exp_b = expected_score(elo_b_before, elo_a_before)
    
    result_b = 1.0 - result
    
    elo_a_after = new_elo(elo_a_before, exp_a, result, k)
    elo_b_after = new_elo(elo_b_before, exp_b, result_b, k)
    
    # Enregistrer le match
    cursor.execute("""
        INSERT INTO matches (player_a_id, player_b_id, result, elo_a_before, elo_a_after, elo_b_before, elo_b_after)
        VALUES (?, ?, ?, ?, ?, ?, ?)
    """, (player_a_id, player_b_id, result, elo_a_before, elo_a_after, elo_b_before, elo_b_after))
    match_id = cursor.lastrowid
    
    # Mettre à jour le score global des joueurs
    cursor.execute("UPDATE players SET elo = ? WHERE id = ?", (elo_a_after, player_a_id))
    cursor.execute("UPDATE players SET elo = ? WHERE id = ?", (elo_b_after, player_b_id))
    
    conn.commit()
    conn.close()
    
    return {
        "id": match_id, "player_a_id": player_a_id, "player_b_id": player_b_id, "result": result,
        "elo_a_before": elo_a_before, "elo_a_after": elo_a_after,
        "elo_b_before": elo_b_before, "elo_b_after": elo_b_after
    }

def get_ranking() -> list:
    conn = get_db()
    cursor = conn.cursor()
    cursor.execute("SELECT id, name, elo FROM players ORDER BY elo DESC")
    ranking = [dict(row) for row in cursor.fetchall()]
    conn.close()
    return ranking

def get_player_history(player_id: int) -> list:
    conn = get_db()
    cursor = conn.cursor()
    # On récupère tous les matchs où le joueur était Joueur A ou Joueur B
    cursor.execute("""
        SELECT * FROM matches 
        WHERE player_a_id = ? OR player_b_id = ?
        ORDER BY id ASC
    """, (player_id, player_id))
    history = [dict(row) for row in cursor.fetchall()]
    conn.close()
    return history

def recalculate_chain() -> int:
    conn = get_db()
    cursor = conn.cursor()
    
    # 1. Remettre tous les joueurs à 1200
    cursor.execute("UPDATE players SET elo = 1200")
    
    # 2. Récupérer tous les matchs dans l'ordre chronologique
    cursor.execute("SELECT id, player_a_id, player_b_id, result FROM matches ORDER BY id ASC")
    matches = cursor.fetchall()
    
    count = 0
    # 3. Rejouer chaque match
    for match in matches:
        # Obtenir les elos mis à jour des joueurs
        cursor.execute("SELECT elo FROM players WHERE id = ?", (match['player_a_id'],))
        elo_a_current = cursor.fetchone()['elo']
        
        cursor.execute("SELECT elo FROM players WHERE id = ?", (match['player_b_id'],))
        elo_b_current = cursor.fetchone()['elo']
        
        exp_a = expected_score(elo_a_current, elo_b_current)
        exp_b = expected_score(elo_b_current, elo_a_current)
        
        elo_a_new = new_elo(elo_a_current, exp_a, match['result'], 32)
        elo_b_new = new_elo(elo_b_current, exp_b, 1.0 - match['result'], 32)
        
        # Mettre à jour l'historique du match avec les nouveaux calculs
        cursor.execute("""
            UPDATE matches 
            SET elo_a_before = ?, elo_a_after = ?, elo_b_before = ?, elo_b_after = ?
            WHERE id = ?
        """, (elo_a_current, elo_a_new, elo_b_current, elo_b_new, match['id']))
        
        # Mettre à jour les joueurs avec les nouveaux calculs
        cursor.execute("UPDATE players SET elo = ? WHERE id = ?", (elo_a_new, match['player_a_id']))
        cursor.execute("UPDATE players SET elo = ? WHERE id = ?", (elo_b_new, match['player_b_id']))
        count += 1
        
    conn.commit()
    conn.close()
    return count