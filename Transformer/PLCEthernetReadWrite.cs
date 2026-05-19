using System;
using System.IO;
using System.Linq;

public class PLCEthernetReadWrite : IDisposable
{
    // Assuming ModComTCP namespace exists and is referenced
    public ModComTCP.ModComTCP modcom = new ModComTCP.ModComTCP();
    public string IPAddress { get; set; }
    public string Port { get; set; } = "502";

    public PLCEthernetReadWrite(string ipAddress)
    {
        Initialize(ipAddress, "502");
    }

    public PLCEthernetReadWrite(string ipAddress, string port)
    {
        Initialize(ipAddress, port);
    }

    private void Initialize(string ip, string port)
    {
        IPAddress = ip;
        Port = port;
        modcom.IPaddress = ip;
        modcom.TCPport = int.Parse(port);
        modcom.DataCommBusy = false;
        modcom.PLCType = ModComTCP.ModComTCP.EnPLCType.EnModbusTCP;
        modcom.TCPconnect();
    }

    public void ConnectPLC()
    {
        modcom.IPaddress = IPAddress;
        modcom.TCPport = int.Parse(Port);
        modcom.DataCommBusy = false;
        modcom.PLCType = ModComTCP.ModComTCP.EnPLCType.EnModbusTCP;
        modcom.TCPconnect();
        modcom.TriggerSendRecMessageEvent = false;
    }

    // Replaces the modcom instance and reconnects without calling TCPClose,
    // which blocks indefinitely on a broken/timed-out connection.
    public void Reconnect()
    {
        modcom = new ModComTCP.ModComTCP();
        ConnectPLC();
    }

    public void WriteWord(string mbus, int value)
    {
        try
        {
            modcom.WritePLCtcp(mbus, value, 2);
        }
        catch
        {
            // TCP connection dropped — reconnect and retry once (mirrors VB ConnectPLC pattern).
            // Thread.Sleep gives the socket time to establish before the retry;
            // without it the retry fires immediately and fails the same way at runtime.
            try
            {
                ConnectPLC();
                Thread.Sleep(300);
                modcom.WritePLCtcp(mbus, value, 2);
            }
            catch { }
        }
    }

    // VB-compatible lowercase alias — callers in migrated code use writeword(...)
    public void writeword(string mbus, int value) => WriteWord(mbus, value);

    public string ReadWord(string mbus)
    {
        try
        {
            object readValue = new int[5];
            object readSize  = 3;
            short resp = modcom.ReadPLCtcp(ref mbus, ref readValue, ref readSize);
            return ((int[])readValue)[1].ToString();
        }
        catch
        {
            return "0";
        }
    }

    // Returns parsed int (0 on failure) — use for all == comparisons
    public int ReadWordInt(string mbus)
        => int.TryParse(ReadWord(mbus), out int v) ? v : 0;

    // Returns parsed double (0.0 on failure) — use for threshold comparisons
    public double ReadWordDouble(string mbus)
        => double.TryParse(ReadWord(mbus), out double v) ? v : 0.0;

    private void WriteFile(string mbus, string value)
    {
        string path = @"c:\Windows\PLCValues.dat";
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new System.Collections.Generic.List<string>();

        bool found = false;
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Split(' ')[0] == mbus)
            {
                lines[i] = $"{mbus} {value}";
                found = true;
                break;
            }
        }

        if (!found) lines.Add($"{mbus} {value}");
        File.WriteAllLines(path, lines);
    }

    public void Dispose() { /* TCPClose can hang on a broken socket — omit */ }
}