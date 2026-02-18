// Universe canvas and context
const canvas = document.getElementById('universe');
const ctx = canvas.getContext('2d');

// Viewport settings
let viewportSettings = {
    minX: -100,
    maxX: 100,
    minY: -100,
    maxY: 100,
    scale: 1,
    offsetX: 0,
    offsetY: 0,
    autoScale: true
};

// Store assets
let assets = [];
let selectedAsset = null;

// Asset colors
const assetColors = {
    'Ship': '#00bcd4',
    'Planet': '#4caf50',
    'Star': '#ffc107',
    'Asteroid': '#9e9e9e',
    'Space Station': '#e91e63'
};

// Asset sizes
const assetSizes = {
    'Ship': 3,
    'Planet': 5,
    'Star': 8,
    'Asteroid': 2,
    'Space Station': 4
};

// Asset images
const assetImages = {
    // World/Planet assets
    'duren': null,
    'orbus': null,
    'keltren': null,
    'varae': null,
    'theta': null,
    'relay': null,
    'roid1': null,
    'roid2': null,
    'roids3': null,
    // Ship assets
    'fighter': null,
    'hauler': null,
    'miner': null,
    'destroyer': null,
    'heavy': null,
    'convoy': null,
    'convoy_split': null,
    'convoy_split_large': null
};

// Initialize the dashboard
function init() {
    // Load images
    loadImages();
    
    // Set up canvas
    resizeCanvas();
    window.addEventListener('resize', resizeCanvas);
    
    // Set up event listeners
    canvas.addEventListener('click', handleCanvasClick);
    document.getElementById('zoom-in').addEventListener('click', () => zoom(1.2));
    document.getElementById('zoom-out').addEventListener('click', () => zoom(0.8));
    document.getElementById('reset-view').addEventListener('click', resetView);
    
    // Start polling for data
    setInterval(fetchData, 500);
    
    // Initial fetch
    fetchData();
}

// Load asset images
function loadImages() {
    const imagesToLoad = Object.keys(assetImages).length;
    let imagesLoaded = 0;
    
    Object.keys(assetImages).forEach(name => {
        const img = new Image();
        img.onload = () => {
            imagesLoaded++;
            if (imagesLoaded === imagesToLoad) {
                // All images loaded, redraw
                draw();
            }
        };
        
        // Use appropriate subfolder based on asset type
        if (['fighter', 'hauler', 'miner', 'destroyer', 'heavy', 'convoy', 'convoy_split', 'convoy_split_large'].includes(name)) {
            img.src = `images/Ships/${name}.png`;
        } else {
            img.src = `images/world/${name}.png`;
        }
        
        assetImages[name] = img;
    });
}

// Resize canvas to fit container
function resizeCanvas() {
    const container = canvas.parentElement;
    canvas.width = container.clientWidth;
    canvas.height = container.clientHeight;
    draw();
}

// Fetch data from API
async function fetchData() {
    try {
        const response = await fetch('/api/state');
        const data = await response.json();
        
        // Update assets
        assets = data.Assets;
        
        // Update stats
        document.getElementById('total-assets').textContent = data.AssetCount;
        document.getElementById('ship-count').textContent = data.ShipCount;
        
        // Auto-scale view if enabled
        if (viewportSettings.autoScale && assets.length > 0) {
            calculateViewBounds();
        }
        
        // Update selected asset info if it exists
        if (selectedAsset) {
            const updatedAsset = assets.find(a => a.Id === selectedAsset.Id);
            if (updatedAsset) {
                selectedAsset = updatedAsset;
                updateSelectedAssetInfo();
            }
        }
        
        // Redraw
        draw();
    } catch (error) {
        console.error('Error fetching data:', error);
    }
}

// Draw the universe
function draw() {
    // Clear canvas
    ctx.fillStyle = '#0a0e14';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    
    // Draw grid
    drawGrid();
    
    // Separate asteroids from other assets
    const asteroids = assets.filter(asset => asset.Type === 'Asteroid');
    const otherAssets = assets.filter(asset => asset.Type !== 'Asteroid');
    
    // Draw asteroid belts first (behind other objects)
    drawAsteroidBelts(asteroids);
    
    // Draw other assets
    otherAssets.forEach(asset => {
        drawAsset(asset, asset === selectedAsset);
    });
    
    // Draw individual asteroids that aren't part of belts
    asteroids.forEach(asteroid => {
        if (!asteroid._partOfBelt) {
            drawAsset(asteroid, asteroid === selectedAsset);
        }
    });
}

// Draw asteroid belts
function drawAsteroidBelts(asteroids) {
    if (asteroids.length < 2) return;
    
    // Reset belt markers
    asteroids.forEach(asteroid => asteroid._partOfBelt = false);
    
    // Group asteroids into potential belts based on proximity
    const beltThreshold = 50; // Distance threshold for belt formation
    const belts = [];
    const processed = new Set();
    
    asteroids.forEach((asteroid, index) => {
        if (processed.has(index)) return;
        
        const belt = [asteroid];
        processed.add(index);
        
        // Find nearby asteroids to form a belt
        asteroids.forEach((otherAsteroid, otherIndex) => {
            if (processed.has(otherIndex) || index === otherIndex) return;
            
            const distance = Math.sqrt(
                Math.pow(asteroid.Position.X - otherAsteroid.Position.X, 2) +
                Math.pow(asteroid.Position.Y - otherAsteroid.Position.Y, 2)
            );
            
            if (distance <= beltThreshold) {
                belt.push(otherAsteroid);
                processed.add(otherIndex);
            }
        });
        
        // Only consider it a belt if it has 3 or more asteroids
        if (belt.length >= 3) {
            belts.push(belt);
            belt.forEach(asteroid => asteroid._partOfBelt = true);
        }
    });
    
    // Draw each belt
    belts.forEach(belt => drawBelt(belt));
}

// Draw a single asteroid belt
function drawBelt(beltAsteroids) {
    if (beltAsteroids.length < 3) return;
    
    // Sort asteroids by angle around the center to create a circular belt
    const centerX = beltAsteroids.reduce((sum, a) => sum + a.Position.X, 0) / beltAsteroids.length;
    const centerY = beltAsteroids.reduce((sum, a) => sum + a.Position.Y, 0) / beltAsteroids.length;
    
    beltAsteroids.sort((a, b) => {
        const angleA = Math.atan2(a.Position.Y - centerY, a.Position.X - centerX);
        const angleB = Math.atan2(b.Position.Y - centerY, b.Position.X - centerX);
        return angleA - angleB;
    });
    
    // Draw connecting segments between asteroids using the 3 different roid images
    for (let i = 0; i < beltAsteroids.length; i++) {
        const current = beltAsteroids[i];
        const next = beltAsteroids[(i + 1) % beltAsteroids.length];
        
        drawBeltSegment(current, next, i % 3);
    }
    
    // Draw the actual asteroids on top of the belt
    beltAsteroids.forEach((asteroid, index) => {
        const screenX = worldToScreenX(asteroid.Position.X);
        const screenY = worldToScreenY(asteroid.Position.Y);
        
        // Choose asteroid image based on position in belt
        const imageIndex = index % 3;
        let img;
        if (imageIndex === 0) img = assetImages.roid1;
        else if (imageIndex === 1) img = assetImages.roid2;
        else img = assetImages.roids3;
        
        if (img && img.complete) {
            const size = assetSizes['Asteroid'] || 3;
            const imgSize = size * 3;
            ctx.drawImage(img, screenX - imgSize/2, screenY - imgSize/2, imgSize, imgSize);
        }
    });
}

// Draw a segment of the asteroid belt between two asteroids
function drawBeltSegment(asteroid1, asteroid2, imageIndex) {
    const startX = worldToScreenX(asteroid1.Position.X);
    const startY = worldToScreenY(asteroid1.Position.Y);
    const endX = worldToScreenX(asteroid2.Position.X);
    const endY = worldToScreenY(asteroid2.Position.Y);
    
    // Calculate distance and angle
    const distance = Math.sqrt(Math.pow(endX - startX, 2) + Math.pow(endY - startY, 2));
    const angle = Math.atan2(endY - startY, endX - startX);
    
    // Choose the roid image for this segment
    let img;
    if (imageIndex === 0) img = assetImages.roid1;
    else if (imageIndex === 1) img = assetImages.roid2;
    else img = assetImages.roids3;
    
    if (!img || !img.complete) return;
    
    // Draw repeating asteroid images along the path
    const segmentSize = 12; // Size of each segment
    const numSegments = Math.floor(distance / segmentSize);
    
    for (let i = 0; i <= numSegments; i++) {
        const progress = i / Math.max(numSegments, 1);
        const x = startX + (endX - startX) * progress;
        const y = startY + (endY - startY) * progress;
        
        // Add some randomness to make it look more natural
        const offsetX = (Math.sin(i * 0.5) * 3);
        const offsetY = (Math.cos(i * 0.7) * 3);
        
        ctx.save();
        ctx.translate(x + offsetX, y + offsetY);
        ctx.rotate(angle + (Math.sin(i * 0.3) * 0.2)); // Slight rotation variation
        ctx.globalAlpha = 0.6; // Make belt segments slightly transparent
        
        const size = segmentSize * (0.8 + Math.sin(i * 0.4) * 0.2); // Size variation
        ctx.drawImage(img, -size/2, -size/2, size, size);
        
        ctx.restore();
    }
}

// Draw grid lines
function drawGrid() {
    ctx.strokeStyle = '#1a2030';
    ctx.lineWidth = 1;
    
    // Draw major grid lines
    const gridSize = 20;
    const minXGrid = Math.floor(viewportSettings.minX / gridSize) * gridSize;
    const maxXGrid = Math.ceil(viewportSettings.maxX / gridSize) * gridSize;
    const minYGrid = Math.floor(viewportSettings.minY / gridSize) * gridSize;
    const maxYGrid = Math.ceil(viewportSettings.maxY / gridSize) * gridSize;
    
    // Vertical lines
    for (let x = minXGrid; x <= maxXGrid; x += gridSize) {
        const screenX = worldToScreenX(x);
        ctx.beginPath();
        ctx.moveTo(screenX, 0);
        ctx.lineTo(screenX, canvas.height);
        ctx.stroke();
    }
    
    // Horizontal lines
    for (let y = minYGrid; y <= maxYGrid; y += gridSize) {
        const screenY = worldToScreenY(y);
        ctx.beginPath();
        ctx.moveTo(0, screenY);
        ctx.lineTo(canvas.width, screenY);
        ctx.stroke();
    }
    
    // Draw coordinate axes
    ctx.strokeStyle = '#303e58';
    ctx.lineWidth = 2;
    
    // X-axis
    const originY = worldToScreenY(0);
    if (originY >= 0 && originY <= canvas.height) {
        ctx.beginPath();
        ctx.moveTo(0, originY);
        ctx.lineTo(canvas.width, originY);
        ctx.stroke();
    }
    
    // Y-axis
    const originX = worldToScreenX(0);
    if (originX >= 0 && originX <= canvas.width) {
        ctx.beginPath();
        ctx.moveTo(originX, 0);
        ctx.lineTo(originX, canvas.height);
        ctx.stroke();
    }
}

// Draw an asset
function drawAsset(asset, isSelected) {
    const screenX = worldToScreenX(asset.Position.X);
    const screenY = worldToScreenY(asset.Position.Y);
    
    // Get asset color and size
    const color = assetColors[asset.Type] || '#ffffff';
    const size = assetSizes[asset.Type] || 3;
    
    // Choose appropriate image based on name or type
    let img = null;
    const assetName = asset.Name.toLowerCase();
    
    // Try to find a matching image for the asset
    if (asset.Type === 'Star') {
        if (assetName.includes('duren')) img = assetImages.duren;
    } else if (asset.Type === 'Planet') {
        if (assetName.includes('orbus')) img = assetImages.orbus;
        else if (assetName.includes('keltren')) img = assetImages.keltren;
        else if (assetName.includes('varae')) img = assetImages.varae;
    } else if (asset.Type === 'Space Station') {
        if (assetName.includes('theta')) img = assetImages.theta;
        else if (assetName.includes('relay')) img = assetImages.relay;
        else img = assetImages.relay; // Default to relay for unknown stations
    } else if (asset.Type === 'Asteroid') {
        // Randomly choose an asteroid image based on the asset ID
        const hash = asset.Id.split('').reduce((a, b) => (a * 31 + b.charCodeAt(0)) | 0, 0);
        const asteroidIndex = Math.abs(hash % 3);
        if (asteroidIndex === 0) img = assetImages.roid1;
        else if (asteroidIndex === 1) img = assetImages.roid2;
        else img = assetImages.roids3;
    } else if (asset.Type === 'Ship') {
        // Determine ship type from name or properties
        if (assetName.includes('convoy') && assetName.includes('large')) img = assetImages.convoy_split_large;
        else if (assetName.includes('convoy') && assetName.includes('split')) img = assetImages.convoy_split;
        else if (assetName.includes('convoy')) img = assetImages.convoy;
        else if (assetName.includes('fighter')) img = assetImages.fighter;
        else if (assetName.includes('hauler')) img = assetImages.hauler;
        else if (assetName.includes('miner')) img = assetImages.miner;
        else if (assetName.includes('destroyer')) img = assetImages.destroyer;
        else if (assetName.includes('heavy')) img = assetImages.heavy;
        else {
            // Default to fighter if no specific match
            img = assetImages.fighter;
        }
    }
    
    // Draw asset
    if (img && img.complete) {
        // Draw image for the asset
        const imgSize = size * 4; // Scale image size based on asset size
        ctx.drawImage(img, screenX - imgSize/2, screenY - imgSize/2, imgSize, imgSize);
    } else {
        // Fallback to drawing shapes if image not available
        ctx.fillStyle = color;
        
        if (asset.Type === 'Ship') {
            // Draw ship as a triangle
            const shipSize = isSelected ? size * 1.5 : size;
            ctx.beginPath();
            ctx.moveTo(screenX, screenY - shipSize);
            ctx.lineTo(screenX - shipSize, screenY + shipSize);
            ctx.lineTo(screenX + shipSize, screenY + shipSize);
            ctx.closePath();
            ctx.fill();
        } else if (asset.Type === 'Star') {
            // Draw star as a circle with glow
            const glow = ctx.createRadialGradient(
                screenX, screenY, 0,
                screenX, screenY, size * 2
            );
            glow.addColorStop(0, color);
            glow.addColorStop(1, 'transparent');
            
            ctx.beginPath();
            ctx.arc(screenX, screenY, size * 2, 0, Math.PI * 2);
            ctx.fillStyle = glow;
            ctx.fill();
            
            ctx.beginPath();
            ctx.arc(screenX, screenY, size, 0, Math.PI * 2);
            ctx.fillStyle = color;
            ctx.fill();
        } else if (asset.Type === 'Planet') {
            // Draw planet as a circle
            ctx.beginPath();
            ctx.arc(screenX, screenY, size, 0, Math.PI * 2);
            ctx.fill();
        } else if (asset.Type === 'Space Station') {
            // Draw space station as a square
            const stationSize = size * 0.8;
            ctx.fillRect(
                screenX - stationSize,
                screenY - stationSize,
                stationSize * 2,
                stationSize * 2
            );
        } else {
            // Draw other assets as small dots
            ctx.beginPath();
            ctx.arc(screenX, screenY, size * 0.5, 0, Math.PI * 2);
            ctx.fill();
        }
    }
    
    // Draw velocity vector for ships
    if (asset.Type === 'Ship' && (asset.Velocity.X !== 0 || asset.Velocity.Y !== 0)) {
        const speed = Math.sqrt(
            asset.Velocity.X * asset.Velocity.X + 
            asset.Velocity.Y * asset.Velocity.Y
        );
        
        if (speed > 0.01) {
            const vx = asset.Velocity.X / speed;
            const vy = asset.Velocity.Y / speed;
            const vectorLength = Math.min(speed * 3, 30);
            
            ctx.strokeStyle = '#80deea';
            ctx.lineWidth = 1;
            ctx.beginPath();
            ctx.moveTo(screenX, screenY);
            ctx.lineTo(
                screenX + vx * vectorLength,
                screenY - vy * vectorLength
            );
            ctx.stroke();
        }
    }
    
    // Draw selection indicator
    if (isSelected) {
        ctx.strokeStyle = '#ffffff';
        ctx.lineWidth = 1.5;
        ctx.beginPath();
        ctx.arc(screenX, screenY, size * 2, 0, Math.PI * 2);
        ctx.stroke();
    }
    
    // Draw asset name
    if (isSelected || size > 4) {
        ctx.fillStyle = '#ffffff';
        ctx.font = '10px Arial';
        ctx.textAlign = 'center';
        ctx.fillText(asset.Name, screenX, screenY + size * 2 + 10);
    }
}

// Handle canvas click
function handleCanvasClick(event) {
    const rect = canvas.getBoundingClientRect();
    const clickX = event.clientX - rect.left;
    const clickY = event.clientY - rect.top;
    
    // Convert to world coordinates
    const worldX = screenToWorldX(clickX);
    const worldY = screenToWorldY(clickY);
    
    // Find closest asset
    let closestAsset = null;
    let closestDistance = Infinity;
    
    assets.forEach(asset => {
        const dx = asset.Position.X - worldX;
        const dy = asset.Position.Y - worldY;
        const distance = Math.sqrt(dx * dx + dy * dy);
        
        // Consider the size of the asset for selection
        const selectionRadius = assetSizes[asset.Type] || 3;
        const screenRadius = selectionRadius * viewportSettings.scale;
        
        if (distance < closestDistance && distance < 10 / viewportSettings.scale) {
            closestDistance = distance;
            closestAsset = asset;
        }
    });
    
    // Update selected asset
    selectedAsset = closestAsset;
    updateSelectedAssetInfo();
    
    // Redraw
    draw();
}

// Update selected asset info panel
function updateSelectedAssetInfo() {
    const infoPanel = document.getElementById('selected-asset-info');
    
    if (selectedAsset) {
        const speed = Math.sqrt(
            selectedAsset.Velocity.X * selectedAsset.Velocity.X + 
            selectedAsset.Velocity.Y * selectedAsset.Velocity.Y
        );
        
        infoPanel.innerHTML = `
            <p><strong>Name:</strong> ${selectedAsset.Name}</p>
            <p><strong>Type:</strong> ${selectedAsset.Type}</p>
            <p><strong>Position:</strong> (${selectedAsset.Position.X.toFixed(2)}, ${selectedAsset.Position.Y.toFixed(2)})</p>
            <p><strong>Velocity:</strong> (${selectedAsset.Velocity.X.toFixed(2)}, ${selectedAsset.Velocity.Y.toFixed(2)})</p>
            <p><strong>Speed:</strong> ${speed.toFixed(2)}</p>
        `;
    } else {
        infoPanel.innerHTML = `<p>No asset selected</p>`;
    }
}

// Calculate view bounds based on assets
function calculateViewBounds() {
    if (assets.length === 0) return;
    
    let minX = Infinity;
    let maxX = -Infinity;
    let minY = Infinity;
    let maxY = -Infinity;
    
    assets.forEach(asset => {
        minX = Math.min(minX, asset.Position.X);
        maxX = Math.max(maxX, asset.Position.X);
        minY = Math.min(minY, asset.Position.Y);
        maxY = Math.max(maxY, asset.Position.Y);
    });
    
    // Add padding
    const paddingX = (maxX - minX) * 0.1;
    const paddingY = (maxY - minY) * 0.1;
    
    viewportSettings.minX = minX - paddingX;
    viewportSettings.maxX = maxX + paddingX;
    viewportSettings.minY = minY - paddingY;
    viewportSettings.maxY = maxY + paddingY;
    
    // Maintain aspect ratio
    const canvasAspectRatio = canvas.width / canvas.height;
    const viewAspectRatio = (viewportSettings.maxX - viewportSettings.minX) / 
                           (viewportSettings.maxY - viewportSettings.minY);
    
    if (viewAspectRatio < canvasAspectRatio) {
        // Need to widen X range
        const currentWidth = viewportSettings.maxX - viewportSettings.minX;
        const targetWidth = (viewportSettings.maxY - viewportSettings.minY) * canvasAspectRatio;
        const halfDiff = (targetWidth - currentWidth) / 2;
        
        viewportSettings.minX -= halfDiff;
        viewportSettings.maxX += halfDiff;
    } else {
        // Need to increase Y range
        const currentHeight = viewportSettings.maxY - viewportSettings.minY;
        const targetHeight = (viewportSettings.maxX - viewportSettings.minX) / canvasAspectRatio;
        const halfDiff = (targetHeight - currentHeight) / 2;
        
        viewportSettings.minY -= halfDiff;
        viewportSettings.maxY += halfDiff;
    }
}

// Zoom in/out
function zoom(factor) {
    viewportSettings.autoScale = false;
    
    const centerX = (viewportSettings.minX + viewportSettings.maxX) / 2;
    const centerY = (viewportSettings.minY + viewportSettings.maxY) / 2;
    const width = viewportSettings.maxX - viewportSettings.minX;
    const height = viewportSettings.maxY - viewportSettings.minY;
    
    const newWidth = width / factor;
    const newHeight = height / factor;
    
    viewportSettings.minX = centerX - newWidth / 2;
    viewportSettings.maxX = centerX + newWidth / 2;
    viewportSettings.minY = centerY - newHeight / 2;
    viewportSettings.maxY = centerY + newHeight / 2;
    
    viewportSettings.scale *= factor;
    
    draw();
}

// Reset view
function resetView() {
    viewportSettings.autoScale = true;
    viewportSettings.scale = 1;
    calculateViewBounds();
    draw();
}

// Convert world X coordinate to screen X coordinate
function worldToScreenX(worldX) {
    return canvas.width * (worldX - viewportSettings.minX) / (viewportSettings.maxX - viewportSettings.minX);
}

// Convert world Y coordinate to screen Y coordinate
function worldToScreenY(worldY) {
    return canvas.height * (1 - (worldY - viewportSettings.minY) / (viewportSettings.maxY - viewportSettings.minY));
}

// Convert screen X coordinate to world X coordinate
function screenToWorldX(screenX) {
    return viewportSettings.minX + (screenX / canvas.width) * (viewportSettings.maxX - viewportSettings.minX);
}

// Convert screen Y coordinate to world Y coordinate
function screenToWorldY(screenY) {
    return viewportSettings.minY + ((canvas.height - screenY) / canvas.height) * (viewportSettings.maxY - viewportSettings.minY);
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', init); 