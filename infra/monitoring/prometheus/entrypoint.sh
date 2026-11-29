#!/bin/sh
set -eu

sed "s|__METRICS_BEARER_TOKEN__|${METRICS_BEARER_TOKEN}|g" \
  /etc/prometheus/prometheus.yml.template > /etc/prometheus/prometheus.yml

exec /bin/prometheus "$@"
