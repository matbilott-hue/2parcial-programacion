DROP TABLE IF EXISTS tb_det_log;
DROP TABLE IF EXISTS tb_master_control;

CREATE TABLE tb_master_control (
id SERIAL PRIMARY KEY,
fecha_sistema TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
tamanio_terreno INT NOT NULL,
x_inicio INT NOT NULL,
y_inicio INT NOT NULL
);

CREATE TABLE tb_det_log (
id SERIAL PRIMARY KEY,
master_id INT NOT NULL REFERENCES tb_master_control(id),
paso_actual INT NOT NULL,
x INT NOT NULL,
y INT NOT NULL
);
