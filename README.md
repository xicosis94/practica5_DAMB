# Práctica 5 · DAMB

Aplicación de consola en C# (.NET 10) que reúne cuatro bloques de ejercicios, sobre arrays, decimales, números y cadenas de texto, accesibles desde un menú principal. Incluye además un conjunto de 30 consultas SQL sobre una tabla de videojuegos.

## Índice

- [Requisitos y ejecución](#requisitos-y-ejecución)
- [Estructura del proyecto](#estructura-del-proyecto)
- [MenuPrincipal](#menuprincipal)
- [MenuArrays](#menuarrays)
- [MenuDecimal](#menudecimal)
- [MenuNumeros](#menunumeros)
- [MenuStrings](#menustrings)
- [Consultas SQL](#consultas-sql)
- [Trabajo con Git](#trabajo-con-git)
- [Autores](#autores)
- [Limitaciones conocidas](#limitaciones-conocidas)

## Requisitos y ejecución

Se necesita el SDK de .NET 10. Desde la raíz del repositorio:

```bash
dotnet run --project MenuPrincipal
```

Cada bloque se puede ejecutar también por separado, por ejemplo:

```bash
dotnet run --project MenuArrays
```

## Estructura del proyecto

```text
practica5_DAMB/
├── MenuPrincipal/   Acceso a los cuatro bloques
├── MenuArrays/      7 ejercicios con colecciones de números
├── MenuDecimal/     3 ejercicios con decimales
├── MenuNumeros/     6 ejercicios con números
├── MenuStrings/     6 ejercicios con cadenas de texto
├── Steam.sql        30 consultas SQL
└── README.md
```

Cada carpeta `Menu...` es un proyecto independiente con su propio archivo `.csproj`.

## MenuPrincipal

`Program.cs` muestra el menú general. Ejecuta el proyecto elegido con `dotnet run`, espera a que termine y vuelve al menú.

| Opción | Acción |
|---|---|
| 1 | Abre MenuArrays |
| 2 | Abre MenuDecimal |
| 3 | Abre MenuNumeros |
| 4 | Abre MenuStrings |
| 0 | Salir |

| Función | Descripción |
|---|---|
| `Lanzar(proyecto)` | Ejecuta el proyecto indicado y espera a que finalice. |
| `BuscarRaiz()` | Localiza la carpeta raíz buscando `MenuArrays`. |

## MenuArrays

`Program.cs` muestra el menú, ejecuta una sola opción y termina. Los métodos públicos de los ejercicios se llaman `Ejecutar()`.

| Op. | Archivo | Clase | Descripción | Autoría |
|---|---|---|---|---|
| 1 | `calcularMaximo.cs` | `Maximo` | Lee enteros hasta introducir -1 y muestra el mayor. | Nicolae |
| 2 | `calcularMinimo.cs` | `CalcularMinimo` | Lee enteros hasta introducir -1 y muestra el menor. | LucasPadron |
| 3 | `calcularMediana.cs` | `Array_mediana` | Pide cuántos números habrá, los ordena y muestra la mediana. | lusiim |
| 4 | `calcularMedia.cs` | `Media` | Pide cinco enteros y muestra su media. | Santiago Jose Arderius |
| 5 | `ordenarMenorMayor.cs` | `ordenarMenorMayor` | Lee enteros hasta escribir `fin` y los ordena de menor a mayor con el método auxiliar `Ordenar`. | Kyleglezz |
| 6 | `calcularDesviacionTipica.cs` | `ArrayOperations` | Calcula la desviación típica poblacional del array fijo 1, 2, 3, 4, 5 y devuelve el resultado. | alejandrosanchezmirquez-arch |
| 7 | `cambioBinario.cs` | `CambioBinario` | Convierte cada número en 0 si es menor que un valor dado, o en 1 si es mayor o igual. | Nicolae |

## MenuDecimal

`Programa.cs` es el punto de entrada, `Menu.cs` gestiona las opciones con `MostrarMenu()` y `DatosMenu.cs` proporciona sus textos con `getMenuOpciones()`. El menú se repite hasta elegir 0. Los ejercicios usan el método `ejecutar()`.

| Op. | Archivo | Clase | Descripción | Autoría |
|---|---|---|---|---|
| 1 | `RedondearAlza.cs` | `RedondearAlza` | Redondea al alza los números introducidos hasta escribir 0. | Nicolae |
| 2 | `EliminarDecimales.cs` | `EliminarDecimales` | Elimina la parte decimal de un número, sin redondear. | LucasPadron |
| 3 | `EcuacionSegundoGrado.cs` | `EcuacionSegundoGrado` | Resuelve una ecuación de segundo grado a partir de sus coeficientes e indica si no tiene soluciones reales. | lusiim |

## MenuNumeros

`Program.cs` es el punto de entrada, `Menu.cs` gestiona las opciones con `MostrarMenu()` y `DatosMenu.cs` proporciona sus textos con `getMenuOpciones()`. El menú se repite hasta elegir 0. Los ejercicios usan el método `ejecutar()`.

| Op. | Archivo | Clase | Descripción | Autoría |
|---|---|---|---|---|
| 1 | `CalcularPrimo.cs` | `CalcularPrimo` | Comprueba si los números introducidos son primos, hasta escribir 0. | Nicolae |
| 2 | `CalcularFactorial.cs` | `CalcularFactorial` | Calcula el factorial de un entero entre 0 y 20. | LucasPadron |
| 3 | `DevolverHora.cs` | `DevolverHora` | Convierte una cantidad de segundos en horas, minutos y segundos. | lusiim |
| 4 | `NumeroPell.cs` | `NumeroPell` | Muestra los 15 primeros números de la serie de Pell, empezando por 0. | lusiim |
| 5 | `NumeroArmstrong.cs` | `NumeroArmstrong` | Comprueba si un número es de Armstrong y devuelve `true` o `false`. | Kyleglezz |
| 6 | `NumeroDigitosDiferentes.cs` | `NumeroDigitosDiferentes` | Comprueba si todos los dígitos son distintos y devuelve `true` o `false`. | alejandrosanchezmirquez-arch |

## MenuStrings

`Program.cs` es el punto de entrada, `Menu.cs` gestiona las opciones con `MostrarMenu()` y `DatosMenu.cs` proporciona sus textos con `getMenuOpciones()`. El menú se repite hasta elegir 0. Los ejercicios usan el método `ejecutar()`.

| Op. | Archivo | Clase | Descripción | Autoría |
|---|---|---|---|---|
| 1 | `Palindromo.cs` | `Palindromo` | Comprueba si un texto es un palíndromo, ignorando espacios y mayúsculas, hasta escribir 0. | Nicolae |
| 2 | `MayusculasMinusculas.cs` | `MayusculasMinusculas` | Muestra una frase en minúsculas y en mayúsculas. | LucasPadron |
| 3 | `DevolverOcurrencias.cs` | `DevolverOcurrencias` | Cuenta las veces que aparece un carácter en un texto, distinguiendo mayúsculas. | lusiim |
| 4 | `RepetirFrases.cs` | `RepetirFrases` | Repite dos textos el número de veces indicado. | lusiim |
| 5 | `StringDuplicarLetras.cs` | `StringDuplicarLetras` | Duplica cada carácter: `NBA` → `NNBBAA`. | Kyleglezz |
| 6 | `BorrarApariciones.cs` | `BorrarApariciones` | Elimina del primer texto las apariciones del segundo, distinguiendo mayúsculas por defecto. | alejandrosanchezmirquez-arch |

## Consultas SQL

El archivo `Steam.sql` contiene 30 consultas sobre la tabla `games`, con sintaxis de estilo MySQL (`SHOW COLUMNS`, `LIMIT`). Se ejecutan desde un cliente de base de datos y no están conectadas con la aplicación C#. El repositorio contiene las consultas, no el script de creación de la tabla ni sus datos.

Autoría: LucasPadron.

| N.º | Consulta |
|---|---|
| 1 | Columnas de la tabla |
| 2 | Géneros distintos |
| 3 | Juegos solo para Linux |
| 4 | Juegos de rol ordenados por nota |
| 5 | Juegos en español pero no en francés |
| 6 | Precio inicial, precio final y diferencia |
| 7 | Cantidad de juegos del siglo XX |
| 8 | Nombres que terminan en N u O |
| 9 | Nombres que empiezan por A, con soporte de mando |
| 10 | Juegos publicados entre 2000 y 2010 |
| 11 | Saga Final Fantasy |
| 12 | Juegos de deportes con más de 3 desarrolladores |
| 13 | Cantidad de juegos por categoría |
| 14 | Cantidad de juegos por año |
| 15 | Años con nota media entre 60 y 80 |
| 16 | Nota máxima, mínima y media por género |
| 17 | Los 10 mejores juegos de 2012 |
| 18 | Los 10 juegos para un jugador más recientes |
| 19 | Nota media de los juegos para mayores de 18 |
| 20 | Cantidad de juegos por edad requerida |
| 21 | Años con menos de 300 juegos |
| 22 | Juegos para Mac pero no para Windows |
| 23 | Juegos con precio final mayor que el inicial |
| 24 | Juegos con precio en una moneda distinta del dólar |
| 25 | Juegos con nota mayor que 0 y menor que 50 |
| 26 | Los 15 juegos con más DLC |
| 27 | Juegos solo en inglés |
| 28 | Juegos de acción o casuales: nombre en minúsculas y web en mayúsculas |
| 29 | Juego indie con mayor nota |
| 30 | Juego indie con menor nota, excluyendo los de nota 0 |

## Trabajo con Git

Cada bloque se desarrolló en una rama propia para integrarlo después en `main`.

| Rama | Contenido | Forma de integración |
|---|---|---|
| `array` | MenuArrays | `git merge --no-ff` |
| `decimal` | MenuDecimal | `git merge --no-ff` |
| `numeros` | MenuNumeros | `git merge --no-ff` |
| `string` | MenuStrings | `git merge --no-ff` |
| `sql` | `Steam.sql` | Se copia solo el archivo |

La rama `sql` no se fusiona completa porque sus borrados de archivos antiguos provocan conflictos con los demás bloques. El archivo se incorpora así:

```bash
git restore --source=origin/sql -- Steam.sql
```

## Autores

La autoría de las tablas se ha asignado según quién añadió inicialmente cada ejercicio, de acuerdo con el historial de Git. Después hubo cambios de nombre, ubicación y formato.

| Autor (nombre en Git) | Aportaciones principales |
|---|---|
| Nicolae | Máximo, binarización, redondeo, primos, palíndromo y menús |
| LucasPadron | Mínimo, eliminar decimales, factorial, mayúsculas y minúsculas, SQL |
| lusiim | Mediana, ecuación, conversión de segundos, Pell, ocurrencias, repetir textos y menú inicial de arrays |
| Kyleglezz | Ordenación, Armstrong y duplicar letras |
| alejandrosanchezmirquez-arch | Desviación típica, dígitos diferentes y borrar apariciones |
| Santiago Jose Arderius | Media |

## Limitaciones conocidas

- **Desviación típica** (Arrays, 6): devuelve el resultado, pero el menú no lo muestra.
- **Armstrong y dígitos diferentes** (Números, 5 y 6): devuelven el resultado, pero el menú no lo muestra.
- **Palíndromo** (Strings, 1): solo compara el primer y el último carácter, por lo que da por válidos textos como `abca`.
- **Validación de entradas:** algunos ejercicios se cierran con un error si el dato introducido no tiene el formato esperado.
