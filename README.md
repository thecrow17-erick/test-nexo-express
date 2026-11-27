# PosExpress — Guía de ejecución

Sistema de consola interactiva (`.NET 9`, EF Core, SQL Server y `Spectre.Console`) con esquemas `express` y `erp` y soporte dinámico para estrategias de negocio **Base** y **GanaMax**.

## Requisitos previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Docker y Docker Compose

---

## 1. Levantar la base de datos (Docker Compose)

Desde la raíz del proyecto, inicia el contenedor de SQL Server definido en `compose.yaml` (`localhost,1433`):

```bash
docker compose up -d
```

Verificar que el contenedor `sqlserver_service` esté activo:

```bash
docker compose ps
```

Para detener el contenedor cuando termines:

```bash
docker compose down
```

> Si necesitas reiniciar la base de datos completamente desde cero (borrando el volumen), usa `docker compose down -v`.

---

## 2. Aplicar migraciones y ejecutar los Seeders

Con SQL Server en ejecución, corre el seeder para crear la base de datos `PosExpressDb` (esquemas `express` y `erp` con sus 7 tablas) e insertar los datos iniciales de prueba (operación idempotente):

```bash
dotnet run --project PosExpress -- --seed
```

---

## 3. Ejecutar la aplicación

### Consola interactiva (menú principal)

```bash
dotnet run --project PosExpress
```

Desde el menú podrás ejecutar las 4 transacciones del negocio, alternar entre **Base** y **GanaMax**, consultar inventario e historial de ventas, o lanzar los escenarios de demostración.

### Demostración automatizada (Base + GanaMax)

```bash
dotnet run --project PosExpress -- --demo
```

---

---

# Test: Cuestionario

### 1. ¿Qué significa “VOID” cuando se encuentra en una clase?
**R.** Significa un método de la clase que no devuelve ningún valor.

---

### 2. Corrige si existe algo mal en el código:
```csharp
switch (variable)
{
    case val1;
    case val2;
    default:
}
```
**R.** En los case tiene ';' en ves de ':', por eso es un error de sintaxis.

---

### 3. ¿Qué es una namespace y presenta 3 ejemplos de namespaces en .NET?
**R.** Es un espacio de nombres que se utiliza para agrupar las clases.
System puede ser como Int32, también La Collections, Tambien cuando creas una librería el nombre de la librería puede apuntar a una clase de esa librería.

---

### 4. ¿Cuál es la diferencia esencial entre la programación estructurada y la orientada a objetos?
**R.** Programación estructurada esta centrado en dividir los problemas en operaciones secuenciales, los POO agrupa atributos y método dentro un mismo objeto.

---

### 5. Diferencia entre campos private, public e internal
**R.** Privado solo es accesible dentro de una clase o objeto, public significa que es accesible desde cualquier código que llama a la clase instanciada, internal es accesible desde cualquier clase dentro del mismo proyecto.

---

### 6. Definir los campos de las clases de objetos necesarias para almacenar la información relativa a grupos de empleados de una empresa. Con las siguientes consideraciones:
- **a.** Cada empleado tendrá la siguiente información: nombre, código entre [1,10000], puesto de trabajo, sueldo base, una referencia a su superior directo y una referencia al grupo al que pertenece.
- **b.** Cada grupo tendrá información sobre: nombre de oficina, código numérico del área departamental entre [1 y 23] y una lista de referencias a sus empleados.

**R.**
```csharp
public class Grupo
{
    private int _codigoArea;

    public string NombreOficina { get; set; }

    public int CodigoArea
    {
        get => _codigoArea;
        set => _codigoArea = (value >= 1 && value <= 23)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "El código de área debe estar entre 1 y 23.");
    }

    public List<Empleado> Empleados { get; set; } = new List<Empleado>();
}

public class Empleado
{
    private int _codigo;

    public string Nombre { get; set; }

    public int Codigo
    {
        get => _codigo;
        set => _codigo = (value >= 1 && value <= 10000)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "El código debe estar entre 1 y 10000.");
    }

    public string PuestoTrabajo { get; set; }
    public decimal SueldoBase { get; set; }
    public Empleado SuperiorDirecto { get; set; }
    public Grupo Grupo { get; set; }
}
```

---

### 7. Defina con sus propias palabras que es un Framework o marco de trabajo. Mencione algunos ejemplos.
**R.** Framework es un marco de trabajo donde se tiene sus propio conjunto reglas, herramientas y flujo de control para programar o trabajar, un ejemplo de framework de programación es angular, un marco de trabajo igual viene siendo Scrum.

---

### 8. Mencione al menos 3 características más relevantes de las últimas versiones del .NET Framework >= 4.7
**R.** El soporte de tuplas se puede manejar de forma ligera sin crear clases o métodos auxiliares, Tambien la compatibilidad con librería modernas y el mas uso de ORM's, Y un mejor escalado visual en monitor de visualización para proyectos con formularios.

---

### 9. Describir que hace el método y corrija los errores:
```csharp
public void metodo (int() lista, int pos)
{
    int result = 0;
    for (i = pos; i < length; i++)
    {
        result += lista[i];
    }
    return result;
}
```
**R.** el tipo es void del método pero esta queriendo devolver un int, entonces primera cambiar el tipo de resultado del método, igual es que esta llamando 'length' ahi mas que seguro debe querer llamar el tamaño de la variable lista.

---

### 10. Escribe el código para dada la cadena de caracteres "farmacorp" la despliegue en pantalla al revés
**R.**
```csharp
string cadena = "farmacorp";
string invertida = "";

for (int i = cadena.Length - 1; i >= 0; i--)
{
    invertida += cadena[i];
}

Console.WriteLine(invertida);
```

---

### 11. ¿Qué es el Common Language Runtime y para qué sirve?
**R.** es el motor de ejecución de la plataforma de .NET que funciona para compilar código intermedio a código de maquina mediante una compilación JustInTime.

---

### 12. Definir una clase de nombre Persona con las siguientes consideraciones:
- **a.** Atributos: nombre, edad, peso.
- **b.** Un método llamado Saludo que no reciba parámetros y que a su nombre le concatene al inicio la palabra "Hola_".
- **c.** Un método llamado Calcula que no reciba parámetros y devuelva el producto de su edad por su peso.

**R.**
```csharp
public class Persona
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public double Peso { get; set; }

    public string Saludo()
    {
        return "Hola_" + Nombre;
    }

    public double Calcula()
    {
        return Edad * Peso;
    }
}
```

---

### 13. Escribe el código para declarar una instancia de la clase anterior, asignar valores a todos sus atributos, mostrar en pantalla el resultado de invocar a los métodos "Saludo" y "Calcula".
**R.**
```csharp
Persona persona = new Persona();
persona.Nombre = "Ana";
persona.Edad = 28;
persona.Peso = 62.5;

Console.WriteLine(persona.Saludo());  // Salida: Hola_Ana
Console.WriteLine(persona.Calcula()); // Salida: 1750
```

---

### 14. Explique las 3 primeras formas normales de base de datos.
**R.** 1FN: Todo los atributos debe mantener valores atomicos y no deben existir gurpos repititivos
2FN Debe cumplir la 1FN, que todos los atributos deben depender del PK.
3FN: Debe cumplir el 2FN, y no debe haber una dependencia transitica, es decir ningun FK/PK debe volverse nulo

---

### 15. Explique el significado de JOIN en una consulta de base de datos.
**R.** Interseccion de tablas, como funciona en conjuntos un debe haber una condicion de relacion para que haya coincidencias en las tablas, aunque Tambien existen otros metodos como el LEFT que se declina mas para las coincidencias de la tabla de la izquierda.

---

### 16. Escribe el código Sql para realizar las siguientes acciones:
- **a.** Crear una tabla de nombre "Productos" que tenga un campo: nombre, precio y fecha.
- **b.** Insertar el producto "Leche Pil" con fecha del 17 de noviembre de 2017 y precio de Bs 5.50.
- **c.** Cambiar el nombre del producto "Leche Pil" a "Leche Pil Deslactosada"
- **d.** Mostrar el nombre de todos los productos que cuesten más de Bs 6
- **e.** Borrar todos los productos donde el precio este comprendido entre Bs. 5 y 6

**R.**
```sql
CREATE TABLE Productos (
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    Fecha DATE NOT NULL
);

INSERT INTO Productos (Nombre, Precio, Fecha)
VALUES ('Leche Pil', 5.50, '2017-11-17');

UPDATE Productos
SET Nombre = 'Leche Pil Deslactosada'
WHERE Nombre = 'Leche Pil';

SELECT Nombre
FROM Productos
WHERE Precio > 6;

DELETE FROM Productos
WHERE Precio BETWEEN 5 AND 6;
```

---

### 17. Se tiene un “sistemaA” en producción que usa una librería de versión v.1.1.3. La librería ha tenido actualizaciones constantes, liberándose versiones: v.1.1.4, v.1.2.0, v.2.0.0, v.2.1.3. En el “sistemaA” se ha detectado un error en la librería que ha sido solucionado en la siguiente versión y compatible con versiones anteriores, cuál de las versiones de esta librería actualizaría para el “sistemaA” y por qué.
**R.** Actualizaría a la versión v.1.1.4. segun el versionado semantico pasar de 1.1.3 a 1.1.4 corresponde a una actualización de parche diseñada exclusivamente para corregir errores manteniendo compatibilidad hacia atrás. TOdo para resolver el fallo en produccion con el menor riesgo posible, evitando nuevas cosas que no se probaron

---

### 18. Qué tipo de algoritmo y/o cifrado aconseja para almacenar las contraseñas en un repositorio de datos.
**R.** Debe ser un cifrado no reversible, para que no se pueda decifrar, el mas ideal seria un cifrado hash ya que es unidireccional.

---

### 19. Describa los métodos de autenticación web que usa o haya usado.
**R.** Los json web tokens, usando coockies para guardar el token del cliente para la validacion del sistema. Autenticacion por active directory usando ldap, autenticacion oAuth de google y Autenticacion de 2 pasos.

---

### 20. Mencione al menos 3 patrones de diseños que usa o haya usado en proyectos.
**R.** Patron builder para construir diferentes tipos de pedidos de compras, patron state para el manejo de estado de un lote de pago al banco, y patron estrategia para la validacion de consulta de datos a base de datos SQL o HANA para addons en SAP.