using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Projet3
{
    public static class ApiClient
    {
        private static readonly HttpClient client = new HttpClient();
        private const string BaseUrl = "http://127.0.0.1:5001/api";

        private static readonly JsonSerializerOptions options = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true 
        };

        public static async Task<List<Player>> GetRankingAsync()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync($"{BaseUrl}/ranking");
                response.EnsureSuccessStatusCode();
                
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<Player>>>(responseBody, options);
                
                return apiResponse.data;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erreur de connexion à l'API : " + ex.Message);
                return new List<Player>();
            }
        }
        // 1. Récupérer la liste des joueurs (pour les menus déroulants)
        public static async Task<List<Player>> GetPlayersAsync()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync($"{BaseUrl}/players");
                response.EnsureSuccessStatusCode();
                
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<Player>>>(responseBody, options);
                
                return apiResponse.data;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erreur API : " + ex.Message);
                return new List<Player>();
            }
        }

        // 2. Envoyer un nouveau match à l'API
        public static async Task<bool> CreateMatchAsync(int playerAId, int playerBId, double result, int k = 32)
        {
            try
            {
                // On crée un objet anonyme qui correspond à ce que Flask attend
                var matchData = new 
                { 
                    player_a_id = playerAId, 
                    player_b_id = playerBId, 
                    result = result, 
                    k = k 
                };
                
                string json = JsonSerializer.Serialize(matchData);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync($"{BaseUrl}/matches", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erreur création match : " + ex.Message);
                return false;
            }
            
        }
        public static async Task<PlayerDetail> GetPlayerDetailAsync(int playerId)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync($"{BaseUrl}/players/{playerId}");
                response.EnsureSuccessStatusCode();
                
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse<PlayerDetail>>(responseBody, options);
                
                return apiResponse.data;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erreur détails joueur : " + ex.Message);
                return null;
            }
        }
    }
}