#!/bin/bash

# OpenTelemetry 分布式追踪测试脚本
# 用途：测试 API-A → API-B → API-C 调用链

set -e

# 配置
API_BASE_URL="https://localhost:44368"
JAEGER_UI_URL="http://localhost:16686"
DEFAULT_REQUESTS=5
DEFAULT_INTERVAL=1

# 颜色输出
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# 打印带颜色的消息
print_header() {
    echo -e "${CYAN}╔════════════════════════════════════════════════════════════╗${NC}"
    echo -e "${CYAN}║${NC}  $1"
    echo -e "${CYAN}╚════════════════════════════════════════════════════════════╝${NC}"
}

print_success() {
    echo -e "${GREEN}✓${NC} $1"
}

print_error() {
    echo -e "${RED}✗${NC} $1"
}

print_info() {
    echo -e "${BLUE}ℹ${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}⚠${NC} $1"
}

# 显示使用说明
show_usage() {
    cat << EOF
使用方法: $0 [选项]

选项:
    -n, --num <数量>      发送请求的数量 (默认: $DEFAULT_REQUESTS)
    -i, --interval <秒>   请求之间的间隔时间 (默认: $DEFAULT_INTERVAL 秒)
    -u, --user <前缀>     用户 ID 前缀 (默认: User)
    -s, --single          发送单个测试请求
    -c, --continuous      持续发送请求 (Ctrl+C 停止)
    -v, --verify          验证服务状态
    -j, --jaeger          打开 Jaeger UI (需要 xdg-open)
    -h, --help            显示此帮助信息

示例:
    $0                              # 发送 5 个默认请求
    $0 -n 10 -i 2                   # 发送 10 个请求，间隔 2 秒
    $0 -u TestUser -n 3             # 使用 TestUser 前缀发送 3 个请求
    $0 -s                           # 发送单个测试请求
    $0 -c                           # 持续发送请求
    $0 -v                           # 验证服务状态
EOF
}

# 检查服务状态
check_services() {
    print_header "检查服务状态"
    
    # 检查 API 服务
    print_info "检查 API 服务..."
    if curl -ks "${API_BASE_URL}/api/ApiA/info" > /dev/null 2>&1; then
        print_success "API 服务运行正常 (${API_BASE_URL})"
    else
        print_error "API 服务无法访问"
        return 1
    fi
    
    # 检查 Jaeger
    print_info "检查 Jaeger 服务..."
    if curl -s "${JAEGER_UI_URL}" > /dev/null 2>&1; then
        print_success "Jaeger UI 运行正常 (${JAEGER_UI_URL})"
    else
        print_warning "Jaeger UI 无法访问 (${JAEGER_UI_URL})"
    fi
    
    echo ""
}

# 显示 API 信息
show_api_info() {
    print_header "API 端点信息"
    
    echo -e "${CYAN}API-A:${NC} ${API_BASE_URL}/api/ApiA/call-chain?userId=<用户ID>"
    echo -e "  └─ 功能: 调用链入口，调用 API-B"
    echo ""
    echo -e "${CYAN}API-B:${NC} ${API_BASE_URL}/api/ApiB/process?userId=<用户ID>"
    echo -e "  └─ 功能: 中间层处理，调用 API-C (延迟 100ms)"
    echo ""
    echo -e "${CYAN}API-C:${NC} ${API_BASE_URL}/api/ApiC/finalize?userId=<用户ID>"
    echo -e "  └─ 功能: 最终处理 (延迟 150ms)"
    echo ""
}

# 发送单个测试请求
send_single_request() {
    local user_id="${1:-TestUser_$(date +%s)}"
    
    print_info "发送测试请求: ${user_id}"
    
    response=$(curl -ks "${API_BASE_URL}/api/ApiA/call-chain?userId=${user_id}" 2>/dev/null)
    
    if [ $? -eq 0 ]; then
        message=$(echo "$response" | python3 -c "import sys,json; d=json.load(sys.stdin); print(d.get('message', 'N/A'))" 2>/dev/null || echo "N/A")
        if [[ "$message" == *"completed"* ]]; then
            print_success "请求成功: ${user_id}"
            echo "$response" | python3 -m json.tool 2>/dev/null | head -15
        else
            print_warning "请求完成但响应异常"
            echo "$response" | head -10
        fi
    else
        print_error "请求失败: ${user_id}"
    fi
}

# 发送批量请求
send_batch_requests() {
    local num_requests=$1
    local interval=$2
    local user_prefix=$3
    
    print_header "开始批量测试: ${num_requests} 个请求"
    print_info "调用链: User → API-A → API-B → API-C"
    print_info "间隔时间: ${interval} 秒"
    echo ""
    
    local success_count=0
    local fail_count=0
    
    for i in $(seq 1 $num_requests); do
        local user_id="${user_prefix}_${i}"
        echo -e "${CYAN}[${i}/${num_requests}]${NC} User: ${user_id}"
        
        response=$(curl -ks "${API_BASE_URL}/api/ApiA/call-chain?userId=${user_id}" 2>/dev/null)
        
        if [ $? -eq 0 ] && echo "$response" | python3 -c "import sys,json; d=json.load(sys.stdin); sys.exit(0 if 'completed' in d.get('message','') else 1)" 2>/dev/null; then
            print_success "调用链完成"
            ((success_count++))
        else
            print_error "调用链失败"
            ((fail_count++))
        fi
        
        if [ $i -lt $num_requests ]; then
            sleep $interval
        fi
    done
    
    echo ""
    print_header "测试结果统计"
    echo -e "${GREEN}成功:${NC} ${success_count}/${num_requests}"
    echo -e "${RED}失败:${NC} ${fail_count}/${num_requests}"
    echo ""
    print_info "在 Jaeger UI 中查看追踪: ${JAEGER_UI_URL}"
    echo -e "  1. 选择 Service: ${CYAN}abp-otel-demo${NC}"
    echo -e "  2. 点击 ${CYAN}Find Traces${NC}"
}

# 持续发送请求
send_continuous_requests() {
    local user_prefix="${1:-User}"
    local counter=1
    
    print_header "持续发送请求模式"
    print_warning "按 Ctrl+C 停止"
    echo ""
    
    trap 'echo ""; print_info "已停止"; exit 0' INT
    
    while true; do
        local user_id="${user_prefix}_$(date +%H%M%S)_${counter}"
        echo -e "${CYAN}[$(date +%T)]${NC} 发送请求: ${user_id}"
        
        curl -ks "${API_BASE_URL}/api/ApiA/call-chain?userId=${user_id}" > /dev/null 2>&1
        
        if [ $? -eq 0 ]; then
            print_success "完成"
        else
            print_error "失败"
        fi
        
        ((counter++))
        sleep 2
    done
}

# 打开 Jaeger UI
open_jaeger() {
    print_info "尝试打开 Jaeger UI..."
    
    if command -v xdg-open > /dev/null 2>&1; then
        xdg-open "${JAEGER_UI_URL}" 2>/dev/null &
        print_success "Jaeger UI 已在浏览器中打开"
    elif command -v open > /dev/null 2>&1; then
        open "${JAEGER_UI_URL}" 2>/dev/null &
        print_success "Jaeger UI 已在浏览器中打开"
    else
        print_warning "无法自动打开浏览器"
        print_info "请手动访问: ${JAEGER_UI_URL}"
    fi
}

# 主函数
main() {
    local num_requests=$DEFAULT_REQUESTS
    local interval=$DEFAULT_INTERVAL
    local user_prefix="User"
    local mode="batch"
    
    # 解析参数
    while [[ $# -gt 0 ]]; do
        case $1 in
            -n|--num)
                num_requests="$2"
                shift 2
                ;;
            -i|--interval)
                interval="$2"
                shift 2
                ;;
            -u|--user)
                user_prefix="$2"
                shift 2
                ;;
            -s|--single)
                mode="single"
                shift
                ;;
            -c|--continuous)
                mode="continuous"
                shift
                ;;
            -v|--verify)
                check_services
                show_api_info
                exit 0
                ;;
            -j|--jaeger)
                open_jaeger
                exit 0
                ;;
            -h|--help)
                show_usage
                exit 0
                ;;
            *)
                print_error "未知选项: $1"
                show_usage
                exit 1
                ;;
        esac
    done
    
    # 执行对应模式
    case $mode in
        single)
            send_single_request "${user_prefix}_$(date +%s)"
            ;;
        continuous)
            send_continuous_requests "$user_prefix"
            ;;
        batch)
            send_batch_requests "$num_requests" "$interval" "$user_prefix"
            ;;
    esac
}

# 运行主函数
main "$@"
