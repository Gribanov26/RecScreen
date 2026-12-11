using System;
using System.Threading;
using NAudio;
using NAudio.CoreAudioApi;
using NAudio.Wave;

class AudioDiag
{
    static void Main()
    {
        try
        {
            var enumerator = new MMDeviceEnumerator();
            var def = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            Console.WriteLine("DEFAULT RENDER: id=" + def.ID);

            // СЃРїРёСЃРѕРє РІСЃРµС… render-СѓСЃС‚СЂРѕР№СЃС‚РІ
            var all = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);
            Console.WriteLine("active render devices: " + all.Count);
            for (int i = 0; i < all.Count; i++)
                Console.WriteLine("  [" + i + "] " + all[i].ID);

            // Р·Р°С…РІР°С‚ loopback Р±РµР· Р·РІСѓРєР°
            using (var cap = new WasapiLoopbackCapture())
            {
                long n = 0, b = 0;
                cap.DataAvailable += (s, e) => { n++; b += e.BytesRecorded; };
                cap.StartRecording();
                Thread.Sleep(1500);
                cap.StopRecording();
                Console.WriteLine("loopback silent: buffers=" + n + " bytes=" + b);
            }

            // РІРѕСЃРїСЂРѕРёР·РІРµРґРµРЅРёРµ С‚РѕРЅР° С‡РµСЂРµР· WasapiOut + loopback РѕРґРЅРѕРІСЂРµРјРµРЅРЅРѕ
            using (var reader = new AudioFileReader("tone.wav"))
            using (var outDev = new WasapiOut(AudioClientShareMode.Shared, 100))
            {
                outDev.Init(reader);
                using (var cap = new WasapiLoopbackCapture())
                {
                    long n = 0, b = 0;
                    cap.DataAvailable += (s, e) => { n++; b += e.BytesRecorded; };
                    cap.StartRecording();
                    outDev.Play();
                    Thread.Sleep(2500);
                    outDev.Stop();
                    cap.StopRecording();
                    Console.WriteLine("loopback with tone: buffers=" + n + " bytes=" + b);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex);
        }
    }
}
