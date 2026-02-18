using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using VisualizerService.Models;

namespace VisualizerService.Controllers
{
    public class WebDashboard
    {
        private readonly HttpListener _listener;
        private readonly string _prefixUrl;
        private readonly int _port;
        private readonly string _resourcePath;
        private Dictionary<string, AssetPosition> _currentPositions = new Dictionary<string, AssetPosition>();
        private bool _isRunning = false;
        
        public WebDashboard(int port = 8080, string resourcePath = "./wwwroot")
        {
            _port = port;
            _prefixUrl = $"http://localhost:{port}/";
            _resourcePath = resourcePath;
            _listener = new HttpListener();
            _listener.Prefixes.Add(_prefixUrl);
        }
        
        public void UpdatePositions(Dictionary<string, AssetPosition> positions)
        {
            _currentPositions = positions;
        }
        
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            // Create the resource directory if it doesn't exist
            if (!Directory.Exists(_resourcePath))
            {
                Directory.CreateDirectory(_resourcePath);
                EnsureResourcesExist();
            }
            
            try
            {
                _listener.Start();
                _isRunning = true;
                
                Console.WriteLine($"Web dashboard started at {_prefixUrl}");
                Console.WriteLine("Open a browser and navigate to this URL to view the dashboard");
                
                // Start processing requests
                while (!cancellationToken.IsCancellationRequested && _isRunning)
                {
                    try
                    {
                        // Get the next request context
                        var context = await _listener.GetContextAsync();
                        
                        // Process the request
                        _ = Task.Run(() => ProcessRequestAsync(context), cancellationToken);
                    }
                    catch (Exception) when (cancellationToken.IsCancellationRequested)
                    {
                        // Suppress exceptions when cancellation is requested
                    }
                    catch (Exception)
                    {
                        // Error processing request - continue listening
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // This is expected when the token is canceled
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting web server: {ex.Message}");
            }
            finally
            {
                Stop();
            }
        }
        
        public void Stop()
        {
            _isRunning = false;
            
            try
            {
                if (_listener.IsListening)
                {
                    _listener.Stop();
                    _listener.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error stopping web server: {ex.Message}");
            }
            
            Console.WriteLine("Web dashboard stopped");
        }
        
        private async Task ProcessRequestAsync(HttpListenerContext context)
        {
            try
            {
                var request = context.Request;
                var response = context.Response;
                
                // Set CORS headers to allow access from any origin
                response.Headers.Add("Access-Control-Allow-Origin", "*");
                response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
                response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
                
                // Handle preflight OPTIONS requests
                if (request.HttpMethod == "OPTIONS")
                {
                    response.StatusCode = 204; // No content
                    response.Close();
                    return;
                }
                
                // Get the requested URL path
                string path = request.Url?.AbsolutePath ?? "/";
                
                // Handle API requests
                if (path.StartsWith("/api/"))
                {
                    await HandleApiRequest(path, response);
                    return;
                }
                
                // Default to index.html for root path
                if (path == "/")
                {
                    path = "/index.html";
                }
                
                // Get the file path
                string filePath = Path.Combine(_resourcePath, path.TrimStart('/'));
                
                // Check if the file exists
                if (File.Exists(filePath))
                {
                    // Get the content type based on file extension
                    string contentType = GetContentType(Path.GetExtension(filePath));
                    
                    // Set the content type
                    response.ContentType = contentType;
                    
                    // Send the file content
                    using (var fileStream = File.OpenRead(filePath))
                    {
                        response.ContentLength64 = fileStream.Length;
                        await fileStream.CopyToAsync(response.OutputStream);
                    }
                }
                else
                {
                    // File not found
                    response.StatusCode = 404;
                    string errorMessage = $"File not found: {path}";
                    byte[] buffer = Encoding.UTF8.GetBytes(errorMessage);
                    response.ContentLength64 = buffer.Length;
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                }
                
                response.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing request: {ex.Message}");
                try
                {
                    context.Response.StatusCode = 500;
                    context.Response.Close();
                }
                catch
                {
                    // Ignore errors in error handling
                }
            }
        }
        
        private async Task HandleApiRequest(string path, HttpListenerResponse response)
        {
            string jsonResponse = "";
            response.ContentType = "application/json";
            
            if (path == "/api/assets")
            {
                // Return all assets as JSON
                jsonResponse = JsonConvert.SerializeObject(_currentPositions.Values);
            }
            else if (path == "/api/state")
            {
                // Return system state (assets, bounds, etc.)
                var state = new
                {
                    Assets = _currentPositions.Values,
                    AssetCount = _currentPositions.Count,
                    ShipCount = _currentPositions.Values.Where(a => a.Type == "Ship").Count(),
                    Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                };
                
                jsonResponse = JsonConvert.SerializeObject(state);
            }
            else
            {
                // Unknown API endpoint
                response.StatusCode = 404;
                jsonResponse = JsonConvert.SerializeObject(new { error = "API endpoint not found" });
            }
            
            byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
            response.ContentLength64 = buffer.Length;
            await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
        }
        
        private string GetContentType(string extension)
        {
            return extension.ToLower() switch
            {
                ".html" => "text/html",
                ".css" => "text/css",
                ".js" => "application/javascript",
                ".json" => "application/json",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".gif" => "image/gif",
                ".svg" => "image/svg+xml",
                ".ico" => "image/x-icon",
                _ => "application/octet-stream"
            };
        }
        
        private void EnsureResourcesExist()
        {
            try
            {
                // Ensure directory structure exists
                Directory.CreateDirectory(Path.Combine(_resourcePath, "css"));
                Directory.CreateDirectory(Path.Combine(_resourcePath, "js"));
                Directory.CreateDirectory(Path.Combine(_resourcePath, "images"));
                Directory.CreateDirectory(Path.Combine(_resourcePath, "images", "Ships"));
                Directory.CreateDirectory(Path.Combine(_resourcePath, "images", "world"));
                
                // Copy resource files
                CopyResourceFiles();
                
                Console.WriteLine("Created resource directories");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating resource directories: {ex.Message}");
            }
        }
        
        private void CopyResourceFiles()
        {
            try
            {
                // Get the path to the res folder
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string resPath = Path.Combine(baseDir, "..", "..", "..", "..", "..", "res");
                
                if (!Directory.Exists(resPath))
                {
                    Console.WriteLine($"Resource directory not found: {resPath}");
                    // Try a fallback path
                    resPath = Path.Combine(baseDir, "..", "..", "..", "res");
                    if (!Directory.Exists(resPath))
                    {
                        Console.WriteLine($"Fallback resource directory not found: {resPath}");
                        return;
                    }
                }
                
                Console.WriteLine($"Found resource directory: {resPath}");
                
                // Copy ship images
                string shipsSourcePath = Path.Combine(resPath, "Ships");
                string shipsDestPath = Path.Combine(_resourcePath, "images", "Ships");
                
                if (Directory.Exists(shipsSourcePath))
                {
                    foreach (string file in Directory.GetFiles(shipsSourcePath))
                    {
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(shipsDestPath, fileName);
                        File.Copy(file, destFile, true);
                        Console.WriteLine($"Copied ship image: {fileName}");
                    }
                }
                else
                {
                    Console.WriteLine($"Ships source directory not found: {shipsSourcePath}");
                }
                
                // Copy world images
                string worldSourcePath = Path.Combine(resPath, "world");
                string worldDestPath = Path.Combine(_resourcePath, "images", "world");
                
                if (Directory.Exists(worldSourcePath))
                {
                    foreach (string file in Directory.GetFiles(worldSourcePath))
                    {
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(worldDestPath, fileName);
                        File.Copy(file, destFile, true);
                        Console.WriteLine($"Copied world image: {fileName}");
                    }
                }
                else
                {
                    Console.WriteLine($"World source directory not found: {worldSourcePath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error copying resource files: {ex.Message}");
            }
        }
    }
} 