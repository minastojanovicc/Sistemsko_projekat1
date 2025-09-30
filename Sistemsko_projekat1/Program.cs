using Sistemsko_projekat1.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
  //ulazna tacka aplikacije
namespace Sistemsko_projekat1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Logger.Info("Startung Spotify Web Server..");

            var cache = new CacheServices(TimeSpan.FromMinutes(10));

            var fetcher = new SpotifyClient();

            var server = new Server(cache,"http://localhost:8080/",fetcher);
            server.Start();

            Logger.Info("Server is running");
            
            Console.WriteLine("Press enter to stop");
            Console.ReadLine();

            server.Stop();
           
            Logger.Info("Server stoped");
        }
    }
}
