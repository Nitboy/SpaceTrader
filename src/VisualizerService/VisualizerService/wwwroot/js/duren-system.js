let canvas;
let ctx;
let zoom = 1;
let offsetX = 0;
let offsetY = 0;
let showGrid = true;
let isDragging = false;
let lastMouseX = 0;
let lastMouseY = 0;
let blazorSelectionRef = null;

const state = {
    staticAssets: [],
    ships: []
};

const shipTrails = new Map();
const MAX_TRAIL_LENGTH = 20;

function ensureCanvas() {
    if (canvas && ctx) {
        return true;
    }

    canvas = document.getElementById('duren-canvas');
    if (!canvas) {
        return false;
    }

    ctx = canvas.getContext('2d');

    canvas.addEventListener('mousedown', startDrag);
    canvas.addEventListener('mousemove', drag);
    canvas.addEventListener('mouseup', endDrag);
    canvas.addEventListener('mouseleave', endDrag);
    canvas.addEventListener('wheel', handleZoom, { passive: false });
    canvas.addEventListener('click', handleCanvasClick);

    canvas.style.cursor = 'grab';
    return true;
}

window.initializeDurenSystem = function(initialState) {
    if (!ensureCanvas()) {
        return;
    }

    applyState(initialState);
    render();
};

window.updateDurenSystem = function(newState) {
    if (!ensureCanvas()) {
        return;
    }

    applyState(newState);
    render();
};

window.updateShipPosition = function(ship) {
    if (!ensureCanvas() || !ship || !ship.id) {
        return;
    }

    const index = state.ships.findIndex(s => s.id === ship.id);
    if (index >= 0) {
        state.ships[index] = ship;
    } else {
        state.ships.push(ship);
    }

    updateShipTrail(ship);
    render();
};

window.processBatchUpdate = function(batchUpdate) {
    if (!ensureCanvas() || !batchUpdate) {
        return;
    }

    const ships = Array.isArray(batchUpdate.ships) ? batchUpdate.ships : [];
    const assets = Array.isArray(batchUpdate.assets) ? batchUpdate.assets : [];

    for (const ship of ships) {
        if (!ship || !ship.id) {
            continue;
        }

        const index = state.ships.findIndex(s => s.id === ship.id);
        if (index >= 0) {
            state.ships[index] = ship;
        } else {
            state.ships.push(ship);
        }

        updateShipTrail(ship);
    }

    for (const asset of assets) {
        if (!asset || !asset.id) {
            continue;
        }

        const index = state.staticAssets.findIndex(a => a.id === asset.id);
        if (index >= 0) {
            state.staticAssets[index] = asset;
        } else {
            state.staticAssets.push(asset);
        }
    }

    render();
};

window.processCompressedBatchUpdate = function(compressedData) {
    if (!window.pako) {
        console.warn('pako is not loaded; compressed batch ignored.');
        return;
    }

    try {
        const bytes = new Uint8Array(compressedData);
        const json = window.pako.inflate(bytes, { to: 'string' });
        const batch = JSON.parse(json);
        window.processBatchUpdate(batch);
    } catch (error) {
        console.error('Error processing compressed batch:', error);
    }
};

window.zoomIn = function() {
    zoom = Math.min(zoom * 1.2, 5);
    render();
};

window.zoomOut = function() {
    zoom = Math.max(zoom / 1.2, 0.2);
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

window.setBlazorSelectionInterop = function(dotNetRef) {
    blazorSelectionRef = dotNetRef;
};

function applyState(newState) {
    if (!newState) {
        state.staticAssets = [];
        state.ships = [];
        return;
    }

    state.staticAssets = Array.isArray(newState.staticAssets)
        ? newState.staticAssets
        : Array.isArray(newState.StaticAssets)
            ? newState.StaticAssets
            : [];

    state.ships = Array.isArray(newState.ships)
        ? newState.ships
        : Array.isArray(newState.Ships)
            ? newState.Ships
            : [];
}

function startDrag(e) {
    isDragging = true;
    lastMouseX = e.clientX;
    lastMouseY = e.clientY;
    canvas.style.cursor = 'grabbing';
}

function drag(e) {
    if (!isDragging) {
        return;
    }

    const deltaX = e.clientX - lastMouseX;
    const deltaY = e.clientY - lastMouseY;

    offsetX += deltaX;
    offsetY += deltaY;

    lastMouseX = e.clientX;
    lastMouseY = e.clientY;

    render();
}

function endDrag() {
    if (!canvas) {
        return;
    }

    isDragging = false;
    canvas.style.cursor = 'grab';
}

function handleZoom(e) {
    e.preventDefault();

    const factor = e.deltaY > 0 ? 0.9 : 1.1;
    zoom = Math.max(0.2, Math.min(zoom * factor, 5));

    render();
}

function render() {
    if (!canvas || !ctx) {
        return;
    }

    ctx.fillStyle = '#000011';
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    ctx.save();
    ctx.translate(canvas.width / 2 + offsetX, canvas.height / 2 + offsetY);
    ctx.scale(zoom, zoom);

    if (showGrid) {
        drawGrid();
    }

    for (const asset of state.staticAssets) {
        drawAsset(asset);
    }

    for (const ship of state.ships) {
        drawShip(ship);
        drawTrail(ship.id);
        drawVelocity(ship);
    }

    ctx.restore();
    drawOverlay();
}

function drawGrid() {
    ctx.strokeStyle = 'rgba(100, 150, 255, 0.2)';
    ctx.lineWidth = 1 / zoom;

    const gridSize = 50;
    const bounds = 500;

    ctx.beginPath();
    for (let x = -bounds; x <= bounds; x += gridSize) {
        ctx.moveTo(x, -bounds);
        ctx.lineTo(x, bounds);
    }
    for (let y = -bounds; y <= bounds; y += gridSize) {
        ctx.moveTo(-bounds, y);
        ctx.lineTo(bounds, y);
    }
    ctx.stroke();
}

function drawAsset(asset) {
    if (!asset || !asset.position) {
        return;
    }

    const x = asset.position.x * 10;
    const y = asset.position.y * 10;
    const style = getAssetStyle(asset.type);

    ctx.fillStyle = style.color;

    switch ((asset.type || '').toLowerCase()) {
        case 'star':
            drawStar(x, y, style.size);
            break;
        case 'station':
            drawStation(x, y, style.size);
            break;
        case 'asteroid':
            drawAsteroid(x, y, style.size);
            break;
        default:
            ctx.beginPath();
            ctx.arc(x, y, style.size, 0, 2 * Math.PI);
            ctx.fill();
            break;
    }

    if (zoom >= 1) {
        ctx.fillStyle = '#ffffff';
        ctx.font = `${12 / zoom}px Arial`;
        ctx.textAlign = 'center';
        ctx.fillText(asset.name || asset.id || 'asset', x, y + style.size + 12 / zoom);
    }
}

function drawShip(ship) {
    if (!ship || !ship.position) {
        return;
    }

    const x = ship.position.x * 10;
    const y = ship.position.y * 10;
    const angle = ship.velocity ? Math.atan2(ship.velocity.y, ship.velocity.x) : 0;
    const size = 8;

    ctx.save();
    ctx.translate(x, y);
    ctx.rotate(angle);

    ctx.fillStyle = '#00ff88';
    ctx.beginPath();
    ctx.moveTo(size, 0);
    ctx.lineTo(-size / 2, -size / 2);
    ctx.lineTo(-size / 2, size / 2);
    ctx.closePath();
    ctx.fill();

    ctx.restore();

    if (zoom >= 1) {
        ctx.fillStyle = '#ffffff';
        ctx.font = `${10 / zoom}px Arial`;
        ctx.textAlign = 'center';
        ctx.fillText(ship.name || ship.id || 'ship', x, y + size + 12 / zoom);
    }
}

function drawVelocity(ship) {
    if (!ship || !ship.position || !ship.velocity) {
        return;
    }

    if (ship.velocity.x === 0 && ship.velocity.y === 0) {
        return;
    }

    const x = ship.position.x * 10;
    const y = ship.position.y * 10;
    const vx = ship.velocity.x * 20;
    const vy = ship.velocity.y * 20;

    ctx.strokeStyle = 'rgba(255, 255, 0, 0.6)';
    ctx.lineWidth = 2 / zoom;

    ctx.beginPath();
    ctx.moveTo(x, y);
    ctx.lineTo(x + vx, y + vy);
    ctx.stroke();
}

function drawTrail(shipId) {
    const trail = shipTrails.get(shipId);
    if (!trail || trail.length < 2) {
        return;
    }

    ctx.strokeStyle = 'rgba(0, 255, 255, 0.25)';
    ctx.lineWidth = 1.5 / zoom;

    ctx.beginPath();
    ctx.moveTo(trail[0].x * 10, trail[0].y * 10);

    for (let i = 1; i < trail.length; i++) {
        ctx.lineTo(trail[i].x * 10, trail[i].y * 10);
    }

    ctx.stroke();
}

function updateShipTrail(ship) {
    if (!ship || !ship.id || !ship.position) {
        return;
    }

    if (!shipTrails.has(ship.id)) {
        shipTrails.set(ship.id, []);
    }

    const trail = shipTrails.get(ship.id);
    trail.push({ x: ship.position.x, y: ship.position.y });

    if (trail.length > MAX_TRAIL_LENGTH) {
        trail.shift();
    }
}

function drawStar(x, y, size) {
    ctx.fillStyle = '#ffff00';
    ctx.beginPath();
    ctx.arc(x, y, size, 0, 2 * Math.PI);
    ctx.fill();
}

function drawStation(x, y, size) {
    ctx.fillStyle = '#888888';
    ctx.fillRect(x - size / 2, y - size / 2, size, size);
}

function drawAsteroid(x, y, size) {
    ctx.fillStyle = '#666666';
    ctx.beginPath();
    ctx.arc(x, y, size, 0, 2 * Math.PI);
    ctx.fill();
}

function drawOverlay() {
    if (!canvas || !ctx) {
        return;
    }

    ctx.fillStyle = 'rgba(0, 0, 0, 0.6)';
    ctx.fillRect(10, 10, 180, 70);

    ctx.fillStyle = '#ffffff';
    ctx.font = '12px monospace';
    ctx.fillText(`Zoom: ${zoom.toFixed(2)}x`, 20, 30);
    ctx.fillText(`Assets: ${state.staticAssets.length}`, 20, 50);
    ctx.fillText(`Ships: ${state.ships.length}`, 20, 68);
}

function getAssetStyle(type) {
    switch ((type || '').toLowerCase()) {
        case 'star':
            return { color: '#ffff00', size: 20 };
        case 'planet':
            return { color: '#4488ff', size: 14 };
        case 'station':
            return { color: '#888888', size: 12 };
        case 'asteroid':
            return { color: '#666666', size: 8 };
        default:
            return { color: '#ffffff', size: 10 };
    }
}

function handleCanvasClick(e) {
    if (!canvas || !blazorSelectionRef) {
        return;
    }

    const rect = canvas.getBoundingClientRect();
    const mouseX = (e.clientX - rect.left - canvas.width / 2 - offsetX) / zoom;
    const mouseY = (e.clientY - rect.top - canvas.height / 2 - offsetY) / zoom;

    const threshold = 20;
    let nearest = null;
    let minDist = threshold;

    for (const asset of state.staticAssets) {
        if (!asset.position) {
            continue;
        }

        const x = asset.position.x * 10;
        const y = asset.position.y * 10;
        const dist = Math.hypot(mouseX - x, mouseY - y);

        if (dist < minDist) {
            nearest = { type: 'asset', data: asset };
            minDist = dist;
        }
    }

    for (const ship of state.ships) {
        if (!ship.position) {
            continue;
        }

        const x = ship.position.x * 10;
        const y = ship.position.y * 10;
        const dist = Math.hypot(mouseX - x, mouseY - y);

        if (dist < minDist) {
            nearest = { type: 'ship', data: ship };
            minDist = dist;
        }
    }

    if (!nearest) {
        return;
    }

    if (nearest.type === 'asset') {
        blazorSelectionRef.invokeMethodAsync('OnCanvasAssetSelected', nearest.data);
    } else {
        blazorSelectionRef.invokeMethodAsync('OnCanvasShipSelected', nearest.data);
    }
}
