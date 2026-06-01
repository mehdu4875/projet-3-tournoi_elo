const API_URL = 'http://127.0.0.1:5001/api';

let top10ChartInstance = null;
let distributionChartInstance = null;
let evolutionChartInstance = null;

// --- CONFIGURATION GLOBALE CHART.JS (THÈME SOMBRE) ---
Chart.defaults.color = '#a1a1aa'; // Texte gris clair
Chart.defaults.borderColor = '#27272a'; // Grille très sombre
Chart.defaults.font.family = "'Outfit', sans-serif";

async function fetchPlayers() {
    const response = await fetch(`${API_URL}/players`);
    const json = await response.json();
    return json.data;
}

async function fetchRanking() {
    const response = await fetch(`${API_URL}/ranking`);
    const json = await response.json();
    return json.data;
}

async function fetchPlayerHistory(playerId) {
    const response = await fetch(`${API_URL}/players/${playerId}`);
    const json = await response.json();
    return json.data;
}

function drawTop10Chart(rankingData) {
    const top10 = rankingData.slice(0, 10);
    const names = top10.map(p => p.name);
    const elos = top10.map(p => p.elo);

    const ctx = document.getElementById('top10Chart').getContext('2d');
    if (top10ChartInstance) top10ChartInstance.destroy();
    
    // Dégradé doré pour les barres
    let gradient = ctx.createLinearGradient(0, 0, 400, 0);
    gradient.addColorStop(0, 'rgba(212, 175, 55, 0.4)');
    gradient.addColorStop(1, 'rgba(212, 175, 55, 1)');

    top10ChartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: names,
            datasets: [{
                label: 'Score Elo',
                data: elos,
                backgroundColor: gradient,
                borderRadius: 4, // Bords arrondis
                barThickness: 20
            }]
        },
        options: {
            indexAxis: 'y',
            scales: { 
                x: { min: Math.min(...elos) - 50 } // Ajuste la vue dynamiquement
            },
            plugins: { legend: { display: false } } // Cache la légende inutile
        }
    });
}

function drawDistributionChart(playersData) {
    const bins = {};
    playersData.forEach(p => {
        const bin = Math.floor(p.elo / 100) * 100;
        bins[bin] = (bins[bin] || 0) + 1;
    });

    const labels = Object.keys(bins).sort((a, b) => a - b).map(b => `${b} - ${parseInt(b)+99}`);
    const data = Object.keys(bins).sort((a, b) => a - b).map(b => bins[b]);

    const ctx = document.getElementById('distributionChart').getContext('2d');
    if (distributionChartInstance) distributionChartInstance.destroy();

    distributionChartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Joueurs',
                data: data,
                backgroundColor: 'rgba(138, 43, 226, 0.7)', // Violet néon
                borderRadius: 4
            }]
        },
        options: {
            scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } },
            plugins: { legend: { display: false } }
        }
    });
}

async function drawEvolutionChart(playerId) {
    if (!playerId) return;

    const playerData = await fetchPlayerHistory(playerId);
    const history = playerData.history;
    
    const labels = ['Début'];
    const eloData = [1200];
    let currentElo = 1200;

    history.forEach((match, index) => {
        labels.push(`M${index + 1}`);
        if (match.player_a_id == playerId) currentElo = match.elo_a_after;
        else currentElo = match.elo_b_after;
        eloData.push(currentElo);
    });

    const ctx = document.getElementById('evolutionChart').getContext('2d');
    if (evolutionChartInstance) evolutionChartInstance.destroy();

    evolutionChartInstance = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: `Progression de ${playerData.name}`,
                data: eloData,
                borderColor: '#00f0ff', // Cyan néon type Cyberpunk
                backgroundColor: 'rgba(0, 240, 255, 0.1)',
                borderWidth: 3,
                pointBackgroundColor: '#fff',
                pointBorderColor: '#00f0ff',
                pointRadius: 4,
                pointHoverRadius: 6,
                fill: true,
                tension: 0.3 // Courbe fluide
            }]
        },
        options: {
            plugins: { legend: { display: true, labels: { color: '#fff' } } }
        }
    });
}

async function updateDashboard() {
    const ranking = await fetchRanking();
    const players = await fetchPlayers();

    drawTop10Chart(ranking);
    drawDistributionChart(players);

    const select = document.getElementById('playerSelect');
    const currentValue = select.value;
    
    select.innerHTML = '<option value="">-- Choisir un joueur --</option>';
    // On trie les joueurs par ordre alphabétique pour le menu déroulant
    players.sort((a, b) => a.name.localeCompare(b.name)).forEach(p => {
        const option = document.createElement('option');
        option.value = p.id;
        option.textContent = `${p.name} (${p.elo})`; // Affiche aussi l'Elo actuel
        if (p.id == currentValue) option.selected = true;
        select.appendChild(option);
    });

    if (select.value) drawEvolutionChart(select.value);
}

// Initialisation
updateDashboard();

document.getElementById('playerSelect').addEventListener('change', function() {
    drawEvolutionChart(this.value);
});

setInterval(updateDashboard, 30000);