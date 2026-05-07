# Script para ejecutar la corrección de jerarquía
sqlcmd -S 10.0.0.23 -U general -P "" -d simpleresto -i "FIX_CATEGORIA_PADRE_HIERARCHY.sql"
