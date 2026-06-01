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
        private const string BaseUrl = "http://127.0.0.1:5000/api";

        // Configuration pour que le JSON ignore les majuscules/minuscules
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true 
        };

        // Méthode pour récupérer le classement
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
                // En cas d'erreur (si ton API Flask est fermée par exemple)
                System.Windows.Forms.MessageBox.Show("Erreur de connexion à l'API : " + ex.Message);
                return new List<Player>();
            }
        }
    }
}