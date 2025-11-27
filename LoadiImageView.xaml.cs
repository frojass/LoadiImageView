using Microsoft.Maui.Controls;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;
using System.Collections.Concurrent;

namespace LoadiImageView
{
    /// <summary>
    /// Modos de caché soportados por LoadiImageView.
    /// </summary>
    public enum LoadiImageCacheMode
    {
        /// <summary>Sin caché.</summary>
        None,
        /// <summary>Caché en disco.</summary>
        Disk,
        /// <summary>Caché en memoria.</summary>
        Memory
    }

    /// <summary>
    /// Control personalizado para mostrar imágenes remotas con soporte de caché, indicador de progreso y redimensionamiento.
    /// </summary>
    public partial class LoadiImageView : ContentView
    {
        private static readonly HttpClient _httpClient = new();
        private static readonly string CacheDir = Path.Combine(FileSystem.Current.CacheDirectory, "LoadiImageCache");
        private static readonly ConcurrentDictionary<string, (byte[] bytes, DateTime expires)> _memoryCache = new();

        /// <summary>
        /// URL de la imagen a mostrar.
        /// </summary>
        public static readonly BindableProperty ImageUrlProperty = BindableProperty.Create(
            nameof(ImageUrl), typeof(string), typeof(LoadiImageView), default(string), propertyChanged: OnImageUrlChanged);

        /// <summary>
        /// Imagen a mostrar en caso de error.
        /// </summary>
        public static readonly BindableProperty ErrorImageSourceProperty = BindableProperty.Create(
            nameof(ErrorImageSource), typeof(ImageSource), typeof(LoadiImageView), default(ImageSource), propertyChanged: OnErrorImageSourceChanged);

        /// <summary>
        /// Color del indicador de progreso.
        /// </summary>
        public static readonly BindableProperty IndicatorColorProperty = BindableProperty.Create(
            nameof(IndicatorColor), typeof(Color), typeof(LoadiImageView), Colors.Blue, propertyChanged: OnIndicatorColorChanged);

        /// <summary>
        /// Tamaño del indicador de progreso.
        /// </summary>
        public static readonly BindableProperty IndicatorSizeProperty = BindableProperty.Create(
            nameof(IndicatorSize), typeof(double), typeof(LoadiImageView), 40.0, propertyChanged: OnIndicatorSizeChanged);

        /// <summary>
        /// Duración de la caché.
        /// </summary>
        public static readonly BindableProperty CacheDurationProperty = BindableProperty.Create(
            nameof(CacheDuration), typeof(TimeSpan), typeof(LoadiImageView), TimeSpan.FromMinutes(10));

        /// <summary>
        /// Número de reintentos al descargar la imagen.
        /// </summary>
        public static readonly BindableProperty RetryCountProperty = BindableProperty.Create(
            nameof(RetryCount), typeof(int), typeof(LoadiImageView), 3);

        /// <summary>
        /// Retardo entre reintentos (milisegundos).
        /// </summary>
        public static readonly BindableProperty RetryDelayProperty = BindableProperty.Create(
            nameof(RetryDelay), typeof(int), typeof(LoadiImageView), 600); // milliseconds

        /// <summary>
        /// Aspecto de la imagen principal.
        /// </summary>
        public static readonly BindableProperty ImageAspectProperty = BindableProperty.Create(
            nameof(ImageAspect), typeof(Aspect), typeof(LoadiImageView), Aspect.AspectFill, propertyChanged: OnImageAspectChanged);

        /// <summary>
        /// Aspecto de la imagen de error.
        /// </summary>
        public static readonly BindableProperty ErrorImageAspectProperty = BindableProperty.Create(
            nameof(ErrorImageAspect), typeof(Aspect), typeof(LoadiImageView), Aspect.AspectFit, propertyChanged: OnErrorImageAspectChanged);

        /// <summary>
        /// Modo de caché utilizado.
        /// </summary>
        public static readonly BindableProperty CacheModeProperty = BindableProperty.Create(
            nameof(CacheMode), typeof(LoadiImageCacheMode), typeof(LoadiImageView), LoadiImageCacheMode.Disk);

        /// <summary>
        /// Ancho objetivo para redimensionar la imagen descargada. Si es null, se usa el ancho original.
        /// </summary>
        public static readonly BindableProperty TargetWidthProperty = BindableProperty.Create(
            nameof(TargetWidth), typeof(int?), typeof(LoadiImageView), null);
        /// <summary>
        /// Alto objetivo para redimensionar la imagen descargada. Si es null, se usa el alto original.
        /// </summary>
        public static readonly BindableProperty TargetHeightProperty = BindableProperty.Create(
            nameof(TargetHeight), typeof(int?), typeof(LoadiImageView), null);

        /// <summary>
        /// Imagen principal utilizada por el control. Solo lectura.
        /// </summary>
        public Image MainImageView => MainImage;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="LoadiImageView"/>.
        /// </summary>
        public LoadiImageView()
        {
            InitializeComponent();
            ProgressIndicator.Color = IndicatorColor;
            ProgressIndicator.WidthRequest = IndicatorSize;
            ProgressIndicator.HeightRequest = IndicatorSize;
            MainImage.Aspect = ImageAspect;
            if (!Directory.Exists(CacheDir))
                Directory.CreateDirectory(CacheDir);
            MainImage.Source = ErrorImageSource;
            MainImage.Aspect = ErrorImageAspect;
            ProgressIndicator.IsVisible = false;
            ProgressIndicator.IsRunning = false;
        }

        /// <summary>
        /// Evento de cambio de URL de imagen. Inicia la carga de la nueva imagen.
        /// </summary>
        private static void OnImageUrlChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (LoadiImageView)bindable;
            control.LoadImageAsync((string)newValue);
        }

        /// <summary>
        /// Evento de cambio de imagen de error.
        /// </summary>
        private static void OnErrorImageSourceChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (LoadiImageView)bindable;
            if (control.MainImage.Source == oldValue)
                control.MainImage.Source = (ImageSource)newValue;
        }

        /// <summary>
        /// Evento de cambio de color del indicador.
        /// </summary>
        private static void OnIndicatorColorChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (LoadiImageView)bindable;
            control.ProgressIndicator.Color = (Color)newValue;
        }

        /// <summary>
        /// Evento de cambio de tamaño del indicador.
        /// </summary>
        private static void OnIndicatorSizeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (LoadiImageView)bindable;
            var size = (double)newValue;
            control.ProgressIndicator.WidthRequest = size;
            control.ProgressIndicator.HeightRequest = size;
        }

        /// <summary>
        /// Evento de cambio de aspecto de la imagen principal.
        /// </summary>
        private static void OnImageAspectChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (LoadiImageView)bindable;
            control.MainImage.Aspect = (Aspect)newValue;
        }

        /// <summary>
        /// Evento de cambio de aspecto de la imagen de error.
        /// </summary>
        private static void OnErrorImageAspectChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (LoadiImageView)bindable;
            if (control.MainImage.Source == control.ErrorImageSource)
                control.MainImage.Aspect = (Aspect)newValue;
        }

        /// <summary>
        /// Redimensiona la imagen descargada si TargetWidth o TargetHeight están definidos.
        /// </summary>
        /// <param name="originalBytes">Bytes originales de la imagen.</param>
        /// <returns>Bytes de la imagen redimensionada o los originales si no se requiere cambio.</returns>
        private Task<byte[]?> ResizeImageIfNeeded(byte[] originalBytes)
        {
            if (TargetWidth is null && TargetHeight is null)
                return Task.FromResult<byte[]?>(originalBytes);
            try
            {
                using var stream = new MemoryStream(originalBytes);
                using var image = Microsoft.Maui.Graphics.Platform.PlatformImage.FromStream(stream);
                int width = TargetWidth ?? (int)image.Width;
                int height = TargetHeight ?? (int)image.Height;
                using var resized = image.Resize(width, height, ResizeMode.Fit);
                using var ms = new MemoryStream();
                resized.Save(ms, ImageFormat.Png);
                return Task.FromResult<byte[]?>(ms.ToArray());
            }
            catch
            {
                return Task.FromResult<byte[]?>(originalBytes);
            }
        }

        /// <summary>
        /// Carga la imagen desde la URL, aplicando caché y redimensionamiento según configuración.
        /// </summary>
        /// <param name="url">URL de la imagen.</param>
        private async void LoadImageAsync(string url)
        {
            MainImage.Source = ErrorImageSource;
            MainImage.Aspect = ErrorImageAspect;
            ProgressIndicator.IsVisible = true;
            ProgressIndicator.IsRunning = true;
            if (string.IsNullOrWhiteSpace(url))
            {
                ProgressIndicator.IsVisible = false;
                ProgressIndicator.IsRunning = false;
                return;
            }
            try
            {
                if (CacheMode == LoadiImageCacheMode.Disk)
                {
                    var cachePath = GetCachePath(url);
                    if (File.Exists(cachePath))
                    {
                        var info = new FileInfo(cachePath);
                        if (info.LastWriteTimeUtc.Add(CacheDuration) > DateTime.UtcNow)
                        {
                            MainImage.Source = ImageSource.FromFile(cachePath);
                            var fileBytes = await File.ReadAllBytesAsync(cachePath);
                            var resizedBytes = await ResizeImageIfNeeded(fileBytes);
                            MainImage.Source = ImageSource.FromStream(() => new MemoryStream(resizedBytes));
                            MainImage.Aspect = ImageAspect;
                            ProgressIndicator.IsVisible = false;
                            ProgressIndicator.IsRunning = false;
                            return;
                        }
                        else
                        {
                            File.Delete(cachePath);
                        }
                    }
                    var downloadedBytes = await DownloadImageWithRetryAsync(url, RetryCount, RetryDelay);
                    if (downloadedBytes != null)
                    {
                        var resizedBytes = await ResizeImageIfNeeded(downloadedBytes);
                        File.WriteAllBytes(cachePath, resizedBytes);
                        MainImage.Source = ImageSource.FromStream(() => new MemoryStream(resizedBytes));
                        MainImage.Aspect = ImageAspect;
                    }
                    else
                    {
                        MainImage.Source = ErrorImageSource;
                        MainImage.Aspect = ErrorImageAspect;
                    }
                }
                else if (CacheMode == LoadiImageCacheMode.Memory)
                {
                    if (_memoryCache.TryGetValue(url, out var cached) && cached.expires > DateTime.UtcNow)
                    {
                        var resizedBytes = await ResizeImageIfNeeded(cached.bytes);
                        MainImage.Source = ImageSource.FromStream(() => new MemoryStream(resizedBytes));
                        MainImage.Aspect = ImageAspect;
                        ProgressIndicator.IsVisible = false;
                        ProgressIndicator.IsRunning = false;
                        return;
                    }
                    var downloadedBytes = await DownloadImageWithRetryAsync(url, RetryCount, RetryDelay);
                    if (downloadedBytes != null)
                    {
                        var resizedBytes = await ResizeImageIfNeeded(downloadedBytes);
                        MainImage.Source = ImageSource.FromStream(() => new MemoryStream(resizedBytes));
                        MainImage.Aspect = ImageAspect;
                        _memoryCache[url] = (resizedBytes, DateTime.UtcNow.Add(CacheDuration));
                    }
                    else
                    {
                        MainImage.Source = ErrorImageSource;
                        MainImage.Aspect = ErrorImageAspect;
                    }
                }
                else // None
                {
                    var downloadedBytes = await DownloadImageWithRetryAsync(url, RetryCount, RetryDelay);
                    if (downloadedBytes != null)
                    {
                        var resizedBytes = await ResizeImageIfNeeded(downloadedBytes);
                        MainImage.Source = ImageSource.FromStream(() => new MemoryStream(resizedBytes));
                        MainImage.Aspect = ImageAspect;
                    }
                    else
                    {
                        MainImage.Source = ErrorImageSource;
                        MainImage.Aspect = ErrorImageAspect;
                    }
                }
            }
            catch
            {
                MainImage.Source = ErrorImageSource;
                MainImage.Aspect = ErrorImageAspect;
            }
            finally
            {
                ProgressIndicator.IsVisible = false;
                ProgressIndicator.IsRunning = false;
            }
        }

        /// <summary>
        /// Descarga la imagen con reintentos configurables.
        /// </summary>
        /// <param name="url">URL de la imagen.</param>
        /// <param name="retryCount">Número de reintentos.</param>
        /// <param name="retryDelay">Retardo entre reintentos (ms).</param>
        /// <returns>Bytes de la imagen o null si falla.</returns>
        private async Task<byte[]?> DownloadImageWithRetryAsync(string url, int retryCount, int retryDelay)
        {
            for (int attempt = 0; attempt < retryCount; attempt++)
            {
                var bytes = await DownloadImageAsync(url);
                if (bytes != null)
                    return bytes;
                await Task.Delay(retryDelay);
            }
            return null;
        }

        /// <summary>
        /// Descarga la imagen desde la URL especificada.
        /// </summary>
        /// <param name="url">URL de la imagen.</param>
        /// <returns>Bytes de la imagen o null si falla.</returns>
        private async Task<byte[]?> DownloadImageAsync(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return null;
                var bytes = await response.Content.ReadAsByteArrayAsync();
                return bytes;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Obtiene la ruta de caché para una URL dada.
        /// </summary>
        /// <param name="url">URL de la imagen.</param>
        /// <returns>Ruta de archivo de caché.</returns>
        private string GetCachePath(string url)
        {
            var fileName = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(url)).Replace("/", "_");
            return Path.Combine(CacheDir, fileName + ".img");
        }

        // Propiedades públicas para acceso a los valores bindables
        public string ImageUrl
        {
            get => (string)GetValue(ImageUrlProperty);
            set => SetValue(ImageUrlProperty, value);
        }
        public ImageSource ErrorImageSource
        {
            get => (ImageSource)GetValue(ErrorImageSourceProperty);
            set => SetValue(ErrorImageSourceProperty, value);
        }
        public Color IndicatorColor
        {
            get => (Color)GetValue(IndicatorColorProperty);
            set => SetValue(IndicatorColorProperty, value);
        }
        public double IndicatorSize
        {
            get => (double)GetValue(IndicatorSizeProperty);
            set => SetValue(ImageUrlProperty, value);
        }
        public TimeSpan CacheDuration
        {
            get => (TimeSpan)GetValue(CacheDurationProperty);
            set => SetValue(CacheDurationProperty, value);
        }
        public int RetryCount
        {
            get => (int)GetValue(RetryCountProperty);
            set => SetValue(RetryCountProperty, value);
        }
        public int RetryDelay
        {
            get => (int)GetValue(RetryDelayProperty);
            set => SetValue(RetryDelayProperty, value);
        }
        public Aspect ImageAspect
        {
            get => (Aspect)GetValue(ImageAspectProperty);
            set => SetValue(ImageAspectProperty, value);
        }
        public Aspect ErrorImageAspect
        {
            get => (Aspect)GetValue(ErrorImageAspectProperty);
            set => SetValue(ErrorImageAspectProperty, value);
        }
        public LoadiImageCacheMode CacheMode
        {
            get => (LoadiImageCacheMode)GetValue(CacheModeProperty);
            set => SetValue(CacheModeProperty, value);
        }
        public int? TargetWidth
        {
            get => (int?)GetValue(TargetWidthProperty);
            set => SetValue(TargetWidthProperty, value);
        }
        public int? TargetHeight
        {
            get => (int?)GetValue(TargetHeightProperty);
            set => SetValue(TargetHeightProperty, value);
        }
    }
}
