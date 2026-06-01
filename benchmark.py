import ctypes
import os
import time
import random

# --- 1. CONFIGURATION CTYPES ---
dll_path = os.path.abspath("calculs.dll")
calculs = ctypes.CDLL(dll_path)

# Signatures Scalaires
calculs.expected_score.argtypes = [ctypes.c_int, ctypes.c_int]
calculs.expected_score.restype = ctypes.c_float
calculs.new_elo.argtypes = [ctypes.c_int, ctypes.c_float, ctypes.c_float, ctypes.c_int]
calculs.new_elo.restype = ctypes.c_int

# Signatures Batch (Pointeurs vers des tableaux)
calculs.expected_score_batch.argtypes = [
    ctypes.POINTER(ctypes.c_int), ctypes.POINTER(ctypes.c_int), 
    ctypes.POINTER(ctypes.c_float), ctypes.c_int
]
calculs.new_elo_batch.argtypes = [
    ctypes.POINTER(ctypes.c_int), ctypes.POINTER(ctypes.c_float), 
    ctypes.POINTER(ctypes.c_float), ctypes.c_int, 
    ctypes.POINTER(ctypes.c_int), ctypes.c_int
]

# --- 2. FONCTIONS PYTHON PUR ---
def expected_score_py(elo_a, elo_b):
    return 1.0 / (1.0 + 10.0 ** ((elo_b - elo_a) / 400.0))

def new_elo_py(current, expected, actual, k=32):
    return current + round(k * (actual - expected))

# --- 3. PRÉPARATION DES DONNÉES ---
N = 1_000_000 # 1 Million de matchs !
print(f"⚙️ Génération de {N} matchs aléatoires pour le benchmark...")

elo_a_list = [random.randint(1000, 2000) for _ in range(N)]
elo_b_list = [random.randint(1000, 2000) for _ in range(N)]
results_list = [random.choice([0.0, 0.5, 1.0]) for _ in range(N)]

print("🚀 Lancement du Benchmark...\n")

# --- SCÉNARIO 1 : PYTHON PUR ---
start_time = time.perf_counter()
for i in range(N):
    exp = expected_score_py(elo_a_list[i], elo_b_list[i])
    new_elo_py(elo_a_list[i], exp, results_list[i])
time_python = time.perf_counter() - start_time
print(f"1️⃣ Python pur        : {time_python:.4f} secondes")


# --- SCÉNARIO 2 : CTYPES SCALAIRE ---
start_time = time.perf_counter()
for i in range(N):
    exp = calculs.expected_score(elo_a_list[i], elo_b_list[i])
    calculs.new_elo(elo_a_list[i], exp, results_list[i], 32)
time_scalaire = time.perf_counter() - start_time
print(f"2️⃣ Ctypes (Scalaire) : {time_scalaire:.4f} secondes")


# --- SCÉNARIO 3 : CTYPES BATCH ---
# Il faut convertir nos listes Python en vrais tableaux C (Array)
IntArray = ctypes.c_int * N
FloatArray = ctypes.c_float * N

arr_a = IntArray(*elo_a_list)
arr_b = IntArray(*elo_b_list)
arr_res = FloatArray(*results_list)
arr_exp = FloatArray()
arr_out = IntArray()

start_time = time.perf_counter()
# Un seul appel pour tout calculer !
calculs.expected_score_batch(arr_a, arr_b, arr_exp, N)
calculs.new_elo_batch(arr_a, arr_exp, arr_res, 32, arr_out, N)
time_batch = time.perf_counter() - start_time
print(f"3️⃣ Ctypes (Batch)    : {time_batch:.4f} secondes")

# --- RÉSULTATS ---
print("\n📊 --- CONCLUSION ---")
print(f"Le calcul Batch est {time_python / time_batch:.1f}x plus rapide que Python pur.")
print(f"Le calcul Batch est {time_scalaire / time_batch:.1f}x plus rapide que le Scalaire C.")