using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistemsko_projekat1.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Data;

namespace Sistemsko_projekat1.Services
{
    public class SpotifyClient
    {

        public class SpotifyResponse<T>
        {
            public Container<T> albums { get; set; }
            public Container<T> tracks { get; set; }
        }

        public class Container<T>
        {
            public List<T> items { get; set; }
        }

        private readonly string _clientId= "1c4f26cce340430186cbda344cf58f8d";
        private readonly string _clientSecret= "503a769d50c1453580aaf3d1341e8862";
        private readonly HttpClient client;
        private string _accessToken = string.Empty;

        public SpotifyClient()
        { 
           client = new HttpClient();
        }


        //pribavljanje access tokena 
        private string GetAccessToken()
        {
            //ukoliko smo vec pribavili token, ne pravimo poziv vec vracamo postojeci token
            if (!string.IsNullOrEmpty(_accessToken))
                return _accessToken;
            var auth = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));

            client.DefaultRequestHeaders.Authorization =
           new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);

            //slanje zahteva za token, radimo POST na api/token
            var response = client.PostAsync("https://accounts.spotify.com/api/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" }
            })).Result; //ovde sinhrono cekamo odgovor

            response.EnsureSuccessStatusCode(); //validacija HTTP statusa

            var json = response.Content.ReadAsStringAsync().Result; 
            
            dynamic obj = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
            _accessToken = obj.access_token;
            return _accessToken;

        }

        //Pretraga albuma
        public List<Album> FetchAlbums(string query)
        {
            
            var token = GetAccessToken(); 
            client.DefaultRequestHeaders.Authorization =new AuthenticationHeaderValue("Bearer", token);

            
            var url = $"https://api.spotify.com/v1/search?q=:{Uri.EscapeDataString(query)}&type=album&limit=50";

           
            var response = client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();

           
            var json = response.Content.ReadAsStringAsync().Result;

            var root = JsonConvert.DeserializeObject<SpotifyResponse<Album>>(json);

            return root.albums.items;
        }


        //Pretraga pesama
        public List<Track> FetchTracks(string query)
        {
            var token = GetAccessToken();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var url = $"https://api.spotify.com/v1/search?q=:{Uri.EscapeDataString(query)}&type=track&limit=50";

            var response = client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();

            var json = response.Content.ReadAsStringAsync().Result;
            var root = JsonConvert.DeserializeObject<SpotifyResponse<Track>>(json);

            return root.tracks.items;

        }
    }
}
