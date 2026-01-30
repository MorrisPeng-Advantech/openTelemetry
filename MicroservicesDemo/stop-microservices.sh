#!/bin/bash

echo "🛑 Stopping all microservices..."

# Read PIDs from file and stop services
if [ -f /tmp/order-service.pid ]; then
    ORDER_PID=$(cat /tmp/order-service.pid)
    kill $ORDER_PID 2>/dev/null && echo "✓ Order Service stopped (PID: $ORDER_PID)"
    rm /tmp/order-service.pid
fi

if [ -f /tmp/payment-service.pid ]; then
    PAYMENT_PID=$(cat /tmp/payment-service.pid)
    kill $PAYMENT_PID 2>/dev/null && echo "✓ Payment Service stopped (PID: $PAYMENT_PID)"
    rm /tmp/payment-service.pid
fi

if [ -f /tmp/inventory-service.pid ]; then
    INVENTORY_PID=$(cat /tmp/inventory-service.pid)
    kill $INVENTORY_PID 2>/dev/null && echo "✓ Inventory Service stopped (PID: $INVENTORY_PID)"
    rm /tmp/inventory-service.pid
fi

# Ensure all related processes are cleaned up
pkill -f "dotnet.*InventoryAPI" 2>/dev/null
pkill -f "dotnet.*PaymentAPI" 2>/dev/null
pkill -f "dotnet.*OrderAPI" 2>/dev/null

echo ""
echo "✅ All services stopped"
