#!/bin/bash

# OpenTelemetry 服务启动脚本

set -e

# 颜色定义
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
CYAN='\033[0;36m'
NC='\033[0m'

# 项目路径
PROJECT_ROOT="/home/morris/dev/openTelemetry"
OTEL_LAB_DIR="$PROJECT_ROOT/otel-lab"
API_PROJECT="$PROJECT_ROOT/AbpOtelDemo/AbpOtelDemo/aspnet-core/src/AbpOtelDemo.HttpApi.Host"
DOTNET="$HOME/.dotnet/dotnet"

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

# 检查 Docker 容器状态
check_docker() {
    print_info "检查 Docker 容器状态..."
    
    cd "$OTEL_LAB_DIR"
    
    if docker compose ps | grep -q "Up"; then
        print_success "OpenTelemetry 容器已运行"
        docker compose ps
        return 0
    else
        print_warning "OpenTelemetry 容器未运行"
        return 1
    fi
}

# 启动 OpenTelemetry 容器
start_otel() {
    print_header "启动 OpenTelemetry 服务"
    
    cd "$OTEL_LAB_DIR"
    
    print_info "启动 Jaeger + OTLP Collector..."
    docker compose up -d
    
    echo ""
    print_info "等待服务就绪..."
    sleep 5
    
    print_success "OpenTelemetry 服务已启动"
    echo ""
    docker compose ps
    echo ""
    print_info "Jaeger UI: ${CYAN}http://localhost:16686${NC}"
    print_info "OTLP Endpoint: ${CYAN}http://localhost:4317${NC}"
}

# 停止 OpenTelemetry 容器
stop_otel() {
    print_header "停止 OpenTelemetry 服务"
    
    cd "$OTEL_LAB_DIR"
    docker compose down
    
    print_success "OpenTelemetry 服务已停止"
}

# 启动 ABP API
start_api() {
    print_header "启动 ABP API 服务"
    
    print_info "项目路径: $API_PROJECT"
    echo ""
    
    cd "$PROJECT_ROOT"
    
    print_info "正在启动应用..."
    print_warning "按 Ctrl+C 停止服务"
    echo ""
    print_info "API 地址: ${CYAN}https://localhost:44368${NC}"
    print_info "Swagger: ${CYAN}https://localhost:44368/swagger${NC}"
    echo ""
    echo -e "${CYAN}━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━${NC}"
    echo ""
    
    $DOTNET run --project "$API_PROJECT"
}

# 构建 API 项目
build_api() {
    print_header "构建 ABP API 项目"
    
    cd "$PROJECT_ROOT"
    
    print_info "开始构建..."
    $DOTNET build "$API_PROJECT" --no-restore
    
    if [ $? -eq 0 ]; then
        print_success "构建成功"
    else
        print_error "构建失败"
        exit 1
    fi
}

# 检查所有服务状态
check_all() {
    print_header "检查服务状态"
    
    # 检查 Docker
    echo ""
    print_info "1. OpenTelemetry 容器"
    check_docker
    
    # 检查 API
    echo ""
    print_info "2. ABP API 服务"
    if curl -ks "https://localhost:44368/api/ApiA/info" > /dev/null 2>&1; then
        print_success "API 服务运行正常 (https://localhost:44368)"
    else
        print_warning "API 服务未运行或无法访问"
    fi
    
    # 检查 Jaeger UI
    echo ""
    print_info "3. Jaeger UI"
    if curl -s "http://localhost:16686" > /dev/null 2>&1; then
        print_success "Jaeger UI 可访问 (http://localhost:16686)"
    else
        print_warning "Jaeger UI 无法访问"
    fi
    
    echo ""
}

# 完整启动（Docker + API）
start_all() {
    print_header "启动所有服务"
    
    # 1. 启动 Docker
    if ! check_docker > /dev/null 2>&1; then
        start_otel
    else
        print_success "OpenTelemetry 容器已在运行"
        cd "$OTEL_LAB_DIR"
        docker compose ps
    fi
    
    echo ""
    
    # 2. 构建 API
    build_api
    
    echo ""
    
    # 3. 启动 API
    start_api
}

# 停止所有服务
stop_all() {
    print_header "停止所有服务"
    
    # 停止 API（查找并 kill）
    print_info "停止 API 服务..."
    pkill -f "AbpOtelDemo.HttpApi.Host" 2>/dev/null || true
    print_success "API 服务已停止"
    
    # 停止 Docker
    echo ""
    stop_otel
}

# 显示帮助
show_help() {
    cat << EOF
${CYAN}OpenTelemetry 服务管理脚本${NC}

使用方法: $0 [命令]

${YELLOW}命令:${NC}
    ${GREEN}start${NC}         启动所有服务 (Docker + API)
    ${GREEN}stop${NC}          停止所有服务
    ${GREEN}restart${NC}       重启所有服务
    
    ${GREEN}start-otel${NC}    仅启动 OpenTelemetry 容器
    ${GREEN}stop-otel${NC}     仅停止 OpenTelemetry 容器
    
    ${GREEN}start-api${NC}     仅启动 API 服务
    ${GREEN}build${NC}         仅构建 API 项目
    
    ${GREEN}status${NC}        检查所有服务状态
    ${GREEN}logs${NC}          查看 Docker 日志
    
    ${GREEN}help${NC}          显示此帮助信息

${YELLOW}示例:${NC}
    $0 start          # 启动所有服务
    $0 status         # 检查状态
    $0 stop           # 停止所有服务

${YELLOW}服务地址:${NC}
    API:       ${CYAN}https://localhost:44368${NC}
    Swagger:   ${CYAN}https://localhost:44368/swagger${NC}
    Jaeger UI: ${CYAN}http://localhost:16686${NC}

${YELLOW}测试脚本:${NC}
    ./quick-test.sh 5              # 快速测试
    ./test-custom-span.sh 3        # 自定义 Span 测试
    ./test-tracing.sh -n 10        # 完整功能测试
EOF
}

# 查看 Docker 日志
show_logs() {
    print_header "OpenTelemetry 容器日志"
    cd "$OTEL_LAB_DIR"
    docker compose logs --tail=50 -f
}

# 主函数
main() {
    case "${1:-help}" in
        start)
            start_all
            ;;
        stop)
            stop_all
            ;;
        restart)
            stop_all
            echo ""
            sleep 2
            start_all
            ;;
        start-otel)
            start_otel
            ;;
        stop-otel)
            stop_otel
            ;;
        start-api)
            start_api
            ;;
        build)
            build_api
            ;;
        status)
            check_all
            ;;
        logs)
            show_logs
            ;;
        help|--help|-h)
            show_help
            ;;
        *)
            print_error "未知命令: $1"
            echo ""
            show_help
            exit 1
            ;;
    esac
}

# 运行
main "$@"
