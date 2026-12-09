-- =====================================================
-- Proyecto: Inventario de Supermercado
-- Estudiante: Mariluz Ventura Paniagua - A00124480
-- Motor: PostgreSQL
-- =====================================================

-- Borrar tablas si ya existen (para poder ejecutar el script varias veces)
DROP TABLE IF EXISTS movimientos;
DROP TABLE IF EXISTS productos;
DROP TABLE IF EXISTS almacenes;
DROP TABLE IF EXISTS proveedores;

-- =====================================================
-- 1. CREACION DE TABLAS
-- =====================================================

-- Proveedores: empresas que venden los productos al supermercado
CREATE TABLE proveedores (
    id_proveedor SERIAL PRIMARY KEY,
    nombre       VARCHAR(100) NOT NULL UNIQUE,
    telefono     VARCHAR(20)  NOT NULL,
    correo       VARCHAR(100) UNIQUE,
    ciudad       VARCHAR(50)  NOT NULL
);

-- Almacenes: lugares donde se guarda la mercancia
CREATE TABLE almacenes (
    id_almacen SERIAL PRIMARY KEY,
    nombre     VARCHAR(100) NOT NULL UNIQUE,
    ubicacion  VARCHAR(150) NOT NULL,
    capacidad  INT NOT NULL CHECK (capacidad > 0)
);

-- Productos (tabla principal): cada producto pertenece a un proveedor
CREATE TABLE productos (
    id_producto  SERIAL PRIMARY KEY,
    codigo       VARCHAR(20)  NOT NULL UNIQUE,
    nombre       VARCHAR(100) NOT NULL,
    categoria    VARCHAR(50)  NOT NULL,
    precio       NUMERIC(10,2) NOT NULL CHECK (precio > 0),
    stock        INT NOT NULL DEFAULT 0 CHECK (stock >= 0),
    id_proveedor INT NOT NULL REFERENCES proveedores(id_proveedor)
);

-- Movimientos (tabla intermedia muchos a muchos):
-- un producto puede estar en muchos almacenes y un almacen tiene muchos productos
CREATE TABLE movimientos (
    id_movimiento SERIAL PRIMARY KEY,
    id_producto   INT NOT NULL REFERENCES productos(id_producto) ON DELETE CASCADE,
    id_almacen    INT NOT NULL REFERENCES almacenes(id_almacen),
    tipo          VARCHAR(10) NOT NULL CHECK (tipo IN ('ENTRADA', 'SALIDA')),
    cantidad      INT NOT NULL CHECK (cantidad > 0),
    fecha         DATE NOT NULL DEFAULT CURRENT_DATE
);

-- =====================================================
-- 2. INSERCION DE DATOS (8 registros por tabla)
-- =====================================================

INSERT INTO proveedores (nombre, telefono, correo, ciudad) VALUES
('Distribuidora Corripio', '809-555-0101', 'ventas@corripio.com',  'Santo Domingo'),
('Grupo Rica',             '809-555-0102', 'pedidos@rica.com.do',  'Santo Domingo'),
('Molinos Modernos',       '809-555-0103', 'info@molinos.com.do',  'Santo Domingo'),
('Induveca',               '809-555-0104', 'ventas@induveca.com',  'La Vega'),
('Cerveceria Nacional',    '809-555-0105', 'ventas@cnd.com.do',    'Santo Domingo'),
('Agroindustrial Cibao',   '809-555-0106', 'contacto@agrocibao.do','Santiago'),
('Mercasid',               '809-555-0107', 'servicio@mercasid.do', 'Santo Domingo'),
('Frutas del Valle',       '809-555-0108', NULL,                   'Constanza');

INSERT INTO almacenes (nombre, ubicacion, capacidad) VALUES
('Almacen Central',    'Av. 27 de Febrero, Santo Domingo', 5000),
('Almacen Norte',      'Av. Juan Pablo Duarte, Santiago',  3000),
('Almacen Este',       'Carretera Mella, Santo Domingo Este', 2500),
('Cuarto Frio',        'Av. 27 de Febrero, Santo Domingo', 800),
('Almacen Oeste',      'Av. Luperon, Santo Domingo Oeste', 2000),
('Deposito Sur',       'Av. Independencia, Bani',          1500),
('Almacen La Vega',    'Calle Duverge, La Vega',           1200),
('Bodega Express',     'Av. Churchill, Santo Domingo',     600);

INSERT INTO productos (codigo, nombre, categoria, precio, stock, id_proveedor) VALUES
('P001', 'Arroz Selecto 5 lb',        'Granos',   175.00, 120, 6),
('P002', 'Leche Entera 1 L',          'Lacteos',   85.00,  60, 2),
('P003', 'Harina de Trigo 2 lb',      'Granos',    65.00,  80, 3),
('P004', 'Salami Induveca 1 lb',      'Embutidos',160.00,  40, 4),
('P005', 'Agua Mineral 20 oz',        'Bebidas',   25.00, 200, 5),
('P006', 'Aceite de Soya 1 L',        'Aceites',  210.00,  50, 7),
('P007', 'Habichuelas Rojas 1 lb',    'Granos',    90.00,  70, 1),
('P008', 'Yogurt de Fresa 6 oz',      'Lacteos',   55.00,  30, 2),
('P009', 'Fresas Frescas 1 lb',       'Frutas',   150.00,  15, 8);

INSERT INTO movimientos (id_producto, id_almacen, tipo, cantidad, fecha) VALUES
(1, 1, 'ENTRADA', 100, '2026-11-01'),
(2, 4, 'ENTRADA',  60, '2026-11-02'),
(3, 1, 'ENTRADA',  80, '2026-11-03'),
(4, 4, 'ENTRADA',  50, '2026-11-04'),
(5, 2, 'ENTRADA', 200, '2026-11-05'),
(1, 2, 'ENTRADA',  40, '2026-11-06'),
(4, 4, 'SALIDA',   10, '2026-11-10'),
(1, 1, 'SALIDA',   20, '2026-11-12'),
(6, 3, 'ENTRADA',  50, '2026-11-15'),
(7, 5, 'ENTRADA',  70, '2026-11-18'),
(8, 4, 'ENTRADA',  30, '2026-11-20'),
(5, 2, 'SALIDA',   25, '2026-11-25');

-- =====================================================
-- 3. CONSULTAS SELECT
-- =====================================================

-- C1 (WHERE): productos con precio mayor a 100
SELECT codigo, nombre, precio
FROM productos
WHERE precio > 100;

-- C2 (ORDER BY): productos ordenados por stock de mayor a menor
SELECT nombre, stock
FROM productos
ORDER BY stock DESC;

-- C3 (GROUP BY): cantidad de productos por categoria
SELECT categoria, COUNT(*) AS total_productos
FROM productos
GROUP BY categoria;

-- C4 (GROUP BY + HAVING): categorias con mas de un producto
SELECT categoria, COUNT(*) AS total_productos
FROM productos
GROUP BY categoria
HAVING COUNT(*) > 1;

-- C5 (INNER JOIN): cada producto con el nombre de su proveedor
SELECT p.nombre AS producto, pr.nombre AS proveedor
FROM productos p
INNER JOIN proveedores pr ON p.id_proveedor = pr.id_proveedor;

-- C6 (INNER JOIN de 3 tablas): detalle de movimientos
SELECT m.fecha, p.nombre AS producto, a.nombre AS almacen, m.tipo, m.cantidad
FROM movimientos m
INNER JOIN productos p ON m.id_producto = p.id_producto
INNER JOIN almacenes a ON m.id_almacen  = a.id_almacen
ORDER BY m.fecha;

-- C7 (LEFT JOIN): todos los almacenes, aunque no tengan movimientos
SELECT a.nombre AS almacen, COUNT(m.id_movimiento) AS total_movimientos
FROM almacenes a
LEFT JOIN movimientos m ON a.id_almacen = m.id_almacen
GROUP BY a.nombre
ORDER BY total_movimientos DESC;

-- C8 (LEFT JOIN): proveedores con sus productos (incluye proveedores sin productos)
SELECT pr.nombre AS proveedor, p.nombre AS producto
FROM proveedores pr
LEFT JOIN productos p ON pr.id_proveedor = p.id_proveedor
ORDER BY pr.nombre;

-- C9 (SUBCONSULTA): productos con precio mayor al promedio
SELECT nombre, precio
FROM productos
WHERE precio > (SELECT AVG(precio) FROM productos);

-- C10 (SUBCONSULTA): productos que nunca han tenido movimientos
SELECT codigo, nombre
FROM productos
WHERE id_producto NOT IN (SELECT id_producto FROM movimientos);

-- C11 (SUM + GROUP BY): valor del inventario por categoria
SELECT categoria, SUM(precio * stock) AS valor_inventario
FROM productos
GROUP BY categoria
ORDER BY valor_inventario DESC;

-- C12 (WHERE + JOIN): entradas registradas en el Cuarto Frio
SELECT p.nombre, m.cantidad, m.fecha
FROM movimientos m
INNER JOIN productos p ON m.id_producto = p.id_producto
INNER JOIN almacenes a ON m.id_almacen  = a.id_almacen
WHERE a.nombre = 'Cuarto Frio' AND m.tipo = 'ENTRADA';
