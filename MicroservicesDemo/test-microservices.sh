#!/bin/bash

echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "🧪 Testing Cross-Service Tracing"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""

# Check if services are running
check_service() {
    local port=$1
    local name=$2
    if curl -s http://localhost:$port/ > /dev/null 2>&1; then
        echo "✅ $name is running"
        return 0
    else
        echo "❌ $name is NOT running (Port $port)"
        return 1
    fi
}

echo "Checking service status..."
check_service 5003 "Inventory Service" || exit 1
check_service 5002 "Payment Service" || exit 1
check_service 5001 "Order Service" || exit 1

echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "Sending test requests..."
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""

for i in {1..5}; do
  echo "[$i/5] Creating order..."
  
  USER_ID=$(printf "user%03d" $i)
  PRODUCT_ID="prod$i"
  AMOUNT=$(echo "$i * 10 + 89.99" | bc)
  
  RESPONSE=$(curl -s -X POST http://localhost:5001/api/orders/create \
       -H 'Content-Type: application/json' \
       -d "{\"userId\":\"$USER_ID\",\"productId\":\"$PRODUCT_ID\",\"amount\":$AMOUNT}")
  
  # Check if successful
  if echo "$RESPONSE" | grep -q "orderId"; then
    ORDER_ID=$(echo "$RESPONSE" | grep -o '"orderId":"[^"]*"' | cut -d'"' -f4)
    echo "  ✅ Order created: $ORDER_ID"
    echo "  👤 User: $USER_ID"
    echo "  📦 Product: $PRODUCT_ID"
    echo "  💰 Amount: \$$AMOUNT"
  else
    echo "  ❌ Creation failed"
    echo "  Response: $RESPONSE"
  fi
  
  echo ""
  sleep 1
done

echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "✅ Test completed!"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""
echo "📊 View traces in Jaeger UI:"
echo "   http://localhost:16686"
echo ""
echo "🔍 Steps to view:"
echo "   1. Select service: order-service"
echo "   2. Click 'Find Traces'"
echo "   3. Click any trace to see the full call chain"
echo ""
echo "Expected result:"
echo "   order-service → payment-service → inventory-service"
echo ""
