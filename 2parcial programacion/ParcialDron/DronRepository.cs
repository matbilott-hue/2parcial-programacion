using Npgsql;

namespace ParcialDron;

public class DronRepository
{
    private readonly string connectionString;

    public DronRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public int GuardarSimulacion(int n, int xInicio, int yInicio, List<Movimiento> movimientos)
    {
        using NpgsqlConnection conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        using NpgsqlTransaction transaccion = conexion.BeginTransaction();

        try
        {
            int masterId;

            string sqlMaster = @"
                INSERT INTO tb_master_control
                (fecha_sistema, tamanio_terreno, x_inicio, y_inicio)
                VALUES
                (CURRENT_TIMESTAMP, @n, @xInicio, @yInicio)
                RETURNING id;
            ";

            using (NpgsqlCommand comando = new NpgsqlCommand(sqlMaster, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@n", n);
                comando.Parameters.AddWithValue("@xInicio", xInicio);
                comando.Parameters.AddWithValue("@yInicio", yInicio);

                masterId = Convert.ToInt32(comando.ExecuteScalar());
            }

            int i = 0;

            while (i < movimientos.Count)
            {
                Movimiento mov = movimientos[i];

                int pasoOfuscado;

                if (mov.Paso % 2 == 0)
                {
                    pasoOfuscado = mov.Paso * 2;
                }
                else
                {
                    pasoOfuscado = mov.Paso * -1;
                }

                string sqlDetalle = @"
                    INSERT INTO tb_det_log
                    (master_id, paso_actual, x, y)
                    VALUES
                    (@masterId, @pasoActual, @x, @y);
                ";

                using (NpgsqlCommand comando = new NpgsqlCommand(sqlDetalle, conexion, transaccion))
                {
                    comando.Parameters.AddWithValue("@masterId", masterId);
                    comando.Parameters.AddWithValue("@pasoActual", pasoOfuscado);
                    comando.Parameters.AddWithValue("@x", mov.X);
                    comando.Parameters.AddWithValue("@y", mov.Y);

                    comando.ExecuteNonQuery();
                }

                i++;
            }

            transaccion.Commit();
            return masterId;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public void MostrarUltimosCinco(int masterId)
    {
        using NpgsqlConnection conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            SELECT id, paso_actual, x, y
            FROM tb_det_log
            WHERE master_id = @masterId
            ORDER BY id DESC
            LIMIT 5;
        ";

        using NpgsqlCommand comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@masterId", masterId);

        using NpgsqlDataReader reader = comando.ExecuteReader();

        Console.WriteLine();
        Console.WriteLine("Últimos 5 movimientos reconstruidos:");
        Console.WriteLine();

        while (reader.Read())
        {
            int pasoGuardado = reader.GetInt32(1);
            int pasoReal;

            if (pasoGuardado < 0)
            {
                pasoReal = pasoGuardado * -1;
            }
            else
            {
                pasoReal = pasoGuardado / 2;
            }

            int x = reader.GetInt32(2);
            int y = reader.GetInt32(3);

            Console.WriteLine($"Paso real: {pasoReal} - Coordenada: ({x},{y})");
        }
    }
}