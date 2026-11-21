Imports System.Data
Imports System.IO.Ports
Imports Microsoft.Data.SqlClient

Public Class InsulationTester
    Public MSComm1 As New SerialPort("Com4", 19200, Parity.None, 8, StopBits.One)
    Dim meter_connected_IR As Boolean = True
    Dim DTSettings As DataTable
    Public InsVolt As Double

    Public Sub New(ByVal _con1 As Microsoft.Data.SqlClient.SqlConnection)
        con1 = _con1
        meter_connected_IR = True
        DTSettings = GetDataTable("select * from InstrumentSettings where instrumenttype='Insulation Resistance'")
        MSComm1.PortName = DTSettings.Rows(0)("ComPort")
        MSComm1.BaudRate = DTSettings.Rows(0)("BaudRate")
        MSComm1.Parity = 0
        MSComm1.DataBits = DTSettings.Rows(0)("DataBits")
        MSComm1.StopBits = DTSettings.Rows(0)("StopBits")
        MSComm1.Handshake = 0
        MSComm1.ReadTimeout = 2000
        If Not MSComm1.IsOpen Then
            MSComm1.Open()
        End If
    End Sub

    Public Volt1 As Double
    Public ElapsedSeconds As Integer = 0
    Dim MT_metrelstring As String = ""
    Dim buff1 As String = ""
    Private _iunit As String

    Public Property IUnit() As String
        Get
            Return _iunit
        End Get
        Set(ByVal value As String)
            _iunit = value
        End Set
    End Property

    ''' <summary>
    ''' Called by the C# form timer each tick to read one line from the meter,
    ''' parse the resistance value and unit, and store in InsVolt / IUnit.
    ''' </summary>
    Public Sub ReadAndParse()
        Try
            MT_metrelstring = MSComm1.ReadLine()
            Try
                Dim timeStr As String = MT_metrelstring.Split(";")(2)
                ElapsedSeconds = Integer.Parse(timeStr.Split(":")(1))
            Catch
            End Try
            buff1 = MT_metrelstring.Split(" ")(0)
            Volt1 = Val(buff1)
            If MT_metrelstring.Contains(" T#") Then
                _iunit = "TeraOhms"
            ElseIf MT_metrelstring.Contains(" G#") Then
                _iunit = "GigaOhms"
            ElseIf MT_metrelstring.Contains(" M#") Then
                _iunit = "MegaOhms"
            ElseIf MT_metrelstring.Contains(" K#") Then
                _iunit = "KiloOhms"
            Else
                _iunit = "GigaOhms"
            End If
            If _iunit = "TeraOhms" Then
                Volt1 = Volt1 * 1000000
            ElseIf _iunit = "GigaOhms" Then
                Volt1 = Volt1 * 1000
            ElseIf _iunit = "KiloOhms" Then
                Volt1 = Volt1 / 1000
            End If
            InsVolt = Volt1
        Catch
        End Try
    End Sub

    Public Sub senddata(ByVal msg As String, Optional ByVal par1 As String = "")
        Try
            If msg = "START" Then
                MSComm1.Write("~RUN;CUSTOM;" & par1 & vbCrLf)
            ElseIf msg = "READDATA" Then
                Threading.Thread.Sleep(2000)   ' wait for meter to finish configuring after START command
                MSComm1.Write("~REZIM;PRINT_RESULTS;ON" & vbCrLf)
                Threading.Thread.Sleep(3000)   ' wait for meter to begin streaming before caller starts reading
            ElseIf msg = "STOP" Then
                MSComm1.Write("~KEY;STOP" & vbCrLf)
                Threading.Thread.Sleep(500)
                MSComm1.Write("~KEY;ESC" & vbCrLf)
                Threading.Thread.Sleep(500)
                MSComm1.Write("~KEY;ESC" & vbCrLf)
                Threading.Thread.Sleep(500)
                MSComm1.Write("~KEY;ESC" & vbCrLf)
            ElseIf msg = "READOFF" Then
                Threading.Thread.Sleep(500)
                MSComm1.Write("~REZIM;PRINT_RESULTS;OFF" & vbCrLf)
                Threading.Thread.Sleep(500)
            End If
        Catch ex As Exception
            MsgBox("Failed to retrieve data from Insulation meter." & vbNewLine & "Please restart or check meter and try again.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "TAT")
        End Try
    End Sub

    Public Sub Close()
        If MSComm1.IsOpen Then
            MSComm1.Close()
        End If
    End Sub
End Class
