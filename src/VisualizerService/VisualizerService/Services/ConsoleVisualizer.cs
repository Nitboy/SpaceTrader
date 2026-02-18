using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;
using VisualizerService.Models;

namespace VisualizerService.Services
{
    public class ConsoleVisualizer
    {
        private readonly int _width;
        private readonly int _height;
        private readonly int _refreshRateMs;
        private Dictionary<string, AssetPosition> _currentPositions = new Dictionary<string, AssetPosition>();
        private float _minX = -100;
        private float _maxX = 100;
        private float _minY = -100;
        private float _maxY = 100;
        private bool _autoScale = true;
        
        public ConsoleVisualizer(int width, int height, int refreshRateMs = 500)
        {
            _width = width;
            _height = height;
            _refreshRateMs = refreshRateMs;
        }
        
        public void UpdatePositions(Dictionary<string, AssetPosition> positions)
        {
            _currentPositions = positions;
            
            if (_autoScale && positions.Count > 0)
            {
                CalculateViewBounds();
            }
        }
        
        public void StartVisualization(CancellationToken cancellationToken)
        {
            Console.CursorVisible = false;
            
            while (!cancellationToken.IsCancellationRequested)
            {
                RenderFrame();
                Thread.Sleep(_refreshRateMs);
            }
            
            Console.CursorVisible = true;
        }
        
        private void RenderFrame()
        {
            Console.Clear();
            
            // Draw border
            DrawBorder();
            
            // Draw assets
            foreach (var asset in _currentPositions.Values)
            {
                DrawAsset(asset);
            }
            
            // Draw stats
            DrawStats();
            
            Console.SetCursorPosition(0, _height + 2);
        }
        
        private void DrawBorder()
        {
            // Draw top border
            Console.SetCursorPosition(0, 0);
            Console.Write("+");
            for (int i = 0; i < _width; i++)
                Console.Write("-");
            Console.WriteLine("+");
            
            // Draw side borders
            for (int i = 0; i < _height; i++)
            {
                Console.SetCursorPosition(0, i + 1);
                Console.Write("|");
                Console.SetCursorPosition(_width + 1, i + 1);
                Console.WriteLine("|");
            }
            
            // Draw bottom border
            Console.SetCursorPosition(0, _height + 1);
            Console.Write("+");
            for (int i = 0; i < _width; i++)
                Console.Write("-");
            Console.WriteLine("+");
        }
        
        private void DrawAsset(AssetPosition asset)
        {
            // Convert world coordinates to screen coordinates
            int screenX = WorldToScreenX(asset.Position.X);
            int screenY = WorldToScreenY(asset.Position.Y);
            
            // Check if the asset is within the viewport
            if (screenX >= 1 && screenX <= _width && screenY >= 1 && screenY <= _height)
            {
                Console.SetCursorPosition(screenX, screenY);
                Console.ForegroundColor = asset.GetColor();
                Console.Write(asset.Symbol);
                Console.ResetColor();
            }
        }
        
        private void DrawStats()
        {
            int startRow = _height + 3;
            Console.SetCursorPosition(0, startRow);
            Console.WriteLine($"View: X [{_minX:F1}, {_maxX:F1}], Y [{_minY:F1}, {_maxY:F1}]");
            Console.WriteLine($"Objects: {_currentPositions.Count}");
            
            // Display information about ships
            var ships = _currentPositions.Values.Where(a => a.Type == "Ship").ToList();
            Console.WriteLine($"Ships: {ships.Count}");
            
            // Display details for up to 5 ships
            for (int i = 0; i < Math.Min(5, ships.Count); i++)
            {
                var ship = ships[i];
                Console.WriteLine($"  {ship.Name}: Pos=({ship.Position.X:F1},{ship.Position.Y:F1}), Speed={ship.GetSpeed():F2}");
            }
        }
        
        private int WorldToScreenX(float worldX)
        {
            return (int)Math.Round(((worldX - _minX) / (_maxX - _minX)) * _width) + 1;
        }
        
        private int WorldToScreenY(float worldY)
        {
            // Note: Y is inverted in screen coordinates (0 is top, height is bottom)
            return _height - (int)Math.Round(((worldY - _minY) / (_maxY - _minY)) * _height) + 1;
        }
        
        private void CalculateViewBounds()
        {
            if (_currentPositions.Count == 0)
                return;
                
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minY = float.MaxValue;
            float maxY = float.MinValue;
            
            foreach (var asset in _currentPositions.Values)
            {
                minX = Math.Min(minX, asset.Position.X);
                maxX = Math.Max(maxX, asset.Position.X);
                minY = Math.Min(minY, asset.Position.Y);
                maxY = Math.Max(maxY, asset.Position.Y);
            }
            
            // Add some padding
            float paddingX = (maxX - minX) * 0.1f;
            float paddingY = (maxY - minY) * 0.1f;
            
            // Ensure minimum view size
            paddingX = Math.Max(paddingX, 10);
            paddingY = Math.Max(paddingY, 10);
            
            _minX = minX - paddingX;
            _maxX = maxX + paddingX;
            _minY = minY - paddingY;
            _maxY = maxY + paddingY;
            
            // Maintain aspect ratio
            float aspectRatio = (float)_width / _height;
            float worldAspectRatio = (_maxX - _minX) / (_maxY - _minY);
            
            if (worldAspectRatio < aspectRatio)
            {
                // Need to widen X range
                float currentWidth = _maxX - _minX;
                float targetWidth = (_maxY - _minY) * aspectRatio;
                float halfDiff = (targetWidth - currentWidth) / 2;
                _minX -= halfDiff;
                _maxX += halfDiff;
            }
            else
            {
                // Need to increase Y range
                float currentHeight = _maxY - _minY;
                float targetHeight = (_maxX - _minX) / aspectRatio;
                float halfDiff = (targetHeight - currentHeight) / 2;
                _minY -= halfDiff;
                _maxY += halfDiff;
            }
        }
        
        public void SetViewBounds(float minX, float maxX, float minY, float maxY)
        {
            _minX = minX;
            _maxX = maxX;
            _minY = minY;
            _maxY = maxY;
            _autoScale = false;
        }
        
        public void EnableAutoScale()
        {
            _autoScale = true;
            if (_currentPositions.Count > 0)
            {
                CalculateViewBounds();
            }
        }
    }
} 