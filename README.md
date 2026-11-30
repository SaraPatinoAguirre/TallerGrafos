# TallerGrafos
Como ejecutar el programa:
1. Requisitos previos
- Tener instalado **.NET SDK 8.0** (o superior).
- Contar con los archivos planos de entrada (`city.txt` y `packages.txt`) dentro de la carpeta del proyecto (`DeliveryRoutes`).

Compilar el proyecto
Abra una terminal, ubíquese en la carpeta `DeliveryRoutes` y ejecute:

```bash
cd DeliveryRoutes
dotnet build

Explicación:
¿Por qué no se prueban todas las combinaciones?
Con 30 paquetes existen 60 paradas en total (30 recogidas y 30 entregas). Evaluar todas las rutas posibles, para determinar cual es la mejor ruta es computacionalmente inviable en un tiempo razonable, tomaría demasiado tiempo encontrar la mejor ruta, y si habláramos por ejemplo de sistemas que tuvieran que funcionar en tiempo real como Uber o Indrive, tener que evaluar todas las posibles rutas en caso de un accidente de trafico o un cierre vial, no sería eficiente. La mejor soución en este tipo de casos es comenzar a determinar que es lo más importante o primordial y desde allí tomar decisiones, dado que nos permitirá dar prioridad por ejemplo si este repartidor tuviera un tiempo limite para hacer las entregas o recoger los paquetes.
Teniendo esto como punto de partida en el ejercicio se hace uso de Dijkstra para hacer el calculo de los caminos mínimos hacia un objetivo puntual, el mapa se modela como un grafo dirigido con lista de adyacencia (Graph<string>), agregando dos aristas opuestas para calles TwoWay y una sola arista para calles OneWay. Mediante el algoritmo de Dijkstra con cola de prioridad (ShortestPaths), se calculan las distancias mínimas en metros y los predecesores entre la posición inicial y los puntos de recogida/entrega, respetando el sentido de las calles.

Heurística para el orden de las paradas
Se realiza una construcción inicial orientada a puntos lejanos, seleccionando únicamente paradas válidas (recogidas pendientes o entregas de paquetes ya recogidos), priorizando visitar primero las tareas más alejadas del punto de partida para evitar dejar paradas aisladas en los extremos al final del recorrido, lo que permite tener mucho más control hacia las ultimas tareas pendientes de realizar y que le permitan al repartidor regresar eficientemente a su punto de inicio una vez termina sus labores. 
Sobre la ruta inicial válida, se extrae cada paquete (su recogida y su entrega) y se prueban todas las posiciones válidas donde la recogida ocurra antes que la entrega. Si la nueva ruta es válida y reduce la distancia total, se acepta el cambio. Este proceso se repite usando varias semillas fijas de Random para explorar distintos órdenes de evaluación.
Se comprueba con IsValid que todos los paquetes se recojan y entreguen exactamente una vez en el orden correcto y que la suma de tramos coincida con el total reportado.

Salida completa del programa:
Posicion inicial: D
Paquetes: 30 Ubicaciones: 100 Calles: 142 (30 de un solo sentido)
1. En D: recoger paquete 18.
2. Ir de D a BE (620 m): recoger paquete 7.
Camino: D -> BT -> BE
3. Ir de BE a X (490 m): recoger paquete 12.
Camino: BE -> E -> X
4. Ir de X a CN (990 m): recoger paquetes 1, 2 y 3.
Camino: X -> B -> BU -> CN
5. Ir de CN a AM (780 m): recoger paquete 30.
Camino: CN -> BU -> AM
6. Ir de AM a BW (1370 m): entregar paquete 30.
Camino: AM -> AK -> S -> K -> N -> BW
7. Ir de BW a R (630 m): recoger paquetes 6 y 21.
Camino: BW -> CL -> R
8. Ir de R a CL (360 m): recoger paquete 14.
Camino: R -> CL
9. Ir de CL a BN (450 m): entregar paquete 7.
Camino: CL -> BN
10. Ir de BN a AX (1280 m): recoger paquete 17.
Camino: BN -> N -> K -> S -> AK -> AX
11. Ir de AX a AQ (170 m): entregar paquete 6 y recoger paquete 9.
Camino: AX -> AQ
12. Ir de AQ a CS (560 m): recoger paquete 19.
Camino: AQ -> BS -> CS
13. Ir de CS a BS (310 m): recoger paquete 25.
Camino: CS -> BS
14. Ir de BS a CH (460 m): recoger paquete 10.
Camino: BS -> CT -> CJ -> CH
15. Ir de CH a CU (1050 m): recoger paquete 15.
Camino: CH -> CJ -> CV -> BX -> CU
16. Ir de CU a M (1060 m): entregar paquete 1.
Camino: CU -> CV -> W -> CM -> M
17. Ir de M a BV (2090 m): entregar paquete 19.
Camino: M -> CM -> AE -> AP -> AM -> AK -> AX -> F -> BV
18. Ir de BV a AB (470 m): recoger paquete 4.
Camino: BV -> AB
19. Ir de AB a AO (2330 m): entregar paquete 3 y recoger paquete 11.
Camino: AB -> BV -> F -> AX -> S -> BP -> AL -> A -> AO
20. Ir de AO a AI (170 m): recoger paquete 24.
Camino: AO -> AI
21. Ir de AI a BM (550 m): entregar paquetes 2 y 10.
Camino: AI -> AS -> BM
22. Ir de BM a BI (1750 m): recoger paquete 13.
Camino: BM -> AS -> BH -> BL -> CO -> BI
23. Ir de BI a Q (1380 m): recoger paquetes 22 y 29.
Camino: BI -> CO -> AZ -> V -> O -> BY -> Q
24. Ir de Q a BF (1560 m): entregar paquete 18.
Camino: Q -> BY -> O -> I -> BG -> BA -> AG -> BF
25. Ir de BF a AP (760 m): entregar paquete 11.
Camino: BF -> X -> B -> AP
26. Ir de AP a AT (350 m): entregar paquetes 14 y 15 y recoger paquete 27.
Camino: AP -> AT
27. Ir de AT a AP (350 m): entregar paquete 22 y recoger paquete 5.
Camino: AT -> AP
28. Ir de AP a BU (740 m): recoger paquetes 8 y 28.
Camino: AP -> AM -> BU
29. Ir de BU a CT (1140 m): entregar paquete 4.
Camino: BU -> AM -> AK -> AX -> AQ -> BS -> CT
30. Ir de CT a CV (600 m): entregar paquete 28.
Camino: CT -> BK -> CV
31. Ir de CV a T (820 m): entregar paquetes 24 y 27.
Camino: CV -> W -> CF -> T
32. Ir de T a BE (440 m): entregar paquete 21.
Camino: T -> BE
33. Ir de BE a CP (460 m): entregar paquete 9.
Camino: BE -> BT -> CP
34. Ir de CP a AR (950 m): recoger paquete 20.
Camino: CP -> BT -> P -> CB -> AD -> AR
35. Ir de AR a BB (150 m): recoger paquete 16.
Camino: AR -> BB
36. Ir de BB a AJ (400 m): entregar paquete 29 y recoger paquetes 23 y 26.
Camino: BB -> AJ
37. Ir de AJ a AR (550 m): entregar paquete 8.
Camino: AJ -> BB -> AR
38. Ir de AR a AD (280 m): entregar paquetes 5 y 13.
Camino: AR -> AD
39. Ir de AD a AA (1300 m): entregar paquete 12.
Camino: AD -> BD -> CA -> Z -> AA
40. Ir de AA a BF (1300 m): entregar paquete 23.
Camino: AA -> Z -> D -> E -> X -> BF
41. Ir de BF a CR (2080 m): entregar paquete 20.
Camino: BF -> X -> B -> AP -> AT -> AQ -> BS -> CT -> CR
42. Ir de CR a AE (1230 m): entregar paquete 26.
Camino: CR -> CT -> BS -> CS -> AE
43. Ir de AE a AC (1290 m): entregar paquete 17.
Camino: AE -> L -> E -> X -> AC
44. Ir de AC a CD (130 m): entregar paquete 25.
Camino: AC -> CD
45. Ir de CD a BY (810 m): entregar paquete 16.
Camino: CD -> BA -> BG -> BY
Todos los paquetes fueron recogidos y entregados.
Recorrido total: 37.01 km


Salida mini:
Posicion inicial: A
Paquetes: 3 Ubicaciones: 7 Calles: 7 (1 de un solo sentido)
1. Ir de A a E (550 m): recoger paquete 2.
Camino: A -> B -> E
2. Ir de E a C (350 m): recoger paquete 1.
Camino: E -> B -> C
3. Ir de C a D (200 m): entregar paquete 2.
Camino: C -> D
4. Ir de D a G (520 m): entregar paquete 1 y recoger paquete 3.
Camino: D -> F -> G
5. Ir de G a A (820 m): entregar paquete 3.
Camino: G -> F -> E -> B -> A
Todos los paquetes fueron recogidos y entregados.
Recorrido total: 2.44 km



