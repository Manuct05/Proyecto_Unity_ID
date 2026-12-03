# REVELADO
# Autores: Lucas González Salcedo y Manuel Carvajal Tarifa
## Videojuego de terror, psicología y fotografía instantánea 
**Revelado** es un videojuego de terror en primera persona desarrollado en Unity 6, en el que el jugador debe explorar un edificio abandonado, encontrar objetos ocultos y escapar de las entidades que habitan en su interior.
La principal característica del juego es el uso de una cámara instantánea, que permite revelar temporalmente la posición de las entidades y ayuda al jugador a orientarse y sobrevivir en un entorno donde la visibilidad es limitada.

## Objetivo del juego
El objetivo principal es explorar el edificio, encontrar 10 piezas coleccionables repartidas por sus diferentes plantas y conseguir escapar a través de una de las dos puertas de salida.
Sin embargo, el jugador no estará solo ya que varias entidades se patrullan por el edificio y pueden convertirse en una amenaza durante la exploración. 
Si una entidad consigue atrapar al jugador, este perderá todas las piezas que haya recogido y tendrá que comenzar de nuevo, por tanto, será necesario combinar la exploración, el sigilo y el uso de la cámara para conseguir escapar.

## Instalación y ejecución
Para abrir y ejecutar el proyecto en un equipo local:

1. Clonar el repositorio:
``` git clone https://github.com/Manuct05/Proyecto_Unity_ID.git ```

2. Instalar y abrir Unity Hub.
3. Seleccionar la opción para añadir un proyecto existente.
4. Elegir la carpeta del repositorio clonado.
5. Abrir el proyecto con la versión Unity 6.
6. Abrir la escena principal SampleScene, situada en la carpeta Scenes.
7. Pulsar el botón Play para comenzar la partida.
   
## Controles

| Tecla/Acción | Función | 
| :---       | ---: |
| W    | Avanzar |
| A         | Desplazarse a la izquierda |
| S    | Retroceder |
| D        | Desplazarse a la derecha |
| Ratón        | Mover la cámara para mirar alrededor|
| Clic izquierdo        | Hacer una fotografía |
| E        | Abrir puertas |

<img width="1913" height="836" alt="image" src="https://github.com/user-attachments/assets/76b8d342-b537-4ccb-9bfd-970e1b6fcf58" />

## Características principales
- Cámara instantánea: permite revelar la posición de las entidades mediante fotografías y aturdirlas temporalmente.
- Inteligencia artificial: entidades con comportamientos de patrulla y persecución, que obligan al jugador a mantenerse alerta y evitarlas.
- Audio 3D: efectos de sonido que permiten escuchar y localizar amenazas incluso cuando no están a la vista.
- Ambientación de terror: iluminación tenue y sombras que permiten crear una atmósfera de tensión.
- Sistema de recolección: búsqueda de las piezas necesarias para desbloquear las puertas de salida y así poder escapar del edificio.
- Interfaz de usuario: menú principal, panel de instrucciones iniciales, contador de piezas y pantallas de victoria y derrota.

## Organización del proyecto
El código se ha estructurado mediante diferentes scripts, cada uno encargado de una funcionalidad específica. Algunos de los principales son:

- GestorPartida.cs: gestiona el estado de la partida, las piezas recogidas y el desbloqueo de la puerta de salida.
- ControlCamara.cs: controla el movimiento del jugador.
- CamaraInstantanea.cs: gestiona las fotografías, el flash y el aturdimiento de las entidades.
- IAEntidad.cs: implementa el comportamiento de las entidades.
- PiezaColeccionable.cs: controla la recogida de las piezas.
- PuertaSalida.cs: gestiona la interacción con las puertas y las condiciones para poder abrirlas.
- GestorUI.cs: controla las pantallas de victoria y derrota.

## Tecnologías utilizadas
| Tecnología | Uso | 
| :---       | ---: |
| Unity 6    | Motor de desarrollo del videojuego |
| C#         | Programación de las mecánicas y sistemas |
| NavMesh    | Navegación y desplazamiento de las entidades |
| GitHub     | Repositorio y colaboración entre los 2 autores |




