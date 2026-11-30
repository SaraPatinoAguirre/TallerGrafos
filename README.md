# TallerGrafos
Como ejecutar el programa:

Explicación:
¿Por qué no se prueban todas las combinaciones?
Con 30 paquetes existen 60 paradas en total (30 recogidas y 30 entregas). Evaluar todas las rutas posibles, para determinar cual es la mejor ruta es computacionalmente inviable en un tiempo razonable, tomaría demasiado tiempo encontrar la mejor ruta, y si habláramos por ejemplo de sistemas que tuvieran que funcionar en tiempo real como Uber o Indrive, tener que evaluar todas las posibles rutas en caso de un accidente de trafico o un cierre vial, no sería eficiente. La mejor soución en este tipo de casos es comenzar a determinar que es lo más importante o primordial y desde allí tomar decisiones, dado que nos permitirá dar prioridad por ejemplo si este repartidor tuviera un tiempo limite para hacer las entregas o recoger los paquetes.
Teniendo esto como punto de partida en el ejercicio se hace uso de Dijkstra para hacer el calculo de los caminos mínimos hacia un objetivo puntual, el mapa se modela como un grafo dirigido con lista de adyacencia (Graph<string>), agregando dos aristas opuestas para calles TwoWay y una sola arista para calles OneWay. Mediante el algoritmo de Dijkstra con cola de prioridad (ShortestPaths), se calculan las distancias mínimas en metros y los predecesores entre la posición inicial y los puntos de recogida/entrega, respetando el sentido de las calles.

Heurística para el orden de las paradas
Se realiza una construcción inicial orientada a puntos lejanos, seleccionando únicamente paradas válidas (recogidas pendientes o entregas de paquetes ya recogidos), priorizando visitar primero las tareas más alejadas del punto de partida para evitar dejar paradas aisladas en los extremos al final del recorrido, lo que permite tener mucho más control hacia las ultimas tareas pendientes de realizar y que le permitan al repartidor regresar eficientemente a su punto de inicio una vez termina sus labores. 
Sobre la ruta inicial válida, se extrae cada paquete (su recogida y su entrega) y se prueban todas las posiciones válidas donde la recogida ocurra antes que la entrega. Si la nueva ruta es válida y reduce la distancia total, se acepta el cambio. Este proceso se repite usando varias semillas fijas de Random para explorar distintos órdenes de evaluación.
Se comprueba con IsValid que todos los paquetes se recojan y entreguen exactamente una vez en el orden correcto y que la suma de tramos coincida con el total reportado.

Salida completa del programa:



