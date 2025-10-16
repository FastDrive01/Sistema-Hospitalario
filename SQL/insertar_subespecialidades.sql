-- ========================================
-- INSERTAR SUBESPECIALIDADES DE EJEMPLO
-- ========================================

USE sistema_hospitalario;

-- Insertar subespecialidades para Cardiología (ID 1)
INSERT IGNORE INTO subespecialidades (especialidad_id, nombre, descripcion, activa) VALUES
(1, 'Cardiología Intervencionista', 'Procedimientos invasivos del corazón', TRUE),
(1, 'Electrofisiología', 'Estudio de los trastornos del ritmo cardíaco', TRUE),
(1, 'Cardiología Pediátrica', 'Cardiología especializada en niños', TRUE);

-- Insertar subespecialidades para Neurología (ID 2)
INSERT IGNORE INTO subespecialidades (especialidad_id, nombre, descripcion, activa) VALUES
(2, 'Neurología Pediátrica', 'Trastornos neurológicos en niños', TRUE),
(2, 'Epileptología', 'Especialidad en epilepsia', TRUE);

-- Insertar subespecialidades para Ginecología (ID 4)
INSERT IGNORE INTO subespecialidades (especialidad_id, nombre, descripcion, activa) VALUES
(4, 'Oncología Ginecológica', 'Cáncer del sistema reproductor femenino', TRUE),
(4, 'Medicina Reproductiva', 'Tratamientos de fertilidad', TRUE),
(4, 'Ginecología Endoscópica', 'Cirugía mínimamente invasiva', FALSE);

-- Verificar las subespecialidades insertadas
SELECT 
    e.nombre as especialidad,
    s.nombre as subespecialidad,
    s.activa
FROM especialidades e
LEFT JOIN subespecialidades s ON e.id = s.especialidad_id
ORDER BY e.id, s.nombre;

-- Contar subespecialidades por especialidad
SELECT 
    e.nombre as especialidad,
    COUNT(s.id) as total_subespecialidades,
    COUNT(CASE WHEN s.activa = 1 THEN 1 END) as subespecialidades_activas
FROM especialidades e
LEFT JOIN subespecialidades s ON e.id = s.especialidad_id
GROUP BY e.id, e.nombre
ORDER BY e.id;