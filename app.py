import os

from flask import Flask, request, jsonify, send_from_directory
from flask_cors import CORS
import module

app = Flask(__name__)
CORS(app) # Autorise ton dashboard JS à communiquer avec cette API

# --- UTILITAIRE DE RÉPONSE ---
def format_response(status, data=None, error=None):
    """Génère la structure JSON demandée : {'status': '...', 'data': ...}"""
    if status == "error":
        return jsonify({"status": "error", "data": error})
    return jsonify({"status": "ok", "data": data})

# --- ENDPOINTS JOUEURS ---

@app.route('/api/players', methods=['GET'])
def get_players():
    # Liste des joueurs 
    conn = module.get_db()
    cursor = conn.cursor()
    cursor.execute("SELECT * FROM players")
    players = [dict(row) for row in cursor.fetchall()]
    conn.close()
    return format_response("ok", players), 200

@app.route('/api/players', methods=['POST'])
def create_player():
    # Création (Elo initial 1200) 
    req_data = request.get_json()
    if not req_data or 'name' not in req_data:
        return format_response("error", error="Le nom du joueur est requis"), 400
    
    result = module.add_player(req_data['name'])
    if "error" in result:
        return format_response("error", error=result["error"]), 400 # 400 = Erreur validation [cite: 50]
    
    return format_response("ok", result), 201 # 201 = Création réussie [cite: 50]

@app.route('/api/players/<int:player_id>', methods=['GET'])
def get_player(player_id):
    # Détail + historique 
    conn = module.get_db()
    cursor = conn.cursor()
    cursor.execute("SELECT * FROM players WHERE id = ?", (player_id,))
    row = cursor.fetchone()
    conn.close()
    
    if not row:
        return format_response("error", error="Joueur non trouvé"), 404
        
    player_data = dict(row)
    player_data['history'] = module.get_player_history(player_id)
    return format_response("ok", player_data), 200

@app.route('/api/players/<int:player_id>', methods=['DELETE'])
def delete_player(player_id):
    # Suppression 
    conn = module.get_db()
    cursor = conn.cursor()
    cursor.execute("DELETE FROM players WHERE id = ?", (player_id,))
    changes = conn.total_changes
    conn.commit()
    conn.close()
    
    if changes == 0:
        return format_response("error", error="Joueur non trouvé"), 404
    return format_response("ok", {"deleted_id": player_id}), 200

# --- ENDPOINTS MATCHS ---

@app.route('/api/matches', methods=['GET'])
def get_matches():
    # Liste paginée 
    page = request.args.get('page', 1, type=int)
    limit = request.args.get('limit', 10, type=int)
    offset = (page - 1) * limit
    
    conn = module.get_db()
    cursor = conn.cursor()
    cursor.execute("SELECT * FROM matches ORDER BY date DESC LIMIT ? OFFSET ?", (limit, offset))
    matches = [dict(row) for row in cursor.fetchall()]
    conn.close()
    return format_response("ok", matches), 200

@app.route('/api/matches', methods=['POST'])
def create_match():
    # Création (déclenche calcul Elo) 
    req_data = request.get_json()
    required_fields = ['player_a_id', 'player_b_id', 'result']
    
    if not req_data or not all(f in req_data for f in required_fields):
        return format_response("error", error="Données de match incomplètes"), 400
        
    result = module.add_match(
        req_data['player_a_id'], 
        req_data['player_b_id'], 
        req_data['result'], 
        req_data.get('k', 32)
    )
    
    if "error" in result:
        return format_response("error", error=result["error"]), 400
        
    return format_response("ok", result), 201

# --- ENDPOINTS GLOBAUX ---

@app.route('/api/ranking', methods=['GET'])
def get_ranking():
    # Classement trié 
    return format_response("ok", module.get_ranking()), 200

@app.route('/api/recalculate', methods=['POST'])
def recalculate():
    # Recalcul complet 
    try:
        count = module.recalculate_chain()
        return format_response("ok", {"matches_recalculated": count}), 200
    except Exception as e:
        return format_response("error", error=str(e)), 500 # 500 = Erreur serveur [cite: 50] 

# --- ROUTE POUR AFFICHER LE DASHBOARD WEB ---

@app.route('/dashboard', methods=['GET'])
def serve_dashboard():
    # Envoie le fichier HTML quand le prof tape /dashboard
    BASE_DIR = os.path.dirname(os.path.abspath(__file__))
    return send_from_directory(os.path.join(BASE_DIR, 'templates'), 'dashboard.html')

@app.route('/dashboard.js', methods=['GET'])
def serve_js():
    # Permet au HTML de charger son script Javascript associé
    BASE_DIR = os.path.dirname(os.path.abspath(__file__))
    return send_from_directory(os.path.join(BASE_DIR, 'templates'), 'dashboard.js')


if __name__ == '__main__':
    # Lance le serveur sur le port 5000
    app.run(debug=True, port=5001)