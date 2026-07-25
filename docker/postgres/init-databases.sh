#!/bin/bash
# Marten-backed services (Catalog, Basket) only create schema/tables inside an existing
# database — they never issue CREATE DATABASE themselves — so those two databases must exist
# before the apps first connect. EF-backed services (Identity/Payment/Inventory) create their
# own database via Database.MigrateAsync() and don't need an entry here.
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" <<-EOSQL
    CREATE DATABASE "CatalogDb";
    CREATE DATABASE "BasketDb";
EOSQL
