using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Threading;
using Sistemsko_projekat1.Services;
using Sistemsko_projekat1.Models;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Sistemsko_projekat1
{
    public class Server
    {
        private readonly HttpListener _listener = new HttpListener();
        private readonly CacheServices cache;
        private readonly SpotifyClient client;
        private bool isRunning = false;

        public Server(CacheServices c,string prefix,SpotifyClient sc)
        {
            _listener.Prefixes.Add(prefix);
            cache = c;
            client = sc;
           
        }

        public void Start()
        {
            if (isRunning)
                return;
            try
            {
                _listener.Start();
                isRunning = true; 
                Logger.Info($"Server started at {_listener.Prefixes}");

                
                ThreadPool.QueueUserWorkItem(_=> Listen());

            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to start server: {ex.Message}");
                throw;

            }
        }

        public void Stop()
        {
            if (!isRunning)
                return;
            isRunning = false;

            try
            {
                _listener.Stop();
                _listener.Close();
                Logger.Info("server stopped.");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error stopping server:, {ex.Message}");
            }
        }

        //osluskujemo zahteve
        private void Listen()
        {
            while (isRunning)
            {

                try
                {
                    
                    var context = _listener.GetContext();
                 
                    ThreadPool.QueueUserWorkItem(RequestHandler, context);
                }
                catch (HttpListenerException ex)
                {
                    Logger.Info($"Listener stopped. {ex.Message}");
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error accepting request:  {ex.Message}");
                }

            }

        }

        private void RequestHandler(object state)
        {
            
            var context = (HttpListenerContext)state;
            var request = context.Request;

            try
            {
                //dozvoljavamo samo Get
                if (request.HttpMethod != "GET")
                {
                    SendNotAllowed(context, "Only GET method is supported");
                    return;
                }

                //parsiranje query parametra
                string query = request.QueryString["query"];
                string type = request.QueryString["type"];

                if (string.IsNullOrEmpty(query) || string.IsNullOrEmpty(type))
                {
                    SendBadRequest(context, "Missing query parameter 'query' or 'type'");
                    return;
                }

                //obrada za pesme
                if (type == "track")
                {
                    var tracks = cache.GetTrack(query);
                    if (tracks == null)
                    {
                        try
                        {
                            
                            tracks = client.FetchTracks(query);
                            cache.AddTrack(query, tracks);//upis u cache
                            Logger.Info("Query=" + query + "  Type=" + type);           // logovanje odgovora
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Track fetch error: " + ex.Message);
                            SendError(context, "Internal server error while fetching tracks");
                            Console.WriteLine("error:" + ex);
                            return;
                        }
                    }
                    string resultJson = JsonConvert.SerializeObject(tracks, Formatting.Indented);
                    SendOk(context, resultJson, "application/json; charset=utf-8");
                    return;
                }

                //obrada za albume
                if (type == "album")
                {
                    var albumi = cache.GetAlbum(query);
                    if (albumi == null)
                    {
                        try
                        {
                            //ovde sama fukcija poziva fetcher
                            albumi = client.FetchAlbums(query);
                            cache.AddAlbums(query, albumi);
                            Logger.Info("Query=" + query + "  Type=" + type);           // logovanje odgovora
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Album fetch error " + ex.Message);
                            Console.WriteLine("Error" + ex);
                            SendError(context, "Internal server error while fetching albums");
                            return;
                        }

                    }
                    string resultJson = JsonConvert.SerializeObject(albumi, Formatting.Indented);
                    SendOk(context, resultJson,"application/json; charset=utf-8");
                    return;
                }

             
                //ako nije ni album ni track, los zahtev
                SendBadRequest(context, "Invalid type parametar");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error { ex.Message}");
                Console.WriteLine("Spotify error" + ex);
                SendError(context, "Internal server error");
            }

        }

        private void SendOk(HttpListenerContext ctx, string message, string contentType = "application/json; charset=utf-8")
        {
            var buffer = Encoding.UTF8.GetBytes(message);
            ctx.Response.StatusCode = (int)HttpStatusCode.OK;
            ctx.Response.ContentType = "application/json; charset=utf-8";
            ctx.Response.OutputStream.Write(buffer, 0, buffer.Length);
            ctx.Response.Close();
        }

        private void SendBadRequest(HttpListenerContext context, string message)
        {
            var buffer = Encoding.UTF8.GetBytes("{\"error\":\"" + message + "\"}");
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.Close();
        }

        private void SendError(HttpListenerContext context, string message)
        {
            try
            {
                var buffer = Encoding.UTF8.GetBytes("{\"error\":\"" + message + "\"}");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json; charset=utf-8";
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.Close();
            }
            catch
            {
                // ako je klijent već zatvorio konekciju
            }
        }

        private void SendNotAllowed(HttpListenerContext context, string message)
        {
            var buffer = Encoding.UTF8.GetBytes("{\"error\":\"" + message + "\"}");
            context.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed; // 405
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.Close();
        }
    }

    }
