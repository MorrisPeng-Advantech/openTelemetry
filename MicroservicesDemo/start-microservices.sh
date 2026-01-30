#!/bin/bash

echo "🚀 Starting Microservices Demo..."

# Check if OTLP Collector is running
if ! docker ps | grep -q otel-collector; then
    echo "📦 Starting OTLP Collector and Jaeger..."
    cd ../otel-lab
    docker compose up -d
    cd ../MicroservicesDemo
    echo "⏳ Waiting for Docker containers to start..."
    sleep 5
else
    echo "✅ OTLP Collector is already running"
fi

# Clean up old processes
pkill -f "dotnet.*InventoryAPI" 2>/dev/null || true
pkill -f "dotnet.*PaymentAPI" 2>/dev/null || true
pkill -f "dotnet.*OrderAPI" 2>/dev/null || true
sleep 2

# Start three microservices (background)
echo ""
echo "📦 Starting Inventory Service (Port 5003)..."
cd InventoryAPI
dotnet run > /tmp/inventory-service.log 2>&1 &
INVENTORY_PID=$!
echo "   PID: $INVENTORY_PID"

sleep 3

echo "💳 Starting Payment Service (Port 5002)..."
cd ../PaymentAPI
dotnet run > /tmp/payment-service.log 2>&1 &
PAYMENT_PID=$!
echo "   PID: $PAYMENT_PID"

sleep 3

echo "🛒 Starting Order Service (Port 5001)..."
cd ../OrderAPI
dotnet run > /tmp/order-service.log 2>&1 &
ORDER_PID=$!
echo "   PID: $ORDER_PID"

sleep 5

echo ""
echo "✅ All services are running!"
echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "📍 Service URLs:"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "  🛒 Order Service:     http://localhost:5001"
echo "  💳 Payment Service:   http://localhost:5002"
echo "  📦 Inventory Service: http://localhost:5003"
echo "  🔍 Jaeger UI:         http://localhost:16686"
echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "🧪 Test Commands:"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""
echo "  # Single request"
echo "  curl -X POST http://localhost:5001/api/orders/create \\"
echo "       -H 'Content-Type: application/json' \\"
echo "       -d '{\"userId\":\"user001\",\"productId\":\"prod123\",\"amount\":99.99}'"
echo ""
echo "  # Batch test"
echo "  ./test-microservices.sh"
echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "📋 Process IDs:"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "  Inventory: $INVENTORY_PID"
echo "  Payment:   $PAYMENT_PID"
echo "  Order:     $ORDER_PID"
echo ""
echo "To stop services:"
echo "  kill $INVENTORY_PID $PAYMENT_PID $ORDER_PID"
echo ""
echo "Or run:"
echo "  ./stop-microservices.sh"
echo ""

# Save PIDs to file
echo "$INVENTORY_PID" > /tmp/inventory-service.pid
echo "$PAYMENT_PID" > /tmp/payment-service.pid
echo "$ORDER_PID" > /tmp/order-service.pid

echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "✅ Services running in background"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
