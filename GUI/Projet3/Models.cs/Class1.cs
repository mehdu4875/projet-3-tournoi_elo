using System;
using System.Collections.Generic;

namespace Projet3
{
    // Molécule de base pour lire tes réponses Flask {"status": "ok", "data": ...}
    public class ApiResponse<T>
    {
        public string status { get; set; }
        public T data { get; set; }
        public string error { get; set; }
    }

    public class Player
    {
        public int id { get; set; }
        public string name { get; set; }
        public int elo { get; set; }
    }

    public class Match
    {
        public int id { get; set; }
        public int player_a_id { get; set; }
        public int player_b_id { get; set; }
        public double result { get; set; }
        public string date { get; set; }
    }
}