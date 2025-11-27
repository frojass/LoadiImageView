# LoadiImageView

**LoadiImageView** es un control personalizado para .NET MAUI que permite cargar y mostrar imágenes remotas con soporte avanzado de caché, indicador de progreso, reintentos automáticos y redimensionamiento de imágenes.

## 📋 Tabla de Contenidos

- [Características](#-características)
- [Instalación](#-instalación)
- [Propiedades](#-propiedades)
- [Modos de Caché](#-modos-de-caché)
- [Uso Básico](#-uso-básico)
- [Ejemplos Avanzados](#-ejemplos-avanzados)

---

## ✨ Características

- **Carga de imágenes remotas** desde URLs HTTP/HTTPS
- **Tres modos de caché**: Ninguno, Disco y Memoria
- **Indicador de progreso** personalizable durante la carga
- **Reintentos automáticos** con configuración de intentos y retrasos
- **Redimensionamiento automático** de imágenes para optimizar memoria
- **Imagen de error** personalizable cuando falla la carga
- **Aspectos configurables** para imagen principal y de error
- **Caché con expiración** configurable por tiempo
- **Optimización de rendimiento** con HttpClient compartido y caché concurrente

---

## 📦 Instalación

### Desde NuGet

```bash
dotnet add package Frojas.stre.LoadiImageView.Maui
```

### Uso en XAML

Agregue el namespace en su página XAML:

```xml
xmlns:loadi="clr-namespace:LoadiImageView;assembly=LoadiImageView"
```

---

## 🔧 Propiedades

### Propiedades Bindables

| Propiedad | Tipo | Valor por Defecto | Descripción |
|-----------|------|-------------------|-------------|
| `ImageUrl` | `string` | `null` | URL de la imagen a cargar |
| `ErrorImageSource` | `ImageSource` | `null` | Imagen a mostrar cuando falla la carga |
| `IndicatorColor` | `Color` | `Colors.Blue` | Color del indicador de progreso |
| `IndicatorSize` | `double` | `40.0` | Tamaño del indicador de progreso en píxeles |
| `CacheDuration` | `TimeSpan` | `10 minutos` | Duración de la caché antes de expirar |
| `RetryCount` | `int` | `3` | Número de reintentos al descargar |
| `RetryDelay` | `int` | `600` | Retraso entre reintentos en milisegundos |
| `ImageAspect` | `Aspect` | `AspectFill` | Aspecto de la imagen principal |
| `ErrorImageAspect` | `Aspect` | `AspectFit` | Aspecto de la imagen de error |
| `CacheMode` | `LoadiImageCacheMode` | `Disk` | Modo de caché a utilizar |
| `TargetWidth` | `int?` | `null` | Ancho objetivo para redimensionar (null = original) |
| `TargetHeight` | `int?` | `null` | Alto objetivo para redimensionar (null = original) |

### Propiedades de Solo Lectura

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `MainImageView` | `Image` | Referencia al control Image interno |

---

## 🗂️ Modos de Caché

El control soporta tres modos de caché definidos en el enum `LoadiImageCacheMode`:

### `None` - Sin Caché
- Las imágenes se descargan cada vez que se solicitan
- No se almacena ninguna información
- Útil para imágenes que cambian frecuentemente

### `Disk` - Caché en Disco (Predeterminado)
- Las imágenes se guardan en el directorio de caché de la aplicación
- Persiste entre sesiones de la aplicación
- Verifica la expiración basada en `CacheDuration`
- Ideal para la mayoría de casos de uso

### `Memory` - Caché en Memoria
- Las imágenes se almacenan en RAM usando un diccionario concurrente
- Más rápido que caché en disco
- Se pierde al cerrar la aplicación
- Útil para imágenes que se acceden frecuentemente en la misma sesión

---

## 🚀 Uso Básico

### Ejemplo 1: Uso Simple

```xml
<loadi:LoadiImageView 
    ImageUrl="https://example.com/image.jpg"
    HeightRequest="200"
    WidthRequest="200" />
```

### Ejemplo 2: Con Imagen de Error

```xml
<loadi:LoadiImageView 
    ImageUrl="https://example.com/image.jpg"
    ErrorImageSource="error_placeholder.png"
    HeightRequest="200"
    WidthRequest="200" />
```

### Ejemplo 3: Indicador Personalizado

```xml
<loadi:LoadiImageView 
    ImageUrl="https://example.com/image.jpg"
    IndicatorColor="Red"
    IndicatorSize="60"
    HeightRequest="200"
    WidthRequest="200" />
```

### Ejemplo 4: Configuración de Aspecto

```xml
<loadi:LoadiImageView 
    ImageUrl="https://example.com/image.jpg"
    ImageAspect="AspectFit"
    ErrorImageAspect="AspectFit"
    HeightRequest="200"
    WidthRequest="200" />
```

---

## 🎯 Ejemplos Avanzados

### Ejemplo 5: Caché en Memoria con Expiración Corta

```xml
<loadi:LoadiImageView 
    ImageUrl="https://api.example.com/dynamic-image.jpg"
    CacheMode="Memory"
    CacheDuration="00:05:00"
    HeightRequest="300"
    WidthRequest="300" />
```

**Descripción**: Ideal para imágenes dinámicas que cambian frecuentemente. La caché en memoria permite acceso rápido y la expiración de 5 minutos asegura que se actualicen periódicamente.

---

### Ejemplo 6: Sin Caché con Reintentos Agresivos

```xml
<loadi:LoadiImageView 
    ImageUrl="https://unreliable-server.com/image.jpg"
    CacheMode="None"
    RetryCount="5"
    RetryDelay="1000"
    ErrorImageSource="network_error.png"
    HeightRequest="200"
    WidthRequest="200" />
```

**Descripción**: Para servidores poco confiables, este ejemplo desactiva la caché y aumenta los reintentos con mayor retraso entre intentos.

---

### Ejemplo 7: Redimensionamiento Automático

```xml
<loadi:LoadiImageView 
    ImageUrl="https://example.com/high-res-image.jpg"
    TargetWidth="400"
    TargetHeight="400"
    ImageAspect="AspectFill"
    CacheMode="Disk"
    HeightRequest="400"
    WidthRequest="400" />
```

**Descripción**: Descarga una imagen de alta resolución pero la redimensiona automáticamente a 400x400 píxeles antes de almacenarla en caché, optimizando el uso de memoria y espacio en disco.

---

### Ejemplo 8: Lista de Imágenes con Binding

```xml
<CollectionView ItemsSource="{Binding Products}">
    <CollectionView.ItemTemplate>
        <DataTemplate>
            <Grid Padding="10">
                <loadi:LoadiImageView 
                    ImageUrl="{Binding ImageUrl}"
                    ErrorImageSource="product_placeholder.png"
                    IndicatorColor="{StaticResource Primary}"
                    CacheMode="Disk"
                    CacheDuration="01:00:00"
                    TargetWidth="300"
                    TargetHeight="300"
                    HeightRequest="150"
                    WidthRequest="150" />
            </Grid>
        </DataTemplate>
    </CollectionView.ItemTemplate>
</CollectionView>
```

**Descripción**: Uso en una lista de productos con binding. Cada imagen se redimensiona a 300x300, se almacena en disco por 1 hora y muestra un placeholder en caso de error.

---

### Ejemplo 9: Avatar de Usuario con Caché Persistente

```xml
<Frame CornerRadius="50" 
       HeightRequest="100" 
       WidthRequest="100" 
       Padding="0"
       IsClippedToBounds="True">
    <loadi:LoadiImageView 
        ImageUrl="{Binding User.AvatarUrl}"
        ErrorImageSource="default_avatar.png"
        ImageAspect="AspectFill"
        ErrorImageAspect="AspectFill"
        CacheMode="Disk"
        CacheDuration="7.00:00:00"
        TargetWidth="200"
        TargetHeight="200"
        IndicatorColor="Gray"
        IndicatorSize="30" />
</Frame>
```

**Descripción**: Avatar circular con caché de 7 días. El Frame con `CornerRadius` crea el efecto circular, mientras que el control maneja la carga optimizada.

---

### Ejemplo 10: Galería de Imágenes con Diferentes Modos

```xml
<VerticalStackLayout Spacing="20" Padding="20">
    
    <!-- Imagen destacada - Caché en disco largo plazo -->
    <loadi:LoadiImageView 
        ImageUrl="https://example.com/featured.jpg"
        CacheMode="Disk"
        CacheDuration="30.00:00:00"
        TargetWidth="800"
        TargetHeight="600"
        ImageAspect="AspectFill"
        HeightRequest="300" />
    
    <!-- Miniaturas - Caché en memoria para acceso rápido -->
    <ScrollView Orientation="Horizontal">
        <HorizontalStackLayout Spacing="10">
            <loadi:LoadiImageView 
                ImageUrl="https://example.com/thumb1.jpg"
                CacheMode="Memory"
                CacheDuration="00:30:00"
                TargetWidth="150"
                TargetHeight="150"
                HeightRequest="100"
                WidthRequest="100" />
            
            <loadi:LoadiImageView 
                ImageUrl="https://example.com/thumb2.jpg"
                CacheMode="Memory"
                CacheDuration="00:30:00"
                TargetWidth="150"
                TargetHeight="150"
                HeightRequest="100"
                WidthRequest="100" />
            
            <loadi:LoadiImageView 
                ImageUrl="https://example.com/thumb3.jpg"
                CacheMode="Memory"
                CacheDuration="00:30:00"
                TargetWidth="150"
                TargetHeight="150"
                HeightRequest="100"
                WidthRequest="100" />
        </HorizontalStackLayout>
    </ScrollView>
    
</VerticalStackLayout>
```

**Descripción**: Galería con imagen destacada usando caché en disco de larga duración (30 días) y miniaturas con caché en memoria (30 minutos) para navegación rápida.

---

### Ejemplo 11: Uso Programático en C#

```csharp
using LoadiImageView;

public class MyPage : ContentPage
{
    public MyPage()
    {
        var imageView = new LoadiImageView
        {
            ImageUrl = "https://example.com/image.jpg",
            ErrorImageSource = ImageSource.FromFile("error.png"),
            IndicatorColor = Colors.Purple,
            IndicatorSize = 50,
            CacheMode = LoadiImageCacheMode.Disk,
            CacheDuration = TimeSpan.FromHours(2),
            RetryCount = 4,
            RetryDelay = 800,
            ImageAspect = Aspect.AspectFit,
            TargetWidth = 500,
            TargetHeight = 500,
            HeightRequest = 300,
            WidthRequest = 300
        };
        
        Content = imageView;
    }
}
```

**Descripción**: Creación y configuración completa del control desde código C#, útil para escenarios dinámicos donde la configuración se determina en tiempo de ejecución.

---

### Ejemplo 12: Acceso a la Imagen Interna

```csharp
var loadiImage = new LoadiImageView
{
    ImageUrl = "https://example.com/image.jpg"
};

// Acceder al control Image interno para operaciones avanzadas
Image internalImage = loadiImage.MainImageView;

// Agregar gestos personalizados
var tapGesture = new TapGestureRecognizer();
tapGesture.Tapped += (s, e) => 
{
    // Manejar tap en la imagen
    DisplayAlert("Info", "Imagen tocada", "OK");
};
internalImage.GestureRecognizers.Add(tapGesture);
```

**Descripción**: Demuestra cómo acceder al control `Image` interno mediante la propiedad `MainImageView` para agregar gestos personalizados u otras operaciones avanzadas.

---

## 📝 Notas Técnicas

### Optimizaciones Implementadas

1. **HttpClient Compartido**: Se utiliza una instancia estática de `HttpClient` para todas las descargas, mejorando el rendimiento y reduciendo el uso de recursos.

2. **Caché Concurrente**: El caché en memoria utiliza `ConcurrentDictionary` para acceso thread-safe sin bloqueos.

3. **Redimensionamiento Inteligente**: Las imágenes se redimensionan antes de almacenarse en caché, reduciendo el espacio utilizado.

4. **Validación de Expiración**: Tanto el caché en disco como en memoria validan la expiración antes de servir imágenes.

### Ubicación de Caché en Disco

Las imágenes en caché se almacenan en:
```
FileSystem.Current.CacheDirectory/LoadiImageCache/
```

Los nombres de archivo se generan usando Base64 de la URL para evitar conflictos.

### Consideraciones de Rendimiento

- **TargetWidth/TargetHeight**: Siempre configure estos valores para imágenes grandes para optimizar memoria
- **CacheMode**: Use `Memory` para imágenes accedidas frecuentemente en la misma sesión
- **CacheDuration**: Ajuste según la frecuencia de actualización de sus imágenes
- **RetryCount/RetryDelay**: Balance entre confiabilidad y tiempo de espera del usuario

---

## 🤝 Contribuciones

Este control fue desarrollado por **Frank Rojas** como parte del paquete `Frojas.stre.LoadiImageView.Maui`.

---

## 📄 Licencia

Consulte el archivo de licencia del paquete NuGet para más información.

---

## 🔗 Plataformas Soportadas

- ✅ Android (API 21+)
- ✅ iOS (15.0+)
- ✅ macOS Catalyst (15.0+)
- ✅ Windows (10.0.17763.0+)

---

## 📞 Soporte

Para reportar problemas o solicitar características, consulte el repositorio del proyecto en NuGet.
