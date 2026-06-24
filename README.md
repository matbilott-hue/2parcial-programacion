REQUISITOS PARA EJECUTAR EL PROYECTO

1. Tener PostgreSQL instalado o ejecutándose mediante Docker.

2. Crear una base de datos llamada:
   dron_parcial

3. Ejecutar el script SQL incluido para crear las tablas:

   * tb_master_control
   * tb_det_log

4. Configurar la cadena de conexión en appsettings.json:

{
"ConnectionStrings": {
"PostgresConnection": "Host=localhost;Port=5432;Database=dron_parcial;Username=postgres;Password=SU_PASSWORD"
}
}

5. Ejecutar:

dotnet build
dotnet run
