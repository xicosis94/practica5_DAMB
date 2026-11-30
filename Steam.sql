-- 1. Todas las columnas
SHOW COLUMNS FROM games;   -- o: DESCRIBE games;

-- 2. Géneros distintos
-- Si cada fila tiene un solo valor en Genre:
SELECT DISTINCT Genre FROM games;

-- 3. Solo Linux
SELECT * FROM games
WHERE PlatformLinux = TRUE AND PlatformMac = FALSE AND PlatformWindows = FALSE;

-- 4. Juegos de rol por nota
SELECT * FROM games
WHERE Genre LIKE '%RPG%'
ORDER BY Metacritic DESC;

-- 5. En español pero no en francés
SELECT * FROM games
WHERE SupportedLanguages LIKE '%Spanish%'
  AND SupportedLanguages NOT LIKE '%French%';

-- 6. Precio inicial, final y diferencia
SELECT Name, PriceInitial, PriceFinal, (PriceInitial - PriceFinal) AS Diferencia
FROM games;

-- 7. Juegos del siglo pasado (siglo XX: 1901-2000)
SELECT COUNT(*) FROM games
WHERE ReleaseYear BETWEEN 1901 AND 2000;

-- 8. Nombre acaba en N u O
SELECT * FROM games
WHERE Name LIKE '%N' OR Name LIKE '%O';

-- 9. Empiezan por A y con mando
SELECT * FROM games
WHERE Name LIKE 'A%' AND ControllerSupport IS NOT NULL AND ControllerSupport <> '';
-- (si es booleano: AND ControllerSupport = TRUE)

-- 10. Entre 2000 y 2010
SELECT * FROM games
WHERE ReleaseYear BETWEEN 2000 AND 2010;

-- 11. Saga Final Fantasy
SELECT * FROM games
WHERE Name LIKE '%Final Fantasy%';

-- 12. Deportes con más de 3 desarrolladores
SELECT * FROM games
WHERE Genre LIKE '%Sports%' AND DeveloperCount > 3;

-- 13. Juegos por categoría
SELECT Category, COUNT(*) AS Total
FROM games
GROUP BY Category;

-- 14. Juegos por año
SELECT ReleaseYear, COUNT(*) AS Total
FROM games
GROUP BY ReleaseYear;

-- 15. Años con nota media entre 6 y 8 (Metacritic va de 0 a 100, así que 6-8 equivale a 60-80)
SELECT ReleaseYear, COUNT(*) AS Total, AVG(Metacritic) AS Media
FROM games
GROUP BY ReleaseYear
HAVING AVG(Metacritic) BETWEEN 60 AND 80;

-- 16. Máxima, mínima y media por género
SELECT Genre, MAX(Metacritic) AS Maxima, MIN(Metacritic) AS Minima, AVG(Metacritic) AS Media
FROM games
GROUP BY Genre;

-- 17. Top 10 de 2012
SELECT * FROM games
WHERE ReleaseYear = 2012
ORDER BY Metacritic DESC
LIMIT 10;

-- 18. Top 10 más nuevos, single player
SELECT * FROM games
WHERE Category LIKE '%Single%'
ORDER BY ReleaseDate DESC
LIMIT 10;

-- 19. Nota media de juegos para mayores de 18
SELECT AVG(Metacritic) AS MediaNota
FROM games
WHERE RequiredAge >= 18;

-- 20. Juegos por edad requerida
SELECT RequiredAge, COUNT(*) AS Total
FROM games
GROUP BY RequiredAge;

-- 21. Años con menos de 300 juegos
SELECT ReleaseYear, COUNT(*) AS Total
FROM games
GROUP BY ReleaseYear
HAVING COUNT(*) < 300;

-- 22. Mac pero no Windows
SELECT * FROM games
WHERE PlatformMac = TRUE AND PlatformWindows = FALSE;

-- 23. Precio final mayor que el inicial
SELECT * FROM games
WHERE PriceFinal > PriceInitial;

-- 24. No valorados en dólares
SELECT * FROM games
WHERE PriceCurrency <> 'USD';

-- 25. Nota mayor que 0 pero suspendido (menos de 50)
SELECT * FROM games
WHERE Metacritic > 0 AND Metacritic < 50;

-- 26. Top 15 con más DLC
SELECT * FROM games
ORDER BY DLCCount DESC
LIMIT 15;

-- 27. Solo en inglés
SELECT * FROM games
WHERE SupportedLanguages = 'English';

-- 28. Nombre en minúscula y web en mayúscula, de acción o casuales
SELECT LOWER(Name) AS Nombre, UPPER(Website) AS Web
FROM games
WHERE Genre LIKE '%Action%' OR Genre LIKE '%Casual%';

-- 29. Indie con mayor nota
SELECT * FROM games
WHERE Genre LIKE '%Indie%'
ORDER BY Metacritic DESC
LIMIT 1;

-- 30. Indie con menor nota (excluyo los 0, que suelen significar "sin nota")
SELECT * FROM games
WHERE Genre LIKE '%Indie%' AND Metacritic > 0
ORDER BY Metacritic ASC
LIMIT 1;