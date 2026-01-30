#!/bin/bash

# 自定义 Span 测试脚本

API_URL="https://localhost:44368/api/CustomSpan"
JAEGER_URL="http://localhost:16686"

echo "🎯 OpenTelemetry 自定义 Span 测试"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""

# 获取 API 信息
echo "📋 API 功能："
curl -ks "${API_URL}/info" 2>/dev/null | python3 -m json.tool

echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "🚀 开始测试订单处理流程（包含自定义 Span）"
echo ""

NUM=${1:-5}
SUCCESS=0

for i in $(seq 1 $NUM); do
    USER_ID="Customer_$(printf "%03d" $i)"
    ORDER_ID="ORD_$(date +%Y%m%d)_$(printf "%04d" $i)"
    
    echo "[$i/$NUM] 处理订单..."
    echo "   用户: $USER_ID"
    echo "   订单: $ORDER_ID"
    
    RESPONSE=$(curl -ks "${API_URL}/order-processing?userId=${USER_ID}&orderId=${ORDER_ID}" 2>/dev/null)
    
    if echo "$RESPONSE" | grep -q "Success" 2>/dev/null; then
        PRICE=$(echo "$RESPONSE" | python3 -c "import sys,json; print(json.load(sys.stdin).get('price', 'N/A'))" 2>/dev/null)
        echo "   ✓ 成功 - 金额: \$$PRICE"
        ((SUCCESS++))
    else
        echo "   ✗ 失败"
    fi
    
    [ $i -lt $NUM ] && sleep 0.8
    echo ""
done

echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "📊 测试结果: $SUCCESS/$NUM 成功"
echo ""
echo "🔍 在 Jaeger UI 中查看详细追踪："
echo "   URL: $JAEGER_URL"
echo "   Service: abp-otel-demo"
echo ""
echo "👀 查看内容："
echo "   ✓ ProcessOrder - 主流程 Span"
echo "   ✓ ValidateOrder - 订单验证 Span（带事件）"
echo "   ✓ CalculatePrice - 价格计算 Span（嵌套子 Span）"
echo "     └─ QueryProductPrice - 查询商品价格"
echo "     └─ CalculateDiscount - 计算折扣"
echo "     └─ CalculateTax - 计算税费"
echo "   ✓ ProcessPayment - 支付处理 Span（带重试逻辑）"
echo "   ✓ UpdateInventory - 库存更新 Span（数据库操作）"
echo "   ✓ SendNotification - 通知发送 Span（外部服务）"
echo ""
echo "📌 自定义 Span 特性："
echo "   • 自定义标签 (Tags)"
echo "   • 自定义事件 (Events)"
echo "   • 嵌套 Span 关系"
echo "   • 错误状态追踪"
echo "   • 重试逻辑可视化"
echo "   • 数据库操作追踪"
echo ""
