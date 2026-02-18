let canvas, ctx;
let assets = [];
let zoom = 1;
let offsetX = 0;
let offsetY = 0;
let showGrid = true;
let isDragging = false;
let lastMouseX = 0;
let lastMouseY = 0;

window.initializeUniverse = function(initialAssets) {
    canvas = document.getElementById('universe-canvas');
    if (!canvas) return;
    
    ctx = canvas.getContext('2d');
    assets = initialAssets || [];
    
    // Set up event listeners
    canvas.addEventListener('mousedown', startDrag);
    canvas.addEventListener('mousemove', drag);
    canvas.addEventListener('mouseup', endDrag);
    canvas.addEventListener('wheel', handleZoom);
    
    // Initial render
    render();
};

window.updateUniverse = function(newAssets) {
    assets = newAssets || [];
    render();
};

window.zoomIn = function() {
    zoom *= 1.2;
    render();
};

window.zoomOut = function() {
    zoom /= 1.2;
    render();
};

window.resetView = function() {
    zoom = 1;
    offsetX = 0;
    offsetY = 0;
    render();
};

window.toggleGrid = function() {
    showGrid = !showGrid;
    render();
};

function startDrag(e) {
    isDragging = true;
    lastMouseX = e.clientX;
    lastMouseY = e.clientY;
    canvas.style.cursor = 'grabbing';
}

function drag(e) {
    if (!isDragging) return;
    
    const deltaX = e.clientX - lastMouseX;
    const deltaY = e.clientY - lastMouseY;
    
    offsetX += deltaX;
    offsetY += deltaY;
    
    lastMouseX = e.clientX;
    lastMouseY = e.clientY;
    
    render();
}

function endDrag() {
    isDragging = false;
    canvas.style.cursor = 'grab';
}

function handleZoom(e) {
    e.preventDefault();
    const zoomFactor = e.deltaY > 0 ? 0.9 : 1.1;
    zoom *= zoomFactor;
    render();
}

function render() {
    if (!canvas || !ctx) return;
    
    // Clear canvas
    ctx.fillStyle = '#000000';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    
    // Save context
    ctx.save();
    
    // Apply transformations
    ctx.translate(canvas.width / 2 + offsetX, canvas.height / 2 + offsetY);
    ctx.scale(zoom, zoom);
    
    // Draw grid if enabled
    if (showGrid) {
        drawGrid();
    }
    
    // Draw assets
    assets.forEach(asset => {
        drawAsset(asset);
    });
    
    // Restore context
    ctx.restore();
    
    // Draw UI overlay
    drawUI();
}

function drawGrid() {
    ctx.strokeStyle = 'rgba(255, 255, 255, 0.1)';
    ctx.lineWidth = 1 / zoom;
    
    const gridSize = 50;
    const startX = Math.floor(-canvas.width / (2 * zoom) / gridSize) * gridSize;
    const endX = Math.ceil(canvas.width / (2 * zoom) / gridSize) * gridSize;
    const startY = Math.floor(-canvas.height / (2 * zoom) / gridSize) * gridSize;
    const endY = Math.ceil(canvas.height / (2 * zoom) / gridSize) * gridSize;
    
    ctx.beginPath();
    for (let x = startX; x <= endX; x += gridSize) {
        ctx.moveTo(x, startY);
        ctx.lineTo(x, endY);
    }
    for (let y = startY; y <= endY; y += gridSize) {
        ctx.moveTo(startX, y);
        ctx.lineTo(endX, y);
    }
    ctx.stroke();
}

function drawAsset(asset) {
    if (!asset.position && !asset.gridPosition) return;
    
    // Get position (prefer grid coordinates)
    let x, y;
    if (asset.gridPosition) {
        x = asset.gridPosition.x * 10; // Scale grid coordinates
        y = asset.gridPosition.y * 10;
    } else if (asset.position) {
        x = asset.position.x;
        y = asset.position.y;
    } else {
        return;
    }
    
    // Get asset color and size based on type
    const { color, size } = getAssetStyle(asset.type);
    
    // Draw asset
    ctx.fillStyle = color;
    ctx.beginPath();
    
    switch (asset.type) {
        case 'Star':
            // Draw star with rays
            drawStar(x, y, size);
            break;
        case 'Planet':
            // Draw planet
            ctx.arc(x, y, size, 0, 2 * Math.PI);
            ctx.fill();
            break;
        case 'Ship':
            // Draw ship as triangle
            drawShip(x, y, size);
            break;
        case 'Asteroid':
            // Draw asteroid as irregular shape
            drawAsteroid(x, y, size);
            break;
        case 'Space Station':
            // Draw space station as square
            ctx.fillRect(x - size/2, y - size/2, size, size);
            break;
        default:
            // Default circle
            ctx.arc(x, y, size, 0, 2 * Math.PI);
            ctx.fill();
    }
    
    // Draw label
    if (zoom > 0.5) {
        ctx.fillStyle = 'white';
        ctx.font = `${12 / zoom}px Arial`;
        ctx.textAlign = 'center';
        ctx.fillText(asset.name || asset.id, x, y + size + 15 / zoom);
    }
}

function getAssetStyle(type) {
    switch (type) {
        case 'Star':
            return { color: '#FFD700', size: 20 };
        case 'Planet':
            return { color: '#4CAF50', size: 15 };
        case 'Ship':
            return { color: '#2196F3', size: 8 };
        case 'Asteroid':
            return { color: '#9E9E9E', size: 6 };
        case 'Space Station':
            return { color: '#E91E63', size: 12 };
        default:
            return { color: '#FFFFFF', size: 5 };
    }
}

function drawStar(x, y, size) {
    const spikes = 8;
    const outerRadius = size;
    const innerRadius = size * 0.5;
    
    ctx.beginPath();
    for (let i = 0; i < spikes * 2; i++) {
        const radius = i % 2 === 0 ? outerRadius : innerRadius;
        const angle = (i * Math.PI) / spikes;
        const px = x + Math.cos(angle) * radius;
        const py = y + Math.sin(angle) * radius;
        
        if (i === 0) {
            ctx.moveTo(px, py);
        } else {
            ctx.lineTo(px, py);
        }
    }
    ctx.closePath();
    ctx.fill();
}

function drawShip(x, y, size) {
    ctx.beginPath();
    ctx.moveTo(x, y - size);
    ctx.lineTo(x - size * 0.6, y + size * 0.6);
    ctx.lineTo(x + size * 0.6, y + size * 0.6);
    ctx.closePath();
    ctx.fill();
}

function drawAsteroid(x, y, size) {
    const points = 6;
    ctx.beginPath();
    for (let i = 0; i < points; i++) {
        const angle = (i * 2 * Math.PI) / points;
        const radius = size * (0.8 + Math.random() * 0.4);
        const px = x + Math.cos(angle) * radius;
        const py = y + Math.sin(angle) * radius;
        
        if (i === 0) {
            ctx.moveTo(px, py);
        } else {
            ctx.lineTo(px, py);
        }
    }
    ctx.closePath();
    ctx.fill();
}

function drawUI() {
    // Draw zoom level
    ctx.fillStyle = 'rgba(0, 0, 0, 0.7)';
    ctx.fillRect(10, 10, 120, 30);
    ctx.fillStyle = 'white';
    ctx.font = '14px Arial';
    ctx.textAlign = 'left';
    ctx.fillText(`Zoom: ${(zoom * 100).toFixed(0)}%`, 15, 30);
    
    // Draw asset count
    ctx.fillStyle = 'rgba(0, 0, 0, 0.7)';
    ctx.fillRect(10, 50, 150, 30);
    ctx.fillStyle = 'white';
    ctx.fillText(`Assets: ${assets.length}`, 15, 70);
} 