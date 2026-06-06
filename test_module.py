import pytest
import sqlite3
import os
import module # Importe ton fichier module.py

# --- FIXTURE: Base de données temporaire pour les tests ---
@pytest.fixture(autouse=True)
def setup_test_db():
    # On modifie le chemin pour ne pas casser ta vraie BDD
    module.DB_PATH = 'test_db.sqlite'
    
    # Création du schéma SQL
    conn = sqlite3.connect(module.DB_PATH)
    with open('schema.sql', 'r') as f:
        conn.executescript(f.read())
    conn.commit()
    conn.close()
    
    yield # Les tests s'exécutent ici
    
    # Nettoyage après les tests
    if os.path.exists(module.DB_PATH):
        os.remove(module.DB_PATH)


# --- LES 10 TESTS DEMANDÉS ---

def test_expected_score_equal_elos():
    # 1. joueurs égaux -> 0.5
    assert round(module.expected_score(1200, 1200), 2) == 0.50

def test_expected_score_400_diff():
    # 2. différence 400 favori = 0.909
    assert round(module.expected_score(1600, 1200), 3) == 0.909

def test_expected_score_symmetry():
    # 3. E_a + E_b = 1.0
    ea = module.expected_score(1350, 1200)
    eb = module.expected_score(1200, 1350)
    assert round(ea + eb, 5) == 1.0

def test_new_elo_win_gain_positive():
    # 4. test_new_elo_win_gain_positive
    current = 1200
    expected = 0.5
    actual = 1.0 # Victoire
    assert module.new_elo(current, expected, actual) > current

def test_new_elo_loss_loses_points():
    # 5. test_new_elo_loss_loses_points
    current = 1200
    expected = 0.5
    actual = 0.0 # Défaite
    assert module.new_elo(current, expected, actual) < current

def test_new_elo_draw_balanced_pair():
    # 6. test_new_elo_draw_balanced_pair (Elo inchangé si résultat = attente)
    current = 1200
    expected = 0.5
    actual = 0.5 # Nul
    assert module.new_elo(current, expected, actual) == current

def test_add_match_updates_both_elos():
    # 7. test_add_match_updates_both_elos
    p1 = module.add_player("Alice")
    p2 = module.add_player("Bob")
    match = module.add_match(p1['id'], p2['id'], 1.0)
    assert match['elo_a_after'] > 1200
    assert match['elo_b_after'] < 1200

def test_ranking_sorted_desc():
    # 8. test_ranking_sorted_desc
    p1 = module.add_player("Charlie")
    p2 = module.add_player("David")
    module.add_match(p1['id'], p2['id'], 1.0) # Charlie gagne
    
    ranking = module.get_ranking()
    assert ranking[0]['name'] == "Charlie" # Le premier a le plus haut Elo
    assert ranking[0]['elo'] > ranking[1]['elo']

def test_history_returns_player_matches():
    # 9. test_history_returns_player_matches
    p1 = module.add_player("Eve")
    p2 = module.add_player("Frank")
    module.add_match(p1['id'], p2['id'], 0.5)
    
    history = module.get_player_history(p1['id'])
    assert len(history) == 1
    assert history[0]['player_a_id'] == p1['id'] or history[0]['player_b_id'] == p1['id']

def test_recalculate_chain_idempotent():
    # 10. test_recalculate_chain_idempotent
    p1 = module.add_player("Grace")
    p2 = module.add_player("Heidi")
    module.add_match(p1['id'], p2['id'], 1.0)
    
    ranking_before = module.get_ranking()
    module.recalculate_chain()
    ranking_after = module.get_ranking()
    
    # Le classement doit être exactement le même après un recalcul total
    assert ranking_before == ranking_after

if __name__ == '__main__':
    pytest.main(["-v"])