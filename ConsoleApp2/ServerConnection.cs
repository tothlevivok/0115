using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class ServerConnection
    {
        private HttpClient client = new HttpClient();
        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }

        public async Task<List<Artwork>> GetArtworks()
        {
            List<Artwork> result = new List<Artwork>();
            string url = client.BaseAddress + "/artworks";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                result = JsonSerializer.Deserialize<List<Artwork>>(await response.Content.ReadAsStreamAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return result;
        }

        public async Task<Message> Register(string username, string password)
        {
            Message message = new Message();
            string url = "/registration";
            try
            {
                var jsonData = new
                {
                    username = username,
                    password = password
                };
                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }

        public string Token { get; set; }

        public async Task<bool> Login(string username, string password)
        {
            Message message = new Message();
            string url = "/login";
            try
            {
                var jsonData = new
                {
                    username = username,
                    password = password
                };
                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
                Token = message.token;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }

        public async Task<Message> createArtwork(string title, int value)
        {
            Message message = new Message();
            string url = "/artworks";
            try
            {
                var jsonData = new
                {
                    title = title,
                    value = value
                };

                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = new StringContent(jsonString, Encoding.UTF8, "application/json");


                if (Token != null)
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                }

                HttpResponseMessage response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                string content = await response.Content.ReadAsStringAsync();
                message = JsonSerializer.Deserialize<Message>(content);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }
    }
}
