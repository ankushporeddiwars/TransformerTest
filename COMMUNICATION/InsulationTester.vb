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

    ' Serial receive buffer: holds an incomplete trailing line between ticks.
    Private _rxBuf As String = ""
    ''' <summary>Last complete line received from the meter (for logging/diagnostics).</summary>
    Public LastRawLine As String = ""
    ''' <summary>True if the last ReadAndParse() call processed a new meter line.</summary>
    Public HasNewLine As Boolean = False
    ''' <summary>True once at least one meter line with a valid elapsed time has been parsed.</summary>
    Public HasTime As Boolean = False

    ''' <summary>Clears any buffered/old meter data. Call when a new test starts.</summary>
    Public Sub ResetReadings()
        Try
            If MSComm1.IsOpen Then MSComm1.DiscardInBuffer()
        Catch
        End Try
        _rxBuf = ""
        LastRawLine = ""
        HasNewLine = False
        HasTime = False
        ElapsedSeconds = 0
    End Sub

    ''' <summary>
    ''' Called by the C# form timer each tick. Non-blocking: reads everything the meter has
    ''' sent since the last tick and parses only the NEWEST complete line, so the screen never
    ''' falls behind the meter (previously one line per tick → backlog built up in the buffer).
    ''' </summary>
    Public Sub ReadAndParse()
        HasNewLine = False
        Try
            If MSComm1.BytesToRead = 0 Then Exit Sub
            _rxBuf &= MSComm1.ReadExisting()

            Dim parts() As String = _rxBuf.Split(New String() {vbCrLf, vbLf, vbCr}, StringSplitOptions.None)
            _rxBuf = parts(parts.Length - 1)   ' last part has no line ending yet — keep for next tick

            ' Newest complete line that looks like a reading (has a unit marker "#"); else newest non-empty.
            Dim line As String = ""
            For i As Integer = parts.Length - 2 To 0 Step -1
                If parts(i).Contains("#") Then line = parts(i) : Exit For
            Next
            If line = "" Then
                For i As Integer = parts.Length - 2 To 0 Step -1
                    If parts(i).Trim().Length > 0 Then line = parts(i) : Exit For
                Next
            End If
            If line = "" Then Exit Sub

            ParseLine(line)
            LastRawLine = line
            HasNewLine = True
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Parses elapsed time from a meter line as TOTAL seconds ("ss", "mm:ss" or "h:mm:ss").
    ''' Previously only the part after the first ":" was used, so "01:00" became 0.
    ''' </summary>
    Private Function TryParseElapsed(ByVal line As String, ByRef totalSeconds As Integer) As Boolean
        Dim candidates As New List(Of String)
        Dim fields() As String = line.Split(";"c)
        If fields.Length > 2 Then candidates.Add(fields(2))   ' original position of the time field
        candidates.Add(line)                                  ' fallback: search whole line

        For Each c As String In candidates
            Dim m As System.Text.RegularExpressions.Match =
                System.Text.RegularExpressions.Regex.Match(c, "(\d+):(\d{1,2})(?::(\d{1,2}))?")
            If m.Success Then
                If m.Groups(3).Success Then
                    totalSeconds = CInt(m.Groups(1).Value) * 3600 + CInt(m.Groups(2).Value) * 60 + CInt(m.Groups(3).Value)
                Else
                    totalSeconds = CInt(m.Groups(1).Value) * 60 + CInt(m.Groups(2).Value)
                End If
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub ParseLine(ByVal line As String)
        Try
            MT_metrelstring = line
            Dim secs As Integer
            If TryParseElapsed(MT_metrelstring, secs) Then
                ElapsedSeconds = secs
                HasTime = True
            End If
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
                ResetReadings()   ' drop any old lines from a previous test before starting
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
