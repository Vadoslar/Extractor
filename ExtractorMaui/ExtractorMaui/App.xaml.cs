using CommunityToolkit.Mvvm.Messaging;
using ExtractorMaui.Functions.Data;
using ExtractorMaui.Functions.Execute;
using ExtractorMaui.Messages;
using ExtractorMaui.Models.List;
using ExtractorMaui.Services;
using SkiaSharp.Views.Maui.Controls;
using System.Text.Json;

namespace ExtractorMaui
{
    public partial class App : Application
    {
        string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;

        private readonly IServiceProvider _serviceProvider;
        private readonly GlobalTimer _timerVbs;
        private readonly GlobalTimer _timerMove;
        private readonly GlobalTimer _timerEmails;
        private readonly GlobalTimer _timerCheck;
        private readonly GlobalTimer _timerDelete;
        private readonly GlobalTimer _timerSmartsheet;

        private PrepareVbs _prepare = new();
        private Sender _send = new();
        private FindTask _find = new();
        private CheckListFunc _check = new();
        private CopyFiles _copy = new();
        private ClearDirectory _clear = new();
        private LogsFunctions _log = new();
        private SmartsheetFunctions _smartsheet = new();

        private readonly TimersStatusService _timersStatus;

        public DateTime LastExecutionPrepare = DateTime.Now;

        private int _vbsCount = 60;
        private int _moveCount = 60;
        private int _emailsCount = 60;
        private int _checkCount = 30;
        private int _deleteCount = 30;
        private int _smartsheetCount = 30;

        private bool _isRunningVbs = false;
        private bool _isRunningMove = false;
        private bool _isRunningEmail = false;
        private bool _isRunningCheck = false;
        private bool _isRunningDelete = false;
        private bool _isRunningSmart = false;

        private bool _isAnimating;
        private DateTime _animationStartTime;
        private SkiaSharp.Skottie.Animation? _transitionAnimation;
        private Grid? _animationOverlay;
        private SKCanvasView? _lottieView;
        private IDispatcherTimer? _renderTimer;

        public App(IServiceProvider serviceProvider, TimersStatusService timersStatus, TimerControlService timerControl)
        {
            InitializeComponent();
            _check.updateJsonCheck();
            ExecutePrepare();

            _serviceProvider = serviceProvider;
            _timersStatus = timersStatus;

            _timerVbs = new GlobalTimer("TimerVBS");
            _timerMove = new GlobalTimer("TimerMove");
            _timerEmails = new GlobalTimer("TimerEmails");
            _timerCheck = new GlobalTimer("TimerCheck");
            _timerDelete = new GlobalTimer("TimerDelete");
            _timerSmartsheet = new GlobalTimer("TimerSmartsheet");

            timerControl.TimerVbs = _timerVbs;
            timerControl.TimerMove = _timerMove;
            timerControl.TimerEmails = _timerEmails;
            timerControl.TimerCheck = _timerCheck;
            timerControl.TimerDelete = _timerDelete;
            timerControl.TimerSmartsheet = _timerSmartsheet;

            _timerVbs.Tick += OnTickVbs;
            _timerMove.Tick += OnTickMove;
            _timerEmails.Tick += OnTickEmails;
            _timerCheck.Tick += OnTickCheck;
            _timerDelete.Tick += OnTickDelete;
            _timerSmartsheet.Tick += OnTickSmartsheet;

            _timerVbs.Start(TimeSpan.FromSeconds(1));
            _timerMove.Start(TimeSpan.FromSeconds(1));
            _timerEmails.Start(TimeSpan.FromSeconds(1));
            _timerCheck.Start(TimeSpan.FromSeconds(1));
            _timerDelete.Start(TimeSpan.FromSeconds(1));
            _timerSmartsheet.Start(TimeSpan.FromSeconds(1));

            _timersStatus.VbsSeconds = _vbsCount;
            _timersStatus.MoveSeconds = _moveCount;
            _timersStatus.EmailsSeconds = _emailsCount;
            _timersStatus.CheckSeconds = _checkCount;
            _timersStatus.DeleteSeconds = _deleteCount;
            _timersStatus.SmartsheetSeconds = _smartsheetCount;
        }
        private async void OnTickVbs(object sender, DateTime currentTime)
        {
            _vbsCount--;
            if (_vbsCount < 0) _vbsCount = 60;
            _timersStatus.VbsSeconds = _vbsCount;
            if (_vbsCount == 0 && !_isRunningVbs)
            {
                _isRunningVbs = true;
                _timerVbs.Pause();
                try
                {
                    await Task.Run(() =>
                    {
                        try
                        {
                            string FilePath = Path.Combine(currentDirectory, "Resources", "Json", "vbsFiles.json");
                            var props = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                            string jsonString = File.ReadAllText(FilePath);
                            VbsFiles vbsData = JsonSerializer.Deserialize<VbsFiles>(jsonString, props);
                            _find.FindTaskManual(vbsData, null, "Timer");
                        }
                        catch (Exception ex) { _log.SaveJson("Fallo al ejecutar VBS" + ex.Message, "VBS", "ERROR"); }
                    });
                }
                finally
                {
                    _isRunningVbs = false;
                    _timerVbs.Resume();
                }


            }
        }
        private async void OnTickMove(object sender, DateTime currentTime)
        {
            _moveCount--;
            if (_moveCount < 0) _moveCount = 60;
            _timersStatus.MoveSeconds = _moveCount;
            if (_moveCount == 0 && !_isRunningMove)
            {
                _isRunningMove = true;
                _timerMove.Pause();
                try
                {
                    await Task.Run(() =>
                    {
                        try
                        {
                            _check.updateJsonCheck();
                            _copy.CopyFileAutomate("Timer");
                        }
                        catch (Exception ex) { _log.SaveJson("Fallo al mover archivos :" + ex.Message, "MOVE", "ERROR"); }
                    });
                }
                finally
                {
                    _isRunningMove = false;
                    _timerMove.Resume();
                }
            }
        }
        private async void OnTickEmails(object sender, DateTime currentTime)
        {
            _emailsCount--;
            if (_emailsCount < 0) _emailsCount = 60;
            _timersStatus.EmailsSeconds = _emailsCount;
            if (_emailsCount == 0 && !_isRunningEmail)
            {
                _isRunningEmail = true;
                _timerEmails.Pause();
                try
                {
                    await Task.Run(() =>
                    {
                        _send.VerifyMailAutomate();
                    });
                }
                finally
                {
                    _isRunningEmail = false;
                    _timerEmails.Resume();
                }
            }
        }
        private async void OnTickCheck(object sender, DateTime currentTime)
        {
            _checkCount--;
            if (_checkCount < 0) _checkCount = 30;
            _timersStatus.CheckSeconds = _checkCount;
            if (_checkCount == 0 && !_isRunningCheck)
            {
                _isRunningCheck = true;
                _timerCheck.Pause();
                try
                {
                    await Task.Run(() =>
                    {
                        DateTime now = DateTime.Now;
                        if (now.Hour == 6 && now.Minute == 0 && LastExecutionPrepare.Date != now.Date)
                        {
                            ExecutePrepare();
                            LastExecutionPrepare = now;
                        }
                    });
                }
                finally
                {
                    _isRunningCheck = false;
                    _timerCheck.Resume();
                }                
            }
        }
        private async void OnTickDelete(object sender, DateTime currentTime)
        {
            _deleteCount--;
            if (_deleteCount < 0) _deleteCount = 30;
            _timersStatus.DeleteSeconds = _deleteCount;
            if (_deleteCount == 0 && !_isRunningDelete)
            {
                _isRunningDelete = true;
                _timerDelete.Pause();
                try
                {
                    await Task.Run(() =>
                    {
                        DateTime now = DateTime.Now;
                        if (now.Hour == 6 && now.Minute == 0)
                        {
                            _clear.ClearXDirectory("C:\\CXC");
                        }
                    });
                }
                finally
                {
                    _isRunningDelete = false;
                    _timerDelete.Resume();
                }
            }
        }
        private async void OnTickSmartsheet(object sender, DateTime currentTime)
        {
            _smartsheetCount--;
            if (_smartsheetCount < 0) _smartsheetCount = 30;
            _timersStatus.SmartsheetSeconds = _smartsheetCount;
            if (_smartsheetCount == 0 && !_isRunningSmart)
            {
                _isRunningSmart = true;
                _timerSmartsheet.Pause();
                try
                {
                    await Task.Run(() =>
                    {
                        //DateTime now = DateTime.Now;
                        //if (now.Hour == 16 && now.Minute == 0 && now.DayOfWeek == DayOfWeek.Monday)
                        //{
                            _smartsheet.SmartsheetIDS();
                        //}
                     });
                }
                finally
                {
                    _isRunningSmart = false;
                    _timerSmartsheet.Resume();
                }                
            }
        }
        private async void ExecutePrepare()
        {
            await Task.Run(() =>
            {
                try
                {
                    //Cartera Mensual Adla
                    _prepare.PrepareBase("sap_cxccarterames_adla.vbs", "vbsFiles.json", 1);
                    _prepare.PrepareBase("sap_cxccarterames_adla_", "moveFiles.json", 1);
                    //Cartera Mensual Givsa
                    _prepare.PrepareBase("sap_cxccarterames_givsa.vbs", "vbsFiles.json", 1);
                    _prepare.PrepareBase("sap_cxccarterames_givsa_", "moveFiles.json", 1);
                    //FBL5N 
                    _prepare.PrepareBase("FBL5N.vbs", "vbsFiles.json", 3);
                    _prepare.PrepareBase("FBL5N", "sendFiles.json", 3);

                    WeakReferenceMessenger.Default.Send(new VbsDataChangedMessage());
                    WeakReferenceMessenger.Default.Send(new MoveDataChangedMessage());
                    WeakReferenceMessenger.Default.Send(new SendDataChangedMessage());
                    WeakReferenceMessenger.Default.Send(new LogDataChangedMessage());

                    { _log.SaveJson("Ejecucion exitosa al actualizar dias", "CHECK", "SUCCESS"); }
                }
                catch { _log.SaveJson("Fallo al actualizar los dias", "CHECK", "ERROR"); }
            });
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var shell = _serviceProvider.GetRequiredService<AppShell>();
            return new Window(shell);
        }
    }
}