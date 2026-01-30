# Microservices Cross-Service Tracing Demo

> **OpenTelemetry Distributed Tracing Complete Demo**  
> Three Microservices: Order → Payment → Inventory

---

## 🎯 Demo Objective

Demonstrate how OpenTelemetry tracks requests across multiple microservices to achieve complete distributed tracing.

## 📦 Service Architecture

```
┌──────────────┐      ┌──────────────┐      ┌──────────────┐
│   OrderAPI   │ ───> │  PaymentAPI  │ ───> │ InventoryAPI │
│  (Port 5001) │      │  (Port 5002) │      │  (Port 5003) │
└──────┬───────┘      └──────┬───────┘      └──────┬───────┘
       │                     │                     │
       └─────────────────────┴─────────────────────┘
                             ↓
                    ┌─────────────────┐
                    │ OTLP Collector  │
                    │  (Port 4317)    │
                    └────────┬─────────┘
                             ↓
                    ┌─────────────────┐
                    │     Jaeger      │
                    │  (Port 16686)   │
                    └─────────────────┘
```

## 🚀 Quick Start

### 1️⃣ Start All Services

```bash
./start-microservices.sh
```

This script will:
- ✅ Start OTLP Collector and Jaeger (if not running)
- ✅ Start three microservices
- ✅ Display all service URLs and PIDs

### 2️⃣ Test Cross-Service Tracing

```bash
./test-microservices.sh
```

This script will:
- ✅ Check service status
- ✅ Send 5 test orders
- ✅ Display results for each order

### 3️⃣ View in Jaeger UI

Open browser: http://localhost:16686

**Steps to view**:
1. Select service: `order-service`
2. Click "Find Traces"
3. Click any Trace to view the complete call chain

**Expected result**:
```
POST /api/orders/create [250ms] (order-service)
  ├─ HTTP POST /api/payment/process [180ms] (payment-service)
  │   └─ HTTP GET /api/inventory/check [60ms] (inventory-service)
  │
  └─ Complete 3-layer cross-service call chain
```

### 4️⃣ Stop All Services

```bash
./stop-microservices.sh
```

---

## 📋 Manual Testing

### Test Single Request

```bash
curl -X POST http://localhost:5001/api/orders/create \
     -H 'Content-Type: application/json' \
     -d '{"userId":"user001","productId":"prod123","amount":99.99}'
```

### Test Each Service

```bash
# Check Inventory Service
curl "http://localhost:5003/api/inventory/check?productId=prod123"

# Check Payment Service
curl -X POST http://localhost:5002/api/payment/process \
     -H 'Content-Type: application/json' \
     -d '{"productId":"prod123","amount":99.99}'

# Check Order Service
curl -X POST http://localhost:5001/api/orders/create \
     -H 'Content-Type: application/json' \
     -d '{"userId":"user001","productId":"prod123","amount":99.99}'
```

---

## 🔍 Technical Details

### OpenTelemetry Configuration

Each service is configured with:

```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("service-name"))  // Different service names
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()      // Auto-trace HTTP requests
            .AddHttpClientInstrumentation()      // Auto-trace HttpClient
            .SetSampler(new TraceIdRatioBasedSampler(1.0))  // 100% sampling
            .AddOtlpExporter(opt =>
            {
                opt.Endpoint = new Uri("http://localhost:4317");
            });
    });
```

### Trace Context Propagation

OpenTelemetry automatically propagates Trace Context via HTTP Headers:

```http
traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01
            └─ Trace ID ──────────────────┘ └─ Span ID ─┘
```

**Key Points**:
- ✅ Same Trace ID remains consistent across all services
- ✅ Each service creates a new Span ID
- ✅ Parent-child relationship established between Spans

---

## 📊 Business Flow

### Order Creation Flow

```
1. User sends request to OrderAPI
   POST /api/orders/create
   └─ userId, productId, amount

2. OrderAPI creates order
   └─ Generate orderId
   └─ Call PaymentAPI

3. PaymentAPI processes payment
   └─ Call InventoryAPI to check stock
   └─ Process payment logic
   └─ Return payment result

4. InventoryAPI checks inventory
   └─ Query stock quantity
   └─ Return inventory status

5. All results returned to user
   └─ Complete order information
   └─ Payment result
   └─ Inventory status
```

---

## 🎯 Demo Key Points

### For Audience

**1. Trace ID Consistency** (30 sec)
"See, this Trace ID is identical across all three services, proving they're part of the same request."

**2. Timeline Visualization** (30 sec)
"The timeline clearly shows: Order service 250ms, Payment service takes 180ms, Inventory check takes 60ms."

**3. Performance Bottleneck Detection** (30 sec)
"If the payment service slows down, we can immediately see where the problem is, no guessing needed."

**4. Error Tracking** (30 sec)
"If any service fails, Jaeger will mark it red and display error information."

---

## 🔧 Troubleshooting

### Services Won't Start

```bash
# Check if ports are in use
lsof -i :5001
lsof -i :5002
lsof -i :5003

# Stop old processes
./stop-microservices.sh

# Restart
./start-microservices.sh
```

### Jaeger Cannot Connect

```bash
# Check Docker containers
cd ../otel-lab
docker compose ps

# Restart Docker containers
docker compose restart
```

### View Service Logs

```bash
# Inventory Service
tail -f /tmp/inventory-service.log

# Payment Service
tail -f /tmp/payment-service.log

# Order Service
tail -f /tmp/order-service.log
```

---

## 📚 Learning Resources

- [OpenTelemetry Official Documentation](https://opentelemetry.io/docs/)
- [W3C Trace Context Specification](https://www.w3.org/TR/trace-context/)
- [Jaeger Documentation](https://www.jaegertracing.io/docs/)

---

## ✅ Checklist

Before demo:

- [ ] OTLP Collector is running
- [ ] Jaeger UI is accessible
- [ ] All three microservices are started
- [ ] Test script executed successfully
- [ ] Traces visible in Jaeger

---

**Author**: Morris  
**Created**: 2026-01-30  
**Version**: 1.0
