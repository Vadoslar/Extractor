namespace ExtractorMaui.Services
{
    public class GlobalTimer : IDisposable
    {
        private CancellationTokenSource _cts;
        private PeriodicTimer _periodicTimer;
        private Task _timerTask;
        private bool _isRunning = false;
        private bool _isPaused = false;
        private TimeSpan _currentInterval;
        private string _nombre; // Para identificar cada timer

        public event EventHandler<DateTime> Tick;

        public bool IsRunning => _isRunning;
        public bool IsPaused => _isPaused;
        public string Nombre => _nombre;

        public GlobalTimer(string nombre = "Timer")
        {
            _nombre = nombre;
        }

        public void Start(TimeSpan interval)
        {
            if (_isRunning) return;

            _currentInterval = interval;
            _isRunning = true;
            _isPaused = false;
            _cts = new CancellationTokenSource();

            _timerTask = Task.Run(async () => await RunTimerAsync(interval, _cts.Token));
        }

        private async Task RunTimerAsync(TimeSpan interval, CancellationToken cancellationToken)
        {
            _periodicTimer = new PeriodicTimer(interval);

            try
            {
                while (await _periodicTimer.WaitForNextTickAsync(cancellationToken))
                {
                    // Si está en pausa, no disparar el evento
                    if (_isPaused) continue;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        Tick?.Invoke(this, DateTime.Now);
                    });
                }
            }
            catch (OperationCanceledException)
            {
                
            }
            finally
            {
                _periodicTimer?.Dispose();
                _periodicTimer = null;
            }
        }

        public void Pause()
        {
            if (!_isRunning || _isPaused) return;

            _isPaused = true;
            Console.WriteLine($"⏸️ Timer '{_nombre}' pausado");
        }

        public void Resume()
        {
            if (!_isRunning || !_isPaused) return;

            _isPaused = false;
            Console.WriteLine($"▶️ Timer '{_nombre}' reanudado");
        }

        public void Stop()
        {
            if (!_isRunning) return;

            _isRunning = false;
            _isPaused = false;
            _cts?.Cancel();

            Console.WriteLine($"⏹️ Timer '{_nombre}' detenido");
        }

        public void Dispose()
        {
            Stop();
            _cts?.Dispose();
            _timerTask?.Dispose();
        }
    }
}