using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Models.Storage;

namespace EconomySimulationService.Services.Storage
{
    public class StorageContractManager
    {
        private readonly ILogger<StorageContractManager> _logger;
        private readonly StorageFacilityManager _facilityManager;
        private readonly Dictionary<string, StorageContract> _contracts = new Dictionary<string, StorageContract>();
        private readonly Dictionary<string, List<string>> _clientContracts = new Dictionary<string, List<string>>();
        private readonly Dictionary<string, List<string>> _facilityContracts = new Dictionary<string, List<string>>();
        
        // Constants for contract management
        private const int DEFAULT_CONTRACT_DAYS = 30;
        private const decimal EARLY_TERMINATION_FEE_PERCENTAGE = 0.25m;
        
        public StorageContractManager(ILogger<StorageContractManager> logger, StorageFacilityManager facilityManager)
        {
            _logger = logger;
            _facilityManager = facilityManager;
        }
        
        public StorageContract? CreateContract(
            string clientId, 
            string facilityId, 
            string spaceType, 
            int unitsRequested, 
            int durationDays = DEFAULT_CONTRACT_DAYS,
            List<string>? requestedFeatures = null, 
            bool autoRenew = false)
        {
            var facility = _facilityManager.GetFacility(facilityId);
            if (facility == null)
            {
                _logger.LogWarning($"Cannot create contract: Facility '{facilityId}' not found");
                return null;
            }
            
            // Check if the facility has the requested space type
            if (!facility.RatesByType.ContainsKey(spaceType))
            {
                _logger.LogWarning($"Cannot create contract: Space type '{spaceType}' not available at facility '{facility.Name}'");
                return null;
            }
            
            // Check if the facility has enough capacity
            if (!_facilityManager.ReserveFacilityCapacity(facilityId, unitsRequested))
            {
                _logger.LogWarning($"Cannot create contract: Insufficient capacity at facility '{facility.Name}'");
                return null;
            }
            
            // Validate requested features
            var validFeatures = new List<string>();
            if (requestedFeatures != null)
            {
                foreach (var feature in requestedFeatures)
                {
                    if (facility.Features.Any(f => f.Name == feature))
                    {
                        validFeatures.Add(feature);
                    }
                    else
                    {
                        _logger.LogWarning($"Feature '{feature}' not available at facility '{facility.Name}', ignoring");
                    }
                }
            }
            
            // Create the contract
            var contract = new StorageContract
            {
                Id = Guid.NewGuid().ToString(),
                FacilityId = facilityId,
                ClientId = clientId,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(durationDays),
                SpaceType = spaceType,
                UnitsReserved = unitsRequested,
                StoredItems = new Dictionary<string, int>(),
                PurchasedFeatures = validFeatures,
                AutoRenew = autoRenew
            };
            
            // Calculate initial rates
            contract.UpdateTotalCost(facility);
            
            // Store the contract
            _contracts.Add(contract.Id, contract);
            
            // Update client index
            if (!_clientContracts.ContainsKey(clientId))
            {
                _clientContracts[clientId] = new List<string>();
            }
            _clientContracts[clientId].Add(contract.Id);
            
            // Update facility index
            if (!_facilityContracts.ContainsKey(facilityId))
            {
                _facilityContracts[facilityId] = new List<string>();
            }
            _facilityContracts[facilityId].Add(contract.Id);
            
            _logger.LogInformation($"Created storage contract {contract.Id} for client {clientId} at {facility.Name}");
            return contract;
        }
        
        public StorageContract? GetContract(string contractId)
        {
            if (_contracts.TryGetValue(contractId, out var contract))
            {
                return contract;
            }
            
            _logger.LogWarning($"Contract '{contractId}' not found");
            return null;
        }
        
        public List<StorageContract> GetClientContracts(string clientId)
        {
            if (_clientContracts.TryGetValue(clientId, out var contractIds))
            {
                return contractIds.Select(id => _contracts[id]).ToList();
            }
            
            return new List<StorageContract>();
        }
        
        public List<StorageContract> GetFacilityContracts(string facilityId)
        {
            if (_facilityContracts.TryGetValue(facilityId, out var contractIds))
            {
                return contractIds.Select(id => _contracts[id]).ToList();
            }
            
            return new List<StorageContract>();
        }
        
        public bool StoreResource(string contractId, string resourceType, int amount)
        {
            var contract = GetContract(contractId);
            if (contract == null)
            {
                return false;
            }
            
            var facility = _facilityManager.GetFacility(contract.FacilityId);
            if (facility == null)
            {
                _logger.LogWarning($"Cannot store resource: Facility '{contract.FacilityId}' not found");
                return false;
            }
            
            return contract.AddItems(resourceType, amount, facility);
        }
        
        public bool RemoveResource(string contractId, string resourceType, int amount)
        {
            var contract = GetContract(contractId);
            if (contract == null)
            {
                return false;
            }
            
            var facility = _facilityManager.GetFacility(contract.FacilityId);
            if (facility == null)
            {
                _logger.LogWarning($"Cannot remove resource: Facility '{contract.FacilityId}' not found");
                return false;
            }
            
            return contract.RemoveItems(resourceType, amount, facility);
        }
        
        public bool RenewContract(string contractId, int additionalDays = DEFAULT_CONTRACT_DAYS)
        {
            var contract = GetContract(contractId);
            if (contract == null)
            {
                return false;
            }
            
            if (contract.RenewContract(additionalDays))
            {
                var facility = _facilityManager.GetFacility(contract.FacilityId);
                if (facility != null)
                {
                    contract.UpdateTotalCost(facility);
                    _logger.LogInformation($"Renewed contract {contractId} for {additionalDays} days");
                    return true;
                }
            }
            
            _logger.LogWarning($"Failed to renew contract {contractId}");
            return false;
        }
        
        public bool TerminateContract(string contractId, bool isEarlyTermination = true)
        {
            var contract = GetContract(contractId);
            if (contract == null)
            {
                return false;
            }
            
            // Check if there are still items in storage
            if (contract.StoredItems.Values.Sum() > 0)
            {
                _logger.LogWarning($"Cannot terminate contract {contractId}: Items still in storage");
                return false;
            }
            
            // Calculate termination fee if applicable
            decimal terminationFee = 0;
            if (isEarlyTermination && DateTime.Now < contract.EndDate)
            {
                terminationFee = contract.TotalCost * EARLY_TERMINATION_FEE_PERCENTAGE;
                _logger.LogInformation($"Early termination fee for contract {contractId}: {terminationFee}");
            }
            
            // Release capacity back to the facility
            _facilityManager.ReleaseFacilityCapacity(contract.FacilityId, contract.UnitsReserved);
            
            // Remove from indexes
            _contracts.Remove(contract.Id);
            if (_clientContracts.ContainsKey(contract.ClientId))
            {
                _clientContracts[contract.ClientId].Remove(contract.Id);
            }
            if (_facilityContracts.ContainsKey(contract.FacilityId))
            {
                _facilityContracts[contract.FacilityId].Remove(contract.Id);
            }
            
            _logger.LogInformation($"Terminated contract {contractId} with termination fee: {terminationFee}");
            return true;
        }
        
        public void ProcessDailyFees()
        {
            var now = DateTime.Now;
            
            foreach (var contract in _contracts.Values.ToList())
            {
                // Skip contracts that haven't started yet
                if (contract.StartDate > now)
                {
                    continue;
                }
                
                // Check if contract has expired
                if (contract.EndDate < now)
                {
                    if (contract.AutoRenew)
                    {
                        RenewContract(contract.Id);
                    }
                    else
                    {
                        _logger.LogInformation($"Contract {contract.Id} has expired, will be terminated");
                        TerminateContract(contract.Id, false);
                    }
                    continue;
                }
                
                // Process daily fee (placeholder - in a real system, this would deduct from client's account)
                var facility = _facilityManager.GetFacility(contract.FacilityId);
                if (facility != null)
                {
                    decimal dailyFee = contract.CalculateDailyFee(facility);
                    _logger.LogDebug($"Processed daily fee of {dailyFee} for contract {contract.Id}");
                }
            }
            
            _logger.LogInformation($"Processed daily fees for {_contracts.Count} contracts");
        }
        
        public List<StorageContract> FindAvailableContracts(string resourceType, int amount, string? preferredLocation = null)
        {
            var availableContracts = new List<StorageContract>();
            
            foreach (var contract in _contracts.Values)
            {
                // Skip contracts that are already full
                int currentUsage = contract.StoredItems.Values.Sum();
                if (currentUsage + amount > contract.UnitsReserved)
                {
                    continue;
                }
                
                // Check location preference if specified
                if (!string.IsNullOrEmpty(preferredLocation))
                {
                    var facility = _facilityManager.GetFacility(contract.FacilityId);
                    if (facility == null || facility.Location != preferredLocation)
                    {
                        continue;
                    }
                }
                
                availableContracts.Add(contract);
            }
            
            return availableContracts;
        }
    }
} 