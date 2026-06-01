#include <math.h>

// Macro pour exporter les fonctions dans une DLL sous Windows
#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT
#endif

// 1. Calcul scalaire du score espéré
EXPORT float expected_score(int elo_a, int elo_b) {
    return 1.0f / (1.0f + pow(10.0, (elo_b - elo_a) / 400.0));
}

// 2. Calcul scalaire du nouveau score Elo
EXPORT int new_elo(int current, float expected, float actual, int k) {
    // On arrondit au nombre entier le plus proche
    return current + (int)round(k * (actual - expected));
}

// 3. Calcul batch du score espéré (pour le benchmark)
EXPORT void expected_score_batch(int* a, int* b, float* out, int n) {
    for(int i = 0; i < n; i++) {
        out[i] = expected_score(a[i], b[i]);
    }
}

// 4. Calcul batch du nouveau score Elo (pour le benchmark)
EXPORT void new_elo_batch(int* cur, float* exp, float* act, int k, int* out, int n) {
    for(int i = 0; i < n; i++) {
        out[i] = new_elo(cur[i], exp[i], act[i], k);
    }
}