Imports System.Data
Imports System.IO
Imports System.IO.Ports
Imports Microsoft.Data.SqlClient
Imports Access5KPI
Imports System.Text
Imports System.Windows.Forms.Timer

Public Class InsulationTester
    Dim mscomdata As String
    Public MSComm1 As New SerialPort("Com4", 19200, Parity.None, 8, StopBits.One)
    Dim data1 As String
    Dim meter_connected_IR As Boolean = True
    Dim DTSettings As DataTable
    Dim WithEvents obj5KPI As New Access5KPI.clsAccess5KPIV2
    Dim data2() As String
    Dim dtt() As String
    Public r As String
    Dim instid As Integer
    Dim strtime As String = ""
    Dim tRPM As Timers.Timer
    Public InsVolt As Double
    Public Sub New(ByVal _con1 As Microsoft.Data.SqlClient.SqlConnection)
        Init()
        con1 = _con1
        meter_connected_IR = True
        DTSettings = GetDataTable("select * from auto inner join instrument on auto.instid=instrument.id left outer join setting on setting.instrname = auto.instid  and setting.srid = AUTO.SRID  where pcname='" + Environment.MachineName + "' and instrumenttype='IT'")
        instid = DTSettings.Rows(0)("instid")
        Select Case DTSettings.Rows(0)("instid")
            Case 23
                MSComm1.PortName = DTSettings.Rows(0)("id")
                MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                MSComm1.Parity = DTSettings.Rows(0)("parity")
                MSComm1.DataBits = DTSettings.Rows(0)("databit")
                MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
            Case 22
                AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
            Case 32
                obj5KPI.PortName = DTSettings.Rows(0)("id")
                obj5KPI.Connect()
                meter_connected_IR = False
            Case 33
                MSComm1.PortName = DTSettings.Rows(0)("id")
                MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                MSComm1.Parity = DTSettings.Rows(0)("parity")
                MSComm1.DataBits = DTSettings.Rows(0)("databit")
                MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                MSComm1.ReadTimeout = 2000
                AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
                tRPM = New Timers.Timer
                tRPM.Interval = 100
                tRPM.Enabled = False
                AddHandler tRPM.Elapsed, AddressOf tRPM_Tick
            Case Else
                MsgBox("Meter Not Found", MsgBoxStyle.Critical, "Communication Error")
                meter_connected_IR = False
        End Select
        If meter_connected_IR Then
            If Not MSComm1.IsOpen Then
                MSComm1.Open()
            End If
        Else
            'MSComm1 = Nothing
        End If
    End Sub

    Dim ComData As String
    Dim IRMeggerVal, TmpIRMeggerVal As String
    Dim IRMeggerUnit, IRMeggerTime As String
    Dim Stra() As String

    Public Volt As Double
    Public Volt1 As Double
    Dim TData As String = ""
    Dim MT_metrelstring As String = ""
    Dim buff1 As String = ""
    Dim alpha1 As Integer = 0
    Dim unit As Integer = 0
    Public Sub MSComm1_DataReceived(ByVal Sender As Object, ByVal e As System.EventArgs)
        'Try

        '    If MSComm1.IsOpen Then
        '        Threading.Thread.Sleep(1000)
        '        mscomdata = MSComm1.ReadTo("$")
        '        Threading.Thread.Sleep(1000)
        '        If mscomdata.Length > 23 Then
        '            data1 = mscomdata
        '        Else
        '            data1 = "100000000000000000000000"
        '        End If
        '    End If
        'Catch ex As Exception

        'End Try

        Dim strUnit As String = ""
        Try
            MT_metrelstring = MSComm1.ReadLine()
            Dim buff1 As String = ""
            Dim alpha1 As Integer = 0
            Dim unit As Integer = 0
            Try
                alpha1 = 0
                While MT_metrelstring(alpha1) <> "E"
                    buff1 += MT_metrelstring(alpha1)
                    alpha1 += 1
                End While
            Catch
            End Try
            Try
                Volt1 = Single.Parse(buff1)
            Catch
            End Try

            alpha1 += 1
            buff1 = ""
            Try
                alpha1 += 1
                While MT_metrelstring(alpha1) <> ";"
                    buff1 += MT_metrelstring(alpha1)
                    alpha1 += 1
                End While
                Try
                    unit = Integer.Parse(buff1)
                    If Not unit Mod 3 = 0 Then
                        While Not unit Mod 3 = 0
                            unit -= 1
                            Volt1 *= 10
                        End While
                        If Not unit = 0 Then
                            Select Case unit
                                Case "3"
                                    strUnit = "KOhms"
                                    Volt1 = Volt1 / 1000
                                Case "6"
                                    strUnit = "MOhms"
                                Case "9"
                                    strUnit = "GOhms"
                                    Volt1 = Volt1 * 1000
                                Case "12"
                                    strUnit = "TOhms"
                                    Volt1 = Volt1 * 10000
                            End Select
                        End If
                    Else
                        If Not unit = 0 Then
                            Select Case unit
                                Case "3"
                                    strUnit = "KOhms"
                                    Volt1 = Volt1 / 1000
                                Case "6"
                                    strUnit = "MOhms"
                                Case "9"
                                    strUnit = "GOhms"
                                    Volt1 = Volt1 * 1000
                                Case "12"
                                    strUnit = "TOhms"
                                    Volt1 = Volt1 * 10000
                            End Select
                        End If
                    End If
                Catch ex As Exception
                End Try
            Catch
            End Try

        Catch
        End Try
        Try
            TData = MSComm1.ReadLine()
        Catch
        End Try
        Dim buff As String = ""
        Dim alpha As Integer = 0
        Try
            alpha = 0
            While TData(alpha) <> "E"
                buff += TData(alpha)
                alpha += 1
            End While
        Catch
        End Try
        Try
            Volt = Single.Parse(buff)
        Catch
        End Try
        alpha += 1
        buff = ""
        Try
            alpha += 1
            While TData(alpha) <> ";"
                buff += TData(alpha)
                alpha += 1
            End While
            Try
                Volt *= Math.Pow(10, Integer.Parse(buff))
            Catch ex As Exception
            End Try
        Catch
        End Try

        'Return Volt1.ToString() ''& " " & strUnit10
        TData = Volt.ToString()
    End Sub
    Public Sub senddata(ByVal msg As String, Optional ByVal par1 As String = "", Optional ByVal par2 As String = "", Optional ByVal par3 As String = "")
        Try
            Select Case DTSettings.Rows(0)("instid")
                Case 23

                    MSComm1.Write(HT(msg))
                    If msg = "READDATA" Then
                        Threading.Thread.Sleep(150)
                        data1 = MSComm1.ReadExisting
                    End If
                Case 32
                    Select Case msg
                        Case "START"
                            Threading.Thread.Sleep(1600)
                            obj5KPI.TestOn()
                        Case "STOP"
                            obj5KPI.TestOff()
                        Case "READDATA"
                            data2 = obj5KPI.GetReading
                        Case "TESTSTART"
                            dtt = obj5KPI.GetReading
                            If dtt(0) = Nothing Then
                                r = False
                            Else
                                r = True
                            End If
                        Case Else
                            If InStr(msg, "IR") > 0 Then
                                obj5KPI.HVValue = Val(msg.Substring(2, msg.Length - 2))
                                obj5KPI.SetHV()
                            End If
                    End Select
                Case 33
                    If msg = "START" Then
                        MSComm1.Write("~RUN;CUSTOM;" & par1 & vbCrLf)
                        Threading.Thread.Sleep(1000)
                        'Threading.Thread.Sleep(2000)
                    ElseIf msg = "READDATA" Then
                        MSComm1.Write("~REZIM;PRINT_RESULTS;ON" & vbCrLf)
                        date1 = Now.TimeOfDay.Hours & ":" & Now.TimeOfDay.Minutes & ":" & Now.TimeOfDay.Seconds
                        datenew = TimeOfDay.AddSeconds(59)
                        tRPM.Enabled = True
                    ElseIf msg = "STOP" Then
                        ''MSComm1.Write("~KEY;STOP" & vbCrLf)
                        ''Threading.Thread.Sleep(1000)
                        ''MSComm1.Write("~KEY;ESC" & vbCrLf)
                        ''Threading.Thread.Sleep(1000)

                        MSComm1.Write("~KEY;ESC" & vbCrLf)
                        Threading.Thread.Sleep(500)
                        MSComm1.Write("~KEY;START" & vbCrLf)
                        Threading.Thread.Sleep(1000)
                        MSComm1.Write("~KEY;ESC" & vbCrLf)
                    ElseIf msg = "READOFF" Then
                        ''Threading.Thread.Sleep(2000)
                        ''MSComm1.Write("~REZIM;PRINT_RESULTS;OFF" & vbCrLf)
                        ''Threading.Thread.Sleep(2000)
                        ''MSComm1.Write("~REZIM;PRINT_RESULTS;OFF" & vbCrLf)
                        ' Threading.Thread.Sleep(2000)
                        MSComm1.Write("~REZIM;PRINT_RESULTS;OFF" & vbCrLf)
                    End If
            End Select
        Catch ex As Exception
            MsgBox("Failed to retrive data from Insulation meter." & vbNewLine & "Please restart or check meter and try again.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "TAT")
        End Try
    End Sub
    'Public ReadOnly Property Voltage() As String
    '    Get
    '        Return data1.Substring(7, 4)
    '    End Get
    ' End Property
    Public ReadOnly Property ReadingStart() As Boolean
        Get
            If dtt(0) = Nothing Then
                Return False
            Else
                Return True
            End If
        End Get
    End Property

    'Public ReadOnly Property IR() As String
    '    Get
    '        Select Case DTSettings.Rows(0)("instid")
    '            Case 23
    '                If Not data1 = Nothing Then
    '                    If data1.Length > 23 Then
    '                        Return IIf(data1.Substring(22, 1) = "G", Val(data1.Substring(17, 5)) * 1000, IIf(data1.Substring(22, 1) = "T", Val(data1.Substring(17, 5)) * 100000, data1.Substring(17, 5)))
    '                    End If
    '                End If
    '            Case 32
    '                If data2.Length > 13 Then
    '                    Return IIf(data2(10) = "GΩ", Val(data2(8)) * 1000, IIf(data2(10) = "TΩ", Val(data2(8)) * 100000, data2(8)))
    '                End If

    '        End Select
    '    End Get
    'End Property
    Dim HT As New Hashtable
    Public ReadOnly Property Voltage() As String
        Get
            If instid = 32 Then
                Return data1.ToString.Split(";").GetValue(1)
            Else
                Return data1.Substring(7, 4)
            End If
            'Return data1.Substring(7, 4)
        End Get
    End Property
    Public ReadOnly Property IR() As String
        Get
            Select Case instid
                Case 32
                    Return data1.ToString.Split(";").GetValue(0)
                Case 33
                    Return TData.ToString.Split(";").GetValue(0)
                Case Else
                    If Not data1 = Nothing Then
                        If data1.Length > 23 Then
                            Return IIf(data1.Substring(22, 1) = "G", Val(data1.Substring(17, 5)) * 1000, IIf(data1.Substring(22, 1) = "T", Val(data1.Substring(17, 5)) * 100000, data1.Substring(17, 5)))
                        End If
                    End If
            End Select

        End Get
    End Property

    Private _iunit As String
    Public Property IUnit() As String
        Get
            Return _iunit
        End Get
        Set(ByVal value As String)
            _iunit = value
        End Set
    End Property

    'Dim HT As New Hashtable
    'Public Sub Init()
    '    HT.Add("ACK", "#AB0101AAA9FE$")
    '    HT.Add("START", "#AB0301AAA7FE$")
    '    HT.Add("IR500", "#AB020201014FFF$")
    '    HT.Add("IR1000", "#AB020201024EFF$")
    '    HT.Add("IR2500", "#AB020201034DFF$")
    '    HT.Add("IR5000", "#AB020201044CFF$")
    '    HT.Add("PI500", "#AB020202014EFF$")
    '    HT.Add("PI1000", "#AB020202024DFF$")
    '    HT.Add("PI2500", "#AB020202034CFF$")
    '    HT.Add("PI5000", "#AB020202044BFF$")
    '    HT.Add("DA500", "#AB020203014DFF$")
    '    HT.Add("DA1000", "#AB020203024CFF$")
    '    HT.Add("DA2500", "#AB020203034BFF$")
    '    HT.Add("DA5000", "#AB020203044AFF$")
    '    HT.Add("STOP", "#AB050155FAFE$")
    '    HT.Add("READDATA", "#AB0401AAA6FE$")
    'End Sub
    Public Sub Init()
        If instid = 36 Then
            HT.Add("START", "S")
            HT.Add("STOP", "S")
            HT.Add("REMOTEON", "~ON")
            HT.Add("REMOTEOFF", "~OFF")
            HT.Add("KEYBOARDOFF", "O")
            HT.Add("KEYBOARDON", "~KEY")
            HT.Add("READDATA", "~ISO;")
            HT.Add("GETPARAMIR", "~GET;ISO;PARAMS")
        End If

    End Sub

    'Function DPVol() As Hashtable
    '    HTdp.Add("500", "#AB020203014DFF$")
    '    HTdp.Add("1000", "#AB020203024CFF$")
    '    HTdp.Add("2500", "#AB020203034BFF$")
    '    HTdp.Add("5000", "#AB020203044AFF$")
    '    Return HTdp
    'End Function
    'Function PIvol() As Hashtable
    '    HTpi.Add("500", "#AB020202014EFF$")
    '    HTpi.Add("1000", "#AB020202024DFF$")
    '    HTpi.Add("2500", "#AB020202034CFF$")
    '    HTpi.Add("5000", "#AB020202044BFF$")
    '    Return HTpi
    'End Function
    Function getdata() As String
        Return mscomdata
    End Function

    Dim strtimeSec As Integer
    Dim strtimeMin As Integer
    Dim _interval2 As Integer
    Dim date1 As Date
    Dim datenew As Date
    Dim datenewSystem As Date
    Public MeterStop As Boolean = False

    Public Sub tRPM_Tick()
        Try
            datenewSystem = Now.TimeOfDay.Hours & ":" & Now.TimeOfDay.Minutes & ":" & Now.TimeOfDay.Seconds
            If datenewSystem > datenew Then
                tRPM.Enabled = False
                ''Threading.Thread.Sleep(300)
                ''MT_metrelstring = MSComm1.ReadLine()
                ''Try
                ''    alpha1 = 0
                ''    While MT_metrelstring(alpha1) <> "T"
                ''        buff1 += MT_metrelstring(alpha1)
                ''        alpha1 += 1
                ''    End While
                ''Catch
                ''End Try

                ''Try
                ''    ' buff1 = buff1.Replace(">", "")
                ''    buff1 = MT_metrelstring.Split("# ")(1)
                ''    Volt1 = Val(buff1)
                ''    If (MT_metrelstring.Contains(" T#")) Then
                ''        _iunit = "TeraOhms"
                ''    ElseIf (MT_metrelstring.Contains(" G#")) Then
                ''        _iunit = "GigaOhms"
                ''    ElseIf MT_metrelstring.Contains(" M#") Then
                ''        _iunit = "MegaOhms"
                ''    ElseIf MT_metrelstring.Contains(" K#") Then
                ''        _iunit = "KiloOhms"
                ''    Else
                ''        _iunit = "GigaOhms"
                ''    End If
                ''    If (IUnit = "TeraOhms") Then
                ''        Volt1 = Volt1 * 1000000
                ''    ElseIf (IUnit = "GigaOhms") Then
                ''        Volt1 = Volt1 * 1000
                ''    ElseIf (IUnit = "MegaOhms") Then
                ''        Volt1 = Volt1
                ''    ElseIf (IUnit = "KiloOhms") Then
                ''        Volt1 = Volt1 / 1000
                ''    End If
                ''Catch ex As Exception

                ''End Try
                ''InsVolt = Volt1

                MeterStop = True
                senddata("STOP")
                senddata("READOFF")
            Else
                MeterStop = False
                'MT_metrelstring = ""
                ''Threading.Thread.Sleep(500)
                MT_metrelstring = MSComm1.ReadLine()
                'Try
                '    alpha1 = 0
                '    While MT_metrelstring(alpha1) <> "T"
                '        buff1 += MT_metrelstring(alpha1)
                '        alpha1 += 1
                '    End While
                'Catch
                'End Try


                Try
                    'buff1 = buff1.Replace(">", "")
                    'Volt1 = Val(buff1)
                    buff1 = MT_metrelstring.Split(" ")(0)
                    Volt1 = Val(buff1)

                    If (MT_metrelstring.Contains(" T#")) Then
                        _iunit = "TeraOhms"
                    ElseIf (MT_metrelstring.Contains(" G#")) Then
                        _iunit = "GigaOhms"
                    ElseIf MT_metrelstring.Contains(" M#") Then
                        _iunit = "MegaOhms"
                    ElseIf MT_metrelstring.Contains(" K#") Then
                        _iunit = "KiloOhms"
                    Else
                        _iunit = "GigaOhms"
                    End If
                    If (IUnit = "TeraOhms") Then
                        Volt1 = Volt1 * 1000000
                    ElseIf (IUnit = "GigaOhms") Then
                        Volt1 = Volt1 * 1000
                    ElseIf (IUnit = "MegaOhms") Then
                        Volt1 = Volt1
                    ElseIf (IUnit = "KiloOhms") Then
                        Volt1 = Volt1 / 1000
                    End If
                    InsVolt = Volt1
                    '  Threading.Thread.Sleep(5000)
                Catch
                End Try
                'alpha1 += 1
                'buff1 = ""
            End If
        Catch ex As Exception

        End Try

    End Sub
End Class
