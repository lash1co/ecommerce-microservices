SELECT 'CREATE DATABASE ecommerce_notifications'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'ecommerce_notifications')\gexec

SELECT 'CREATE DATABASE ecommerce_catalog'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'ecommerce_catalog')\gexec

SELECT 'CREATE DATABASE ecommerce_ordering'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'ecommerce_ordering')\gexec

SELECT 'CREATE DATABASE ecommerce_reviews'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'ecommerce_reviews')\gexec
