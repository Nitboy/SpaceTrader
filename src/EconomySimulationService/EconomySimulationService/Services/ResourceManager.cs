using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EconomySimulationService.Models;
using Microsoft.Extensions.Logging;

namespace EconomySimulationService.Services
{
    public class ResourceManager
    {
        private readonly ILogger<ResourceManager> _logger;
        private readonly Dictionary<string, Resource> _resources = new Dictionary<string, Resource>();

        public ResourceManager(ILogger<ResourceManager> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Add a resource to the manager.
        /// </summary>
        /// <param name="resource">The resource to add</param>
        /// <returns>True if added successfully</returns>
        public bool AddResource(Resource resource)
        {
            if (resource == null)
                throw new ArgumentNullException(nameof(resource));

            if (string.IsNullOrEmpty(resource.Id))
                throw new ArgumentException("Resource ID cannot be null or empty");

            if (_resources.ContainsKey(resource.Id))
            {
                _logger.LogWarning($"Resource with ID {resource.Id} already exists");
                return false;
            }

            _resources[resource.Id] = resource;
            _logger.LogInformation($"Added resource: {resource.Name} (ID: {resource.Id})");
            return true;
        }

        /// <summary>
        /// Get a resource by its ID.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>The resource, or null if not found</returns>
        public Resource? GetResource(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return null;

            return _resources.TryGetValue(resourceId, out var resource) ? resource : null;
        }

        /// <summary>
        /// Update a resource.
        /// </summary>
        /// <param name="resource">The updated resource</param>
        /// <returns>True if updated successfully</returns>
        public bool UpdateResource(Resource resource)
        {
            if (resource == null)
                throw new ArgumentNullException(nameof(resource));

            if (string.IsNullOrEmpty(resource.Id))
                throw new ArgumentException("Resource ID cannot be null or empty");

            if (!_resources.ContainsKey(resource.Id))
            {
                _logger.LogWarning($"Resource with ID {resource.Id} does not exist");
                return false;
            }

            _resources[resource.Id] = resource;
            _logger.LogInformation($"Updated resource: {resource.Name} (ID: {resource.Id})");
            return true;
        }

        /// <summary>
        /// Remove a resource.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>True if removed successfully</returns>
        public bool RemoveResource(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return false;

            if (!_resources.ContainsKey(resourceId))
            {
                _logger.LogWarning($"Resource with ID {resourceId} does not exist");
                return false;
            }

            _resources.Remove(resourceId);
            _logger.LogInformation($"Removed resource with ID: {resourceId}");
            return true;
        }

        /// <summary>
        /// Get all resources.
        /// </summary>
        /// <returns>List of all resources</returns>
        public List<Resource> GetAllResources()
        {
            return _resources.Values.ToList();
        }

        /// <summary>
        /// Get resources by category.
        /// </summary>
        /// <param name="category">Resource category</param>
        /// <returns>List of resources in the specified category</returns>
        public List<Resource> GetResourcesByCategory(ResourceCategory category)
        {
            return _resources.Values
                .Where(r => r.Category == category)
                .ToList();
        }

        /// <summary>
        /// Get fuel resources.
        /// </summary>
        /// <returns>List of fuel resources</returns>
        public List<Resource> GetFuelResources()
        {
            return _resources.Values
                .Where(r => r.IsFuel)
                .ToList();
        }
    }
} 