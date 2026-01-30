# 微服務跨服務追蹤演示

> **OpenTelemetry 分布式追蹤完整演示**  
> 三個微服務：訂單 → 支付 → 庫存

---

## 🎯 演示目標

展示 OpenTelemetry 如何追踪跨越多個微服務的請求，實現完整的分布式追蹤。

## 📦 服務架構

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

## 🚀 快速開始

### 1️⃣ 啟動所有服務

```bash
./start-microservices.sh
```

這個腳本會：
- ✅ 啟動 OTLP Collector 和 Jaeger（如果未運行）
- ✅ 啟動三個微服務
- ✅ 顯示所有服務地址和 PID

### 2️⃣ 測試跨服務追蹤

```bash
./test-microservices.sh
```

這個腳本會：
- ✅ 檢查服務狀態
- ✅ 發送 5 個測試訂單
- ✅ 顯示每個訂單的結果

### 3️⃣ 在 Jaeger UI 中查看

打開瀏覽器：http://localhost:16686

**查看步驟**:
1. 選擇服務：`order-service`
2. 點擊 "Find Traces"
3. 點擊任意 Trace 查看完整調用鏈

**期望看到**:
```
POST /api/orders/create [250ms] (order-service)
  ├─ HTTP POST /api/payment/process [180ms] (payment-service)
  │   └─ HTTP GET /api/inventory/check [60ms] (inventory-service)
  │
  └─ 完整的 3 層跨服務調用鏈
```

### 4️⃣ 停止所有服務

```bash
./stop-microservices.sh
```

---

## 📋 手動測試

### 測試單個請求

```bash
curl -X POST http://localhost:5001/api/orders/create \
     -H 'Content-Type: application/json' \
     -d '{"userId":"user001","productId":"prod123","amount":99.99}'
```

### 測試每個服務

```bash
# 檢查 Inventory Service
curl "http://localhost:5003/api/inventory/check?productId=prod123"

# 檢查 Payment Service
curl -X POST http://localhost:5002/api/payment/process \
     -H 'Content-Type: application/json' \
     -d '{"productId":"prod123","amount":99.99}'

# 檢查 Order Service
curl -X POST http://localhost:5001/api/orders/create \
     -H 'Content-Type: application/json' \
     -d '{"userId":"user001","productId":"prod123","amount":99.99}'
```

---

## 🔍 技術細節

### OpenTelemetry 配置

每個服務都配置了：

```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("service-name"))  // 不同的服務名稱
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()      // 自動追踪 HTTP 請求
            .AddHttpClientInstrumentation()      // 自動追踪 HttpClient
            .SetSampler(new TraceIdRatioBasedSampler(1.0))  // 100% 採樣
            .AddOtlpExporter(opt =>
            {
                opt.Endpoint = new Uri("http://localhost:4317");
            });
    });
```

### Trace Context 傳遞

OpenTelemetry 自動透過 HTTP Header 傳遞 Trace Context：

```http
traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01
            └─ Trace ID ──────────────────┘ └─ Span ID ─┘
```

**關鍵**:
- ✅ 相同的 Trace ID 在所有服務中保持一致
- ✅ 每個服務創建新的 Span ID
- ✅ Span 之間建立父子關係

---

## 📊 業務流程

### 訂單創建流程

```
1. 用戶發送請求到 OrderAPI
   POST /api/orders/create
   └─ userId, productId, amount

2. OrderAPI 創建訂單
   └─ 生成 orderId
   └─ 調用 PaymentAPI

3. PaymentAPI 處理支付
   └─ 調用 InventoryAPI 檢查庫存
   └─ 處理支付邏輯
   └─ 返回支付結果

4. InventoryAPI 檢查庫存
   └─ 查詢庫存數量
   └─ 返回庫存狀態

5. 所有結果返回給用戶
   └─ 完整的訂單信息
   └─ 支付結果
   └─ 庫存狀態
```

---

## 🎯 演示要點

### 對聽眾說明

**1. Trace ID 一致性** (30 秒)
"看，這個 Trace ID 在三個服務中完全相同，這證明它們是同一個請求的一部分。"

**2. 時間軸可視化** (30 秒)
"時間軸清楚顯示：訂單服務 250ms，其中支付服務佔 180ms，庫存檢查佔 60ms。"

**3. 性能瓶頸定位** (30 秒)
"如果支付服務變慢，我們可以馬上看到問題在哪裡，不用猜測。"

**4. 錯誤追蹤** (30 秒)
"如果某個服務出錯，Jaeger 會標記為紅色，並顯示錯誤信息。"

---

## 🔧 故障排除

### 服務無法啟動

```bash
# 檢查端口是否被占用
lsof -i :5001
lsof -i :5002
lsof -i :5003

# 停止舊的進程
./stop-microservices.sh

# 重新啟動
./start-microservices.sh
```

### Jaeger 無法連接

```bash
# 檢查 Docker 容器
cd ../otel-lab
docker compose ps

# 重啟 Docker 容器
docker compose restart
```

### 查看服務日誌

```bash
# Inventory Service
tail -f /tmp/inventory-service.log

# Payment Service
tail -f /tmp/payment-service.log

# Order Service
tail -f /tmp/order-service.log
```

---

## 📚 學習資源

- [OpenTelemetry 官方文檔](https://opentelemetry.io/docs/)
- [W3C Trace Context 規範](https://www.w3.org/TR/trace-context/)
- [Jaeger 文檔](https://www.jaegertracing.io/docs/)

---

## ✅ 檢查清單

演示前確認：

- [ ] OTLP Collector 已運行
- [ ] Jaeger UI 可訪問
- [ ] 三個微服務都已啟動
- [ ] 測試腳本執行成功
- [ ] Jaeger 中可以看到 Trace

---

**作者**: Morris  
**創建時間**: 2026-01-30  
**版本**: 1.0
