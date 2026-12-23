docker stop clickhouse-local
docker run -d --name clickhouse-with-keeper -p 8123:8123 -p 9000:9000 `
  -e CLICKHOUSE_USER=default -e CLICKHOUSE_PASSWORD=changeme `
  -e CLICKHOUSE_DEFAULT_ACCESS_MANAGEMENT=1 `
  --mount "type=bind,source=$((Resolve-Path .\keeper.xml).Path),target=/etc/clickhouse-server/config.d/keeper.xml,readonly" `
  clickhouse/clickhouse-server:head-alpine
