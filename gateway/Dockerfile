FROM nginxinc/nginx-unprivileged:stable-alpine

# This base image runs as the non-root `nginx` user (UID 101); apk needs root.
# Switch to root only for the package install, then drop back.
USER root
# curl — used by the Docker healthcheck (CMD-SHELL curl /health).
RUN apk add --no-cache curl
# Patch OS packages to the latest in the pinned Alpine minor so the published
# image isn't gated on the base image catching up to Alpine's security repo
# (the Trivy CI gate fails on fixed CRITICAL/HIGH OS CVEs — e.g. CVE-2026-45447).
# nginx comes from nginx.org, not Alpine, and the base image pins its exact version, so
# `apk upgrade` skips it. Re-add the nginx packages unpinned from that repo to patch them
# even when the base image lags behind (the signing key is already in the base image).
RUN apk upgrade --no-cache \
 && apk add --no-cache --upgrade \
      -X "https://nginx.org/packages/alpine/v$(cut -d. -f1,2 /etc/alpine-release)/main" \
      $(apk info | grep -E '^nginx(-module-[a-z-]+)?$')
USER nginx

# Restrict envsubst to our vars so nginx's own $host / $uri / $scheme /
# $proxy_add_x_forwarded_for etc. are not wiped.
# Demo vars (DNS_RESOLVER, DEMO_DRIVER_UPSTREAM) are NOT in this filter —
# they belong to the demo-gateway image (Dockerfile.demo) only.
ENV NGINX_ENVSUBST_FILTER='^(FRONTEND_UPSTREAM|API_UPSTREAM)$'

COPY default.conf.template /etc/nginx/templates/default.conf.template
