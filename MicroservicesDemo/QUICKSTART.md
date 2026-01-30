# 🚀 5 分鐘快速啟動指南

## Step 1: 啟動服務 (1 分鐘)

```bash
cd /home/morris/dev/openTelemetry/MicroservicesDemo
./start-microservices.sh
```

**等待看到**:
```
✅ 所有服務已啟動！

📍 服務地址：
  🛒 Order Service:     http://localhost:5001
  💳 Payment Service:   http://localhost:5002
  📦 Inventory Service: http://localhost:5003
  🔍 Jaeger UI:         http://localhost:16686
```

---

## Step 2: 發送測試請求 (1 分鐘)

打開**新終端**，運行：

```bash
cd /home/morris/dev/openTelemetry/MicroservicesDemo
./test-microservices.sh
```

**等待看到**:
```
✅ 測試完成！

📊 在 Jaeger UI 中查看追蹤：
   http://localhost:16686
```

---

## Step 3: 在 Jaeger 中查看 (3 分鐘)

### 3.1 打開 Jaeger UI

瀏覽器訪問: **http://localhost:16686**

### 3.2 查找追蹤

1. 左側 "Service" 下拉選單 → 選擇 `order-service`
2. 點擊 **"Find Traces"** 按鈕
3. 看到列表中的追蹤記錄

### 3.3 查看調用鏈

點擊任意一個 Trace，會看到：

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

### 3.4 關鍵觀察點

✅ **Trace ID 一致**: 三個服務共用同一個 Trace ID  
✅ **服務名稱**: 清楚標示每個 Span 屬於哪個服務  
✅ **時間軸**: 可視化每個服務的執行時間  
✅ **依賴關係**: 父子關係清晰可見  

---

## Step 4: 停止服務

```bash
./stop-microservices.sh
```

---

## 🎯 單行測試命令

如果你想手動發送單個請求：

```bash
curl -X POST http://localhost:5001/api/orders/create \
     -H 'Content-Type: application/json' \
     -d '{"userId":"morris","productId":"laptop","amount":1299.99}' | jq
```

---

## 🔍 查看日誌

```bash
# Inventory Service 日誌
tail -f /tmp/inventory-service.log

# Payment Service 日誌
tail -f /tmp/payment-service.log

# Order Service 日誌
tail -f /tmp/order-service.log
```

---

## ❓ 故障排除

### 問題: 端口已被佔用

```bash
# 找到佔用的進程
lsof -i :5001
lsof -i :5002
lsof -i :5003

# 停止所有服務
./stop-microservices.sh

# 重新啟動
./start-microservices.sh
```

### 問題: Jaeger 無法訪問

```bash
# 檢查 Docker 容器
cd ../otel-lab
docker compose ps

# 如果沒有運行，啟動它
docker compose up -d
```

### 問題: 服務啟動失敗

```bash
# 查看詳細日誌
cat /tmp/order-service.log
cat /tmp/payment-service.log
cat /tmp/inventory-service.log
```

---

## 📊 演示技巧

### 對技術團隊

1. **展示 Trace Context 傳遞**
   - 在瀏覽器開發者工具中查看 HTTP Header
   - 找到 `traceparent` header

2. **展示採樣策略**
   - 說明目前是 100% 採樣（演示用）
   - 生產環境通常是 1-10%

3. **展示性能分析**
   - 點擊每個 Span 查看詳細資訊
   - 找出最慢的服務

### 對非技術團隊

1. **簡單比喻**
   "就像快遞追蹤，可以看到包裹經過哪些站點，每個站點花了多久時間。"

2. **業務價值**
   "當用戶抱怨下單慢，我們可以馬上知道是支付慢還是庫存查詢慢。"

3. **視覺化效果**
   直接展示 Jaeger UI 的時間軸，非常直觀。

---

## ✅ 完成！

你現在已經成功運行了一個完整的微服務分布式追蹤演示！

**下一步**:
- 嘗試修改服務代碼，加入更多業務邏輯
- 嘗試加入錯誤處理，看 Jaeger 如何顯示錯誤
- 嘗試加入更多標籤（Tags）和事件（Events）

**更多文檔**:
- [README.md](./README.md) - 完整說明文檔
- [../跨服務追蹤演示方案.md](../跨服務追蹤演示方案.md) - 其他方案

---

**祝演示成功！** 🎉
