# Prepared image for a future, separately authorized Keycloak deployment.
# Build context: repository root. Realm exports and secrets are not copied.
FROM quay.io/keycloak/keycloak:26.4.7 AS builder
ENV KC_DB=postgres KC_HEALTH_ENABLED=true KC_METRICS_ENABLED=true
COPY --chown=keycloak:keycloak infra/keycloak/themes/novatech/ /opt/keycloak/themes/novatech/
RUN /opt/keycloak/bin/kc.sh build

FROM quay.io/keycloak/keycloak:26.4.7
COPY --from=builder /opt/keycloak/ /opt/keycloak/
ENV KC_DB=postgres KC_HTTP_ENABLED=true KC_PROXY_HEADERS=xforwarded
ENTRYPOINT ["/bin/sh", "-c", "exec /opt/keycloak/bin/kc.sh start --optimized --http-port=\"${PORT:-10000}\" \"$@\"", "--"]
