using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Data;
using Sistemsko_projekat1.Models;

namespace Sistemsko_projekat1.Services
{
    public class CacheServices
    { 
        //osigurava thread safe za upis i citanje
        private readonly ConcurrentDictionary<string,CacheEntry> cache = new ConcurrentDictionary<string, CacheEntry>();
        private readonly TimeSpan _ttl;

        public CacheServices( TimeSpan ttl)
        {
            _ttl = ttl;
        }

        private string MakeKey(string query, string type)
        {
            return string.Concat(query, "_", type).ToLower();
        }

        public List<Track> GetTrack(string query)
        {
            var key = MakeKey(query, "track");
           
            CacheEntry entry;
            if(cache.TryGetValue(key,out  entry))
            {
                if(!entry.IsExpired)
                {
                    Logger.Info("Pribavljamo iz cacha: " + query + " track"); // iz log-a
                    return (List<Track>)entry.Data;
                }
                else
                {
                    cache.TryRemove(key, out _);
                }
            }
            return null;

        }

        public void AddTrack(string query, List<Track> tracks)
        {
            var key = MakeKey(query, "track");
            cache[key] = new CacheEntry(tracks, _ttl);
        }

        public List<Album> GetAlbum(string query)
        {
            var key = MakeKey(query, "album");
          
            CacheEntry entry;
            if (cache.TryGetValue(key, out entry))
            {
                if (!entry.IsExpired)
                {

                    Logger.Info("Pribavljamo iz cacha: " + query + " album");  // iz log-a
                    return (List<Album>)entry.Data;
                }
                else
                {
                    cache.TryRemove(key, out _);
                }
            }
            return null;

        }
        public void AddAlbums(string query, List<Album> albums)
        {
            var key = MakeKey(query, "album");
            cache[key] = new CacheEntry(albums, _ttl);
        }

    }
}
