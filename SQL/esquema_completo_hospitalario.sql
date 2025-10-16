-- ========================================
-- ESQUEMA COMPLETO SISTEMA HOSPITALARIO
-- ========================================

-- Usar la base de datos
USE sistema_hospitalario;

-- ========================================
-- TABLA DE ESPECIALIDADES MÉDICAS
-- ========================================

CREATE TABLE IF NOT EXISTS especialidades (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(255) NOT NULL,
    area_medica VARCHAR(255),
    codigo_especialidad VARCHAR(20),
    duracion_consulta_minutos INT DEFAULT 30,
    costo_consulta DECIMAL(10,2) DEFAULT 0.00,
    descripcion TEXT,
    activa BOOLEAN DEFAULT TRUE,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    UNIQUE KEY idx_codigo_especialidad (codigo_especialidad),
    INDEX idx_area_medica (area_medica),
    INDEX idx_activa (activa)
);

-- ========================================
-- TABLA DE MÉDICOS
-- ========================================

CREATE TABLE IF NOT EXISTS medicos (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(255) NOT NULL,
    apellido VARCHAR(255) NOT NULL,
    cedula VARCHAR(50) UNIQUE NOT NULL,
    numero_colegiado VARCHAR(50) UNIQUE,
    telefono VARCHAR(50),
    email VARCHAR(255),
    fecha_nacimiento DATE,
    genero ENUM('Masculino', 'Femenino') DEFAULT 'Masculino',
    estado_civil ENUM('Soltero', 'Casado', 'Divorciado', 'Viudo') DEFAULT 'Soltero',
    especialidad_id INT,
    consultorio VARCHAR(50),
    horario_trabajo VARCHAR(255),
    salario_base DECIMAL(10,2),
    fecha_ingreso DATE,
    anos_experiencia INT DEFAULT 0,
    disponible BOOLEAN DEFAULT TRUE,
    activo BOOLEAN DEFAULT TRUE,
    observaciones TEXT,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    FOREIGN KEY (especialidad_id) REFERENCES especialidades(id) ON DELETE SET NULL,
    INDEX idx_cedula (cedula),
    INDEX idx_especialidad (especialidad_id),
    INDEX idx_activo (activo),
    INDEX idx_disponible (disponible)
);

-- ========================================
-- TABLA DE PACIENTES
-- ========================================

CREATE TABLE IF NOT EXISTS pacientes (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(255) NOT NULL,
    apellido VARCHAR(255) NOT NULL,
    cedula VARCHAR(50) UNIQUE NOT NULL,
    telefono VARCHAR(50),
    email VARCHAR(255),
    direccion TEXT,
    fecha_nacimiento DATE,
    genero ENUM('Masculino', 'Femenino') DEFAULT 'Masculino',
    estado_civil ENUM('Soltero', 'Casado', 'Divorciado', 'Viudo') DEFAULT 'Soltero',
    tipo_sangre ENUM('A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-'),
    seguro_social VARCHAR(100),
    contacto_emergencia VARCHAR(255),
    telefono_emergencia VARCHAR(50),
    alergias TEXT,
    activo BOOLEAN DEFAULT TRUE,
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    INDEX idx_cedula (cedula),
    INDEX idx_nombre_apellido (nombre, apellido),
    INDEX idx_activo (activo),
    INDEX idx_fecha_registro (fecha_registro)
);

-- ========================================
-- TABLA DE CITAS MÉDICAS
-- ========================================

CREATE TABLE IF NOT EXISTS citas (
    id INT PRIMARY KEY AUTO_INCREMENT,
    paciente_id INT NOT NULL,
    medico_id INT NOT NULL,
    fecha_cita DATE NOT NULL,
    hora_cita TIME NOT NULL,
    duracion_minutos INT DEFAULT 30,
    tipo_consulta ENUM('Consulta General', 'Control', 'Emergencia', 'Revisión', 'Procedimiento') DEFAULT 'Consulta General',
    estado ENUM('Programada', 'Confirmada', 'En Proceso', 'Completada', 'Cancelada') DEFAULT 'Programada',
    motivo TEXT,
    observaciones TEXT,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    FOREIGN KEY (paciente_id) REFERENCES pacientes(id) ON DELETE CASCADE,
    FOREIGN KEY (medico_id) REFERENCES medicos(id) ON DELETE CASCADE,
    INDEX idx_fecha_cita (fecha_cita),
    INDEX idx_estado (estado),
    INDEX idx_paciente (paciente_id),
    INDEX idx_medico (medico_id),
    INDEX idx_fecha_hora (fecha_cita, hora_cita)
);

-- ========================================
-- TABLA DE FACTURAS
-- ========================================

CREATE TABLE IF NOT EXISTS facturas (
    id INT PRIMARY KEY AUTO_INCREMENT,
    numero_factura VARCHAR(50) UNIQUE NOT NULL,
    paciente_id INT NOT NULL,
    medico_id INT,
    fecha_factura DATE NOT NULL,
    fecha_vencimiento DATE,
    subtotal DECIMAL(12,2) DEFAULT 0.00,
    descuento DECIMAL(12,2) DEFAULT 0.00,
    impuestos DECIMAL(12,2) DEFAULT 0.00,
    total DECIMAL(12,2) NOT NULL,
    estado ENUM('Pendiente', 'Pagada', 'Vencida', 'Anulada') DEFAULT 'Pendiente',
    tipo_pago ENUM('Efectivo', 'Tarjeta', 'Transferencia', 'Crédito') DEFAULT 'Efectivo',
    observaciones TEXT,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    FOREIGN KEY (paciente_id) REFERENCES pacientes(id) ON DELETE CASCADE,
    FOREIGN KEY (medico_id) REFERENCES medicos(id) ON DELETE SET NULL,
    INDEX idx_numero_factura (numero_factura),
    INDEX idx_fecha_factura (fecha_factura),
    INDEX idx_estado (estado),
    INDEX idx_paciente (paciente_id)
);

-- ========================================
-- TABLA DE SERVICIOS/PRODUCTOS
-- ========================================

CREATE TABLE IF NOT EXISTS servicios (
    id INT PRIMARY KEY AUTO_INCREMENT,
    codigo VARCHAR(50) UNIQUE NOT NULL,
    nombre VARCHAR(255) NOT NULL,
    descripcion TEXT,
    categoria ENUM('Consulta', 'Procedimiento', 'Examen', 'Medicamento', 'Hospitalización') DEFAULT 'Consulta',
    precio DECIMAL(10,2) NOT NULL,
    activo BOOLEAN DEFAULT TRUE,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
    INDEX idx_codigo (codigo),
    INDEX idx_categoria (categoria),
    INDEX idx_activo (activo)
);

-- ========================================
-- TABLA DE DETALLES DE FACTURA
-- ========================================

CREATE TABLE IF NOT EXISTS detalle_facturas (
    id INT PRIMARY KEY AUTO_INCREMENT,
    factura_id INT NOT NULL,
    servicio_id INT NOT NULL,
    cantidad INT DEFAULT 1,
    precio_unitario DECIMAL(10,2) NOT NULL,
    descuento_item DECIMAL(10,2) DEFAULT 0.00,
    subtotal_item DECIMAL(10,2) NOT NULL,
    
    FOREIGN KEY (factura_id) REFERENCES facturas(id) ON DELETE CASCADE,
    FOREIGN KEY (servicio_id) REFERENCES servicios(id) ON DELETE CASCADE,
    INDEX idx_factura (factura_id),
    INDEX idx_servicio (servicio_id)
);

-- ========================================
-- TABLA DE INVENTARIO
-- ========================================

CREATE TABLE IF NOT EXISTS inventario (
    id INT PRIMARY KEY AUTO_INCREMENT,
    codigo_articulo VARCHAR(50) UNIQUE NOT NULL,
    nombre VARCHAR(255) NOT NULL,
    descripcion TEXT,
    categoria ENUM('Medicamentos', 'Insumos Médicos', 'Equipos', 'Material Quirúrgico', 'Reactivos', 'Consumibles', 'Otros') DEFAULT 'Medicamentos',
    unidad_medida ENUM('Unidades', 'Cajas', 'Frascos', 'Mililitros', 'Gramos', 'Kilogramos') DEFAULT 'Unidades',
    cantidad_minima INT DEFAULT 10,
    cantidad_actual INT DEFAULT 0,
    precio_costo DECIMAL(10,2),
    precio_venta DECIMAL(10,2),
    fecha_ingreso DATE,
    fecha_vencimiento DATE,
    proveedor VARCHAR(255),
    requiere_receta BOOLEAN DEFAULT FALSE,
    controlado BOOLEAN DEFAULT FALSE,
    activo BOOLEAN DEFAULT TRUE,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    INDEX idx_codigo_articulo (codigo_articulo),
    INDEX idx_categoria (categoria),
    INDEX idx_stock_bajo (cantidad_actual, cantidad_minima),
    INDEX idx_activo (activo),
    INDEX idx_fecha_vencimiento (fecha_vencimiento)
);

-- ========================================
-- TABLA DE MOVIMIENTOS DE INVENTARIO
-- ========================================

CREATE TABLE IF NOT EXISTS movimientos_inventario (
    id INT PRIMARY KEY AUTO_INCREMENT,
    articulo_id INT NOT NULL,
    tipo_movimiento ENUM('Entrada', 'Salida', 'Ajuste', 'Transferencia') NOT NULL,
    cantidad INT NOT NULL,
    cantidad_anterior INT NOT NULL,
    cantidad_nueva INT NOT NULL,
    motivo VARCHAR(255),
    observaciones TEXT,
    usuario VARCHAR(255),
    fecha_movimiento TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
    FOREIGN KEY (articulo_id) REFERENCES inventario(id) ON DELETE CASCADE,
    INDEX idx_articulo (articulo_id),
    INDEX idx_tipo_movimiento (tipo_movimiento),
    INDEX idx_fecha_movimiento (fecha_movimiento)
);

-- ========================================
-- TABLA DE SUBESPECIALIDADES
-- ========================================

CREATE TABLE IF NOT EXISTS subespecialidades (
    id INT PRIMARY KEY AUTO_INCREMENT,
    especialidad_id INT NOT NULL,
    nombre VARCHAR(255) NOT NULL,
    descripcion TEXT,
    activa BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (especialidad_id) REFERENCES especialidades(id) ON DELETE CASCADE,
    INDEX idx_especialidad (especialidad_id),
    INDEX idx_activa (activa)
);

-- ========================================
-- INSERTAR DATOS DE PRUEBA
-- ========================================

-- Insertar especialidades de ejemplo
INSERT IGNORE INTO especialidades (nombre, area_medica, codigo_especialidad, duracion_consulta_minutos, costo_consulta, descripcion) VALUES
('Cardiología', 'Medicina Interna', 'MED-CAR', 45, 80000.00, 'Especialidad médica que se ocupa de las afecciones del corazón'),
('Neurología', 'Medicina Interna', 'MED-NEU', 60, 90000.00, 'Especialidad médica que trata los trastornos del sistema nervioso'),
('Pediatría', 'Pediatría', 'PED-GEN', 30, 60000.00, 'Especialidad médica que se centra en la salud de niños'),
('Ginecología', 'Ginecología', 'GIN-GEN', 40, 70000.00, 'Especialidad médica que trata las enfermedades del sistema reproductor femenino');

-- Insertar servicios de ejemplo
INSERT IGNORE INTO servicios (codigo, nombre, categoria, precio) VALUES
('CONS-GEN', 'Consulta General', 'Consulta', 25000.00),
('CONS-ESP', 'Consulta Especializada', 'Consulta', 45000.00),
('LAB-SANG', 'Examen de Sangre', 'Examen', 15000.00),
('RAD-RX', 'Radiografía', 'Examen', 35000.00),
('ECG-001', 'Electrocardiograma', 'Examen', 30000.00),
('ECO-001', 'Ecografía', 'Examen', 50000.00),
('CIR-MEN', 'Cirugía Menor', 'Procedimiento', 150000.00),
('HOSP-DIA', 'Hospitalización por día', 'Hospitalización', 80000.00);

-- Insertar médicos de ejemplo
INSERT IGNORE INTO medicos (nombre, apellido, cedula, numero_colegiado, telefono, email, especialidad_id, consultorio, disponible) VALUES
('Juan Carlos', 'Pérez López', '001-101010-1001A', 'MED-001', '8888-1111', 'jperez@hospital.com', 1, 'Consultorio 101', TRUE),
('María Elena', 'García Rodríguez', '001-202020-2002B', 'MED-002', '8888-2222', 'mgarcia@hospital.com', 2, 'Consultorio 201', TRUE),
('Carlos Alberto', 'López Martínez', '001-303030-3003C', 'MED-003', '8888-3333', 'clopez@hospital.com', 1, 'Consultorio 102', TRUE),
('Ana Sofía', 'Martínez González', '001-404040-4004D', 'MED-004', '8888-4444', 'amartinez@hospital.com', 3, 'Consultorio 301', TRUE);

-- Insertar pacientes de ejemplo
INSERT IGNORE INTO pacientes (nombre, apellido, cedula, telefono, email, tipo_sangre, activo) VALUES
('Roberto', 'Hernández Silva', '001-111111-1111E', '7777-1111', 'rhernandez@email.com', 'O+', TRUE),
('Lucía', 'Morales Castro', '001-222222-2222F', '7777-2222', 'lmorales@email.com', 'A+', TRUE),
('Miguel', 'Vargas Jiménez', '001-333333-3333G', '7777-3333', 'mvargas@email.com', 'B+', TRUE),
('Carmen', 'Solís Ramírez', '001-444444-4444H', '7777-4444', 'csolis@email.com', 'AB+', TRUE);

-- ========================================
-- VERIFICACIÓN FINAL
-- ========================================

-- Mostrar todas las tablas creadas
SHOW TABLES;

-- Contar registros en tablas principales
SELECT 
    'Especialidades' as tabla, COUNT(*) as registros FROM especialidades
UNION ALL
SELECT 
    'Médicos' as tabla, COUNT(*) as registros FROM medicos
UNION ALL
SELECT 
    'Pacientes' as tabla, COUNT(*) as registros FROM pacientes
UNION ALL
SELECT 
    'Servicios' as tabla, COUNT(*) as registros FROM servicios;

SELECT 'Esquema completo creado exitosamente' as status;