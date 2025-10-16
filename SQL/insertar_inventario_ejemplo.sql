-- ========================================
-- INSERTAR DATOS DE EJEMPLO - INVENTARIO
-- ========================================

USE sistema_hospitalario;

-- ========================================
-- DATOS DE EJEMPLO PARA INVENTARIO
-- ========================================

-- Insertar medicamentos comunes
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('MED-001', 'Paracetamol 500mg', 'Analgésico y antipirético', 'Medicamentos', 'Unidades', 100, 500, 0.15, 0.30, '2024-01-15', '2026-01-15', 'Laboratorios Bayer', FALSE, FALSE, TRUE),
('MED-002', 'Ibuprofeno 400mg', 'Antiinflamatorio no esteroideo', 'Medicamentos', 'Unidades', 80, 350, 0.25, 0.50, '2024-02-10', '2025-12-31', 'Pfizer', FALSE, FALSE, TRUE),
('MED-003', 'Amoxicilina 500mg', 'Antibiótico de amplio espectro', 'Medicamentos', 'Unidades', 50, 200, 0.45, 0.90, '2024-03-05', '2025-11-30', 'Laboratorios Roche', TRUE, FALSE, TRUE),
('MED-004', 'Omeprazol 20mg', 'Inhibidor de bomba de protones', 'Medicamentos', 'Unidades', 60, 180, 0.35, 0.70, '2024-01-20', '2026-03-15', 'Novartis', TRUE, FALSE, TRUE),
('MED-005', 'Lorazepam 2mg', 'Ansiolítico benzodiacepina', 'Medicamentos', 'Unidades', 30, 50, 0.80, 1.60, '2024-02-28', '2025-08-30', 'Laboratorios Abbott', TRUE, TRUE, TRUE);

-- Insertar suministros médicos e insumos
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('SUP-001', 'Jeringas desechables 5ml', 'Jeringas estériles de un solo uso', 'Insumos Médicos', 'Unidades', 200, 1500, 0.12, 0.25, '2024-01-10', NULL, 'Becton Dickinson', FALSE, FALSE, TRUE),
('SUP-002', 'Agujas 21G x 1.5"', 'Agujas hipodérmicas estériles', 'Insumos Médicos', 'Unidades', 500, 2000, 0.08, 0.15, '2024-01-12', NULL, 'Terumo Medical', FALSE, FALSE, TRUE),
('SUP-003', 'Gasas estériles 4x4', 'Gasas de algodón estéril', 'Insumos Médicos', 'Cajas', 100, 450, 1.25, 2.50, '2024-02-20', NULL, 'Cardinal Health', FALSE, FALSE, TRUE),
('SUP-004', 'Guantes de nitrilo M', 'Guantes descartables sin látex', 'Insumos Médicos', 'Cajas', 50, 180, 12.50, 25.00, '2024-01-30', NULL, '3M Healthcare', FALSE, FALSE, TRUE),
('SUP-005', 'Mascarillas quirúrgicas', 'Mascarillas desechables con elástico', 'Insumos Médicos', 'Cajas', 100, 300, 8.75, 17.50, '2024-02-15', NULL, 'Medline Industries', FALSE, FALSE, TRUE);

-- Insertar equipos médicos
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('EQU-001', 'Estetoscopio Littmann', 'Estetoscopio cardiológico profesional', 'Equipos', 'Unidades', 5, 12, 180.00, 360.00, '2024-01-05', NULL, '3M Littmann', FALSE, FALSE, TRUE),
('EQU-002', 'Tensiómetro digital', 'Monitor de presión arterial automático', 'Equipos', 'Unidades', 8, 20, 75.50, 151.00, '2024-02-12', NULL, 'Omron Healthcare', FALSE, FALSE, TRUE),
('EQU-003', 'Termómetro infrarrojo', 'Termómetro sin contacto', 'Equipos', 'Unidades', 10, 25, 45.00, 90.00, '2024-01-25', NULL, 'Braun Medical', FALSE, FALSE, TRUE);

-- Insertar material quirúrgico
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('CIR-001', 'Bisturí desechable No. 15', 'Hoja de bisturí estéril', 'Material Quirúrgico', 'Unidades', 50, 200, 0.85, 1.70, '2024-02-05', '2026-02-05', 'Swann-Morton', FALSE, FALSE, TRUE),
('CIR-002', 'Suturas absorbibles 3-0', 'Suturas de ácido poliglicólico', 'Material Quirúrgico', 'Unidades', 30, 150, 3.25, 6.50, '2024-01-18', '2025-12-31', 'Ethicon', FALSE, FALSE, TRUE),
('CIR-003', 'Pinzas hemostáticas Kelly', 'Pinzas quirúrgicas reutilizables', 'Material Quirúrgico', 'Unidades', 10, 25, 25.00, 50.00, '2024-01-08', NULL, 'Aesculap', FALSE, FALSE, TRUE);

-- Insertar reactivos de laboratorio
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('LAB-001', 'Tubos de ensayo 5ml', 'Tubos con EDTA para hematología', 'Reactivos', 'Unidades', 300, 1200, 0.18, 0.36, '2024-01-12', '2025-12-31', 'Vacuette Greiner', FALSE, FALSE, TRUE),
('LAB-002', 'Tiras reactivas glucosa', 'Para medición de glucosa en sangre', 'Reactivos', 'Cajas', 20, 80, 12.50, 25.00, '2024-02-08', '2025-10-31', 'Abbott Diabetes', FALSE, FALSE, TRUE),
('LAB-003', 'Reactivo de Gram', 'Colorantes para tinción bacteriana', 'Reactivos', 'Frascos', 15, 45, 8.75, 17.50, '2024-01-22', '2026-01-22', 'BD Diagnostics', FALSE, FALSE, TRUE);

-- Insertar consumibles y otros
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('CON-001', 'Alcohol etílico 70%', 'Desinfectante de superficies', 'Consumibles', 'Mililitros', 3000, 15000, 2.25, 4.50, '2024-01-15', '2026-01-15', 'Química Suiza', FALSE, FALSE, TRUE),
('CON-002', 'Solución salina 0.9%', 'Suero fisiológico estéril', 'Consumibles', 'Mililitros', 2000, 8000, 1.50, 3.00, '2024-02-01', '2025-11-30', 'Baxter Healthcare', FALSE, FALSE, TRUE),
('CON-003', 'Algodón hidrófilo', 'Algodón absorbente estéril', 'Consumibles', 'Gramos', 1000, 5000, 0.95, 1.90, '2024-01-28', NULL, 'Johnson & Johnson', FALSE, FALSE, TRUE);

-- Insertar algunos artículos con stock bajo (para pruebas de alertas)
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('MED-006', 'Adrenalina 1mg/ml', 'Catecolamina para emergencias', 'Medicamentos', 'Unidades', 25, 15, 2.75, 5.50, '2024-03-15', '2025-09-30', 'Pfizer', TRUE, TRUE, TRUE),
('EQU-004', 'Oxímetro de pulso', 'Monitor de saturación de oxígeno', 'Equipos', 'Unidades', 15, 8, 125.00, 250.00, '2024-02-25', NULL, 'Nonin Medical', FALSE, FALSE, TRUE);

-- Insertar algunos artículos vencidos o próximos a vencer (para pruebas)
INSERT IGNORE INTO inventario (codigo_articulo, nombre, descripcion, categoria, unidad_medida, cantidad_minima, cantidad_actual, precio_costo, precio_venta, fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, controlado, activo) VALUES
('MED-007', 'Diazepam 5mg', 'Ansiolítico benzodiacepina', 'Medicamentos', 'Unidades', 50, 80, 0.65, 1.30, '2023-06-15', '2024-06-15', 'Laboratorios Roche', TRUE, TRUE, TRUE),
('LAB-004', 'Reactivo urea', 'Para análisis bioquímico', 'Reactivos', 'Frascos', 10, 25, 15.00, 30.00, '2023-08-20', '2024-12-31', 'Roche Diagnostics', FALSE, FALSE, TRUE);

-- ========================================
-- VERIFICACIÓN DE DATOS INSERTADOS
-- ========================================

-- Mostrar resumen por categorías
SELECT 
    categoria,
    COUNT(*) as total_articulos,
    SUM(cantidad_actual) as cantidad_total,
    AVG(precio_venta) as precio_promedio,
    COUNT(CASE WHEN cantidad_actual < cantidad_minima THEN 1 END) as stock_bajo,
    COUNT(CASE WHEN fecha_vencimiento < CURDATE() THEN 1 END) as vencidos
FROM inventario 
GROUP BY categoria
ORDER BY categoria;

-- Mostrar artículos con stock bajo
SELECT 
    codigo_articulo,
    nombre,
    categoria,
    cantidad_actual,
    cantidad_minima,
    (cantidad_actual - cantidad_minima) as diferencia
FROM inventario 
WHERE cantidad_actual < cantidad_minima
ORDER BY (cantidad_actual - cantidad_minima) ASC;

-- Mostrar artículos vencidos o próximos a vencer (próximos 3 meses)
SELECT 
    codigo_articulo,
    nombre,
    categoria,
    fecha_vencimiento,
    DATEDIFF(fecha_vencimiento, CURDATE()) as dias_hasta_vencimiento
FROM inventario 
WHERE fecha_vencimiento IS NOT NULL
    AND fecha_vencimiento <= DATE_ADD(CURDATE(), INTERVAL 3 MONTH)
ORDER BY fecha_vencimiento ASC;

-- Resumen general del inventario
SELECT 
    COUNT(*) as total_articulos,
    SUM(cantidad_actual * precio_costo) as valor_inventario_costo,
    SUM(cantidad_actual * precio_venta) as valor_inventario_venta,
    COUNT(CASE WHEN activo = 1 THEN 1 END) as articulos_activos,
    COUNT(CASE WHEN cantidad_actual < cantidad_minima THEN 1 END) as alertas_stock_bajo,
    COUNT(CASE WHEN fecha_vencimiento < CURDATE() THEN 1 END) as articulos_vencidos
FROM inventario;

SELECT 'Datos de ejemplo del inventario insertados exitosamente' as status;