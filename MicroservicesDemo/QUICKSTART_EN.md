# 🚀 5-Minute Quick Start Guide

## Step 1: Start Services (1 min)

```bash
cd /home/morris/dev/openTelemetry/MicroservicesDemo
./start-microservices.sh
```

**Expected output**:
```
✅ All services are running!

📍 Service URLs:
  🛒 Order Service:     http://localhost:5001
  💳 Payment Service:   http://localhost:5002
  📦 Inventory Service: http://localhost:5003
  🔍 Jaeger UI:         http://localhost:16686
```

---

## Step 2: Send Test Requests (1 min)

Open a **new terminal** and run:

```bash
cd /home/morris/dev/openTelemetry/MicroservicesDemo
./test-microservices.sh
```

**Expected output**:
```
✅ Test completed!

📊 View traces in Jaeger UI:
   http://localhost:16686
```

---

## Step 3: View in Jaeger (3 min)

### 3.1 Open Jaeger UI

Browser: **http://localhost:16686**

### 3.2 Find Traces

1. Left sidebar "Service" dropdown → Select `order-service`
2. Click **"Find Traces"** button
3. See list of trace records

### 3.3 View Call Chain

Click any Trace to see:

```
POST /api/orders/create [250ms]
  order-service
  │
  ├─ HTTP POST /api/payment/process [180ms]
  │   payment-service
  │   │
  │   └─ HTTP GET /api/inventory/check [60ms]
  │       inventory-service
```

### 3.4 Key Observations

✅ **Trace ID Consistency**: All three services share the same Trace ID  
✅ **Service Names**: Each Span clearly shows which service it belongs to  
✅ **Timeline**: Visualizes execution time for each service  
✅ **Dependencies**: Parent-child relationships are clearly visible  

---

## Step 4: Stop Services

```bash
./stop-microservices.sh
```

---

## 🎯 Single-Line Test Command

If you want to send a single request manually:

```bash
curl -X POST http://localhost:5001/api/orders/create \
     -H 'Content-Type: application/json' \
     -d '{"userId":"morris","productId":"laptop","amount":1299.99}' | jq
```

---

## 🔍 View Logs

```bash
# Inventory Service logs
tail -f /tmp/inventory-service.log

# Payment Service logs
tail -f /tmp/payment-service.log

# Order Service logs
tail -f /tmp/order-service.log
```

---

## ❓ Troubleshooting

### Issue: Port Already in Use

```bash
# Find processes using the ports
lsof -i :5001
lsof -i :5002
lsof -i :5003

# Stop all services
./stop-microservices.sh

# Restart
./start-microservices.sh
```

### Issue: Jaeger Cannot Access

```bash
# Check Docker containers
cd ../otel-lab
docker compose ps

# If not running, start it
docker compose up -d
```

### Issue: Service Startup Failed

```bash
# View detailed logs
cat /tmp/order-service.log
cat /tmp/payment-service.log
cat /tmp/inventory-service.log
```

---

## 📊 Demo Tips

### For Technical Teams

1. **Show Trace Context Propagation**
   - View HTTP Headers in browser developer tools
   - Find the `traceparent` header

2. **Show Sampling Strategy**
   - Explain current 100% sampling (for demo)
   - Production environments typically use 1-10%

3. **Show Performance Analysis**
   - Click each Span to view detailed information
   - Identify the slowest service

### For Non-Technical Teams

1. **Simple Analogy**
   "Just like package tracking, you can see which stations the package passes through and how long it takes at each station."

2. **Business Value**
   "When users complain about slow orders, we can immediately identify whether it's the payment or inventory check that's slow."

3. **Visual Impact**
   Directly show Jaeger UI's timeline, very intuitive.

---

## ✅ Done!

You've successfully run a complete microservices distributed tracing demo!

**Next Steps**:
- Try modifying service code to add more business logic
- Try adding error handling to see how Jaeger displays errors
- Try adding more Tags and Events

**More Documentation**:
- [README_EN.md](./README_EN.md) - Complete documentation
- [../跨服務追蹤演示方案.md](../跨服務追蹤演示方案.md) - Other solutions

---

**Good luck with your demo!** 🎉
