# 🎌 JapanQuest

Un videojuego educativo desarrollado en Unity para aprender los silabarios japoneses (Hiragana y Katakana) de forma interactiva y divertida.

## 📖 Descripción

JapanQuest es una herramienta de aprendizaje gamificada que ayuda a los estudiantes de japonés a memorizar y dominar:

- **Hiragana** (ひらがな) - Silabario básico japonés
- **Katakana** (カタカナ) - Silabario para palabras extranjeras
- **Dakuten** (゛) - Caracteres con marcas de sonoridad
- **Combinaciones especiales** - Caracteres mixtos y compuestos
- **Romanji** - Romanización para facilitar el aprendizaje

## 🎮 Características

- ✨ Sistema de generación automática de caracteres mediante ScriptableObjects
- 📚 Modo teoría con explicaciones paso a paso sobre los silabarios
- 🗂️ Organización de caracteres por categorías (básicos, dakuten, mixtos)
- 🎯 Interfaz interactiva para el estudio progresivo
- 🏗️ Arquitectura modular y escalable

## 🛠️ Tecnologías

- **Motor**: Unity
- **Lenguaje**: C# 9.0
- **.NET Framework**: 4.7.1
- **UI**: TextMeshPro
- **Control de versiones**: Git

## 📁 Estructura del Proyecto
```
Japanese Game/
├── Assets/
│   ├── Scripts/
│   │   ├── Characters.cs              # ScriptableObject base para caracteres
│   │   ├── CreateCharacters.cs        # Generador automático de assets
│   │   ├── Studiying.cs               # Sistema de teoría/aprendizaje
│   │   ├── ButtonTheory.cs            # Controlador de navegación
│   │   └── Characters/                # Assets generados dinámicamente
│   │       ├── Sillabaries/           # Hiragana y Katakana básicos (46 caracteres)
│   │       ├── Dakuten/               # Caracteres con marcas diacríticas
│   │       ├── Mixed/                 # Combinaciones especiales
│   │       └── Kanjis/                # (Preparado para futura expansión)
│   ├── Scenes/
│   ├── Prefabs/
│   └── UI/
├── ProjectSettings/
└── README.md
```


## 🎯 Componentes Principales

### Characters (ScriptableObject)
Define la estructura de cada carácter japonés:
- Representación en Katakana
- Representación en Hiragana
- Romanización (Romanji)
- Conteo de letras para lógica de juego

### CreateCharacters
Generador automático que crea assets de caracteres organizados por categorías. Se ejecuta automáticamente al detectar caracteres sin inicializar.

### Studiying
Sistema de teoría que presenta información educativa sobre los silabarios japoneses, con navegación secuencial entre textos explicativos.

## 🚀 Instalación

1. **Clona el repositorio:**

`git clone https://github.com/Wh1t3F0x-Dev/JapanQuest.git`

2. **Abre con Unity:**
   - Versión recomendada: Unity 2021 LTS o superior
   - Asegúrate de tener TextMeshPro instalado

3. **Ejecuta el juego:**
   - Abre la escena principal
   - Presiona Play para comenzar

## 🎓 Cómo Usar

1. Inicia el modo teoría para aprender sobre Hiragana y Katakana
2. Navega entre las explicaciones usando los botones
3. Los caracteres se generan automáticamente al iniciar
4. Estudia los diferentes silabarios organizados por categorías

## 🔮 Futuras Expansiones

- 🈴 Soporte para Kanjis
- 🎮 Modos de juego adicionales (quizzes, desafíos)
- 🏆 Sistema de progresión y logros
- 🔊 Pronunciación de audio

## 👨‍💻 Desarrollo

Desarrollado por **Julio Francisco Martin Molina**

## 📄 Licencia

Este proyecto es de código abierto. Siéntete libre de usarlo para aprender y mejorar.

---

🇯🇵 ¡Aprende japonés de forma divertida con JapanQuest! 🎮

*"Los silabarios son la base de la escritura japonesa"*