using System;
using System.Threading;
using NAudio.Wave;

// Захват воспроизводимого звука (loopback) в WAV-файл.
// Аргументы: <wav-файл> [секунды-для-автоостановки]
// Остановка: строка из stdin, таймер или завершение процесса.
class RecAudioHelper
{
    static int Main(string[] argv)
    {
        string outPath = argv.Length > 0 ? argv[0] : "loopback.wav";
        int autoSec = 0;
        if (argv.Length > 1) int.TryParse(argv[1], out autoSec);
        try
        {
            using (var capture = new WasapiLoopbackCapture())
            using (var writer = new WaveFileWriter(outPath, capture.WaveFormat))
            {
                long buffers = 0;
                capture.DataAvailable += (s, e) =>
                {
                    writer.Write(e.Buffer, 0, e.BytesRecorded);
                    buffers++;
                };
                capture.StartRecording();
                Console.Out.WriteLine("READY");
                Console.Out.Flush();
                if (autoSec > 0)
                {
                    Thread.Sleep(autoSec * 1000);
                }
                else
                {
                    Console.ReadLine(); // ждём команду остановки
                }
                capture.StopRecording();
                Console.Error.WriteLine("done, buffers=" + buffers);
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("ERROR: " + ex.Message);
            return 2;
        }
    }
}