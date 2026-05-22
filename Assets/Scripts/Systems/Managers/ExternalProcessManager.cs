using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using Zenject;

public class ExternalProcessManager : IInitializable, IDisposable
{
    [Serializable]
    public class Settings
    {
        public string ExecutableName = "main.exe";
        public bool RunHidden = true;
    }

    private readonly Settings _settings;
    private Process _externalProcess;

    public ExternalProcessManager(Settings settings)
    {
        _settings = settings;
    }

    public void Initialize()
    {
        StartExternalProcess();
    }

    public void Dispose()
    {
        StopExternalProcess();
    }

    private void StartExternalProcess()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, _settings.ExecutableName);

        if (!File.Exists(filePath))
        {
            UnityEngine.Debug.LogError($"[ExternalProcessManager] Dosya bulunamadı: {filePath}");
            return;
        }

        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = filePath;

            if (_settings.RunHidden)
            {
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.CreateNoWindow = true;
                startInfo.UseShellExecute = false;
            }

            _externalProcess = Process.Start(startInfo);
            UnityEngine.Debug.Log($"[ExternalProcessManager] {_settings.ExecutableName} Zenject ile başlatıldı.");
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError($"[ExternalProcessManager] Başlatma hatası: {e.Message}");
        }
    }

    private void StopExternalProcess()
    {
        if (_externalProcess != null && !_externalProcess.HasExited)
        {
            try
            {
                _externalProcess.Kill();
                _externalProcess.WaitForExit();
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning($"[ExternalProcessManager] Kapatma hatası: {e.Message}");
            }
            finally
            {
                _externalProcess = null;
                UnityEngine.Debug.Log($"[ExternalProcessManager] {_settings.ExecutableName} kapatıldı.");
            }
        }
    }
}