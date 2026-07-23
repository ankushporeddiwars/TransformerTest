Imports System.Data
Imports System.IO
Imports System.IO.Ports
Imports Microsoft.Data.SqlClient
Imports System.Text
Imports TmctlAPINet
Imports System.Runtime.InteropServices
Imports System.Configuration


Public Class PowerAnalyser
    Public TestCode As String = "13"
    Public tmctl As TMCTL
    Dim newID As Long
    Dim usbaddress As String = "1"
    Dim ret As Integer
    Dim str As String
    Dim StrSql As String
    Dim ht As New HashSet(Of String())
    Dim str1 As String
    Dim comm_mode As String = "488.2"
    Public t As New System.Windows.Forms.Timer
    Public MSComm1 As New SerialPort("Com1", 9600, Parity.None, 8, StopBits.One)
    Public TmctlDev As TMCTL
    Dim instrumentid As Integer
    Dim app As New AppSettingsReader()
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="_con1">Connection String</param>
    ''' <param name="USBAddress">Only For WT3000 Meter </param>
    ''' <remarks></remarks>
    '    Public Sub New(ByVal _con1 As SqlConnection, Optional ByVal USBAddress As Integer = 1)
    '        Try
    '            con1 = _con1
    '            Dim DTSettings As DataTable = GetDataTable("select * from auto inner join instrument on auto.instid=instrument.id left outer join setting on setting.srid = AUTO.SRID where pcname='" + Environment.MachineName + "' and instrumenttype='PA'")
    '            If DTSettings.Rows.Count > 0 Then
    '                Dim FlgPort As Boolean = False
    '                For i As Integer = 0 To My.Computer.Ports.SerialPortNames.Count - 1
    '                    If My.Computer.Ports.SerialPortNames(i) = DTSettings.Rows(0)("ID") Then
    '                        FlgPort = True
    '                        Exit For
    '                    End If
    '                Next

    '                AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
    '                AddHandler MSComm1.Disposed, AddressOf mscomm1_Disposed
    '                Select Case DTSettings.Rows(0)("instrname")
    '                    Case 3
    '                        If FlgPort Then
    '                            If DTSettings.Rows(0)("port") = "RS-232" Then
    '                                MSComm1.PortName = DTSettings.Rows(0)("id")
    '                                MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
    '                                MSComm1.Parity = DTSettings.Rows(0)("parity")
    '                                MSComm1.DataBits = DTSettings.Rows(0)("databit")
    '                                MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
    '                                MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
    '                                MSComm1.ReadBufferSize = 512
    '                                MSComm1.WriteBufferSize = 512
    '                                MSComm1.Encoding = System.Text.Encoding.Default
    '                                MSComm1.RtsEnable = False
    '                            Else
    '                                MsgBox("Please Check instrument settings")
    '                            End If
    '                            If Not MSComm1.IsOpen Then
    '                                MSComm1.Open()
    '                                'MSComm1.DiscardInBuffer()
    '                                'MSComm1.DiscardOutBuffer()
    '                            End If
    '                        Else
    '                            MsgBox("Meter Not Connected", MsgBoxStyle.Critical, "Communication Error")
    '                        End If
    '                    Case 2
    'connect:
    '                        If DTSettings.Rows(0)("port") = "USB" Then
    '                            ret = tmctl.Initialize(3, USBAddress, newID)
    '                            TestCode = 13

    '                        End If
    '                        If ret <> 0 Then
    '                            If MsgBox("Connection failed, Please retry or confirm your settings again.", MsgBoxStyle.RetryCancel, "Error!") = MsgBoxResult.Retry Then
    '                                GoTo connect
    '                            End If
    '                        Else
    '                            'AddHandler T.Elapsed, AddressOf T_Tick
    '                            'T.Interval = 200
    '                            'T.Enabled = True
    '                        End If
    '                        SetAllItemsCommand()
    '                    Case Else
    '                End Select
    '            End If
    '        Catch ex As Exception
    '            MsgBox(ex.Message)
    '        End Try
    '    End Sub
    Dim DTSettings As DataTable
    Public Sub New(ByVal _con1 As SqlConnection, Optional ByVal USBAddress As Integer = 1)
        Try
            Try
                tmctl = New TMCTL()
                TmctlDev = New TMCTL()
            Catch dllEx As DllNotFoundException
                ' tmctl.dll or its dependencies (YKMUSB.dll / GPIB-32.DLL) not installed
                ' App continues without Power Analyser instrument support
                tmctl = Nothing
                TmctlDev = Nothing
            End Try
            con1 = _con1
            ''DTSettings = GetDataTable("select * from auto inner join instrument on auto.instid=instrument.id left outer join setting on setting.srid = AUTO.SRID where pcname='" + Environment.MachineName + "' and instrumenttype='PA'")
            DTSettings = GetDataTable("select * from InstrumentSettings where instrumenttype='Power Analyzer'")
            If DTSettings.Rows.Count > 0 Then
                Dim FlgPort As Boolean = False
                'Code commented by rahul
                '-----------------------------------------------------------------------------------------------------------------
                'For i As Integer = 0 To My.Computer.Ports.SerialPortNames.Count - 1
                '    If My.Computer.Ports.SerialPortNames(i) = DTSettings.Rows(0)("ID") Then
                FlgPort = True
                '        Exit For
                '    End If
                'Next
                '------------------------------------------------------------------------------------------------------------------
                If Not comm_mode = "488.2" Then
                    AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
                    AddHandler MSComm1.Disposed, AddressOf mscomm1_Disposed
                End If
                'Dim DeviceSearch As New Communication.DeviceSearch
                instrumentid = DTSettings.Rows(0)("Id")
                Select Case DTSettings.Rows(0)("Id")
                    Case 1
                        Dim newID As Integer
                        Dim ret As Integer
                        Dim encode As StringBuilder
                        Dim ConnectionInfo As String

                        Dim nChkID As Integer
                        Dim sChkAdr As String = ""


                        CommID = -1
                        Console.WriteLine($"Is 64-bit process: {Environment.Is64BitProcess}")
                        '--USB Connection--
                        If String.Equals(ConfigurationManager.AppSettings("SystemType"), "TAT", StringComparison.OrdinalIgnoreCase) Then
                            ConnectionInfo = If(ConfigurationManager.AppSettings("PASerialnumberTAT"), "").Trim()
                        Else
                            ConnectionInfo = If(DTSettings.Rows(0)("MeterSerialNumber") IsNot DBNull.Value, DTSettings.Rows(0)("MeterSerialNumber").ToString().Trim(), "")
                        End If
                        'Rahul Code for USB Communication
                        encode = New StringBuilder(ConnectionInfo.Length * 2)
                        ret = tmctl.EncodeSerialNumber(encode, ConnectionInfo.Length * 2, ConnectionInfo)
                        nChkID = 7
                        sChkAdr = encode.ToString()
                        ret = tmctl.Initialize(nChkID, sChkAdr, newID)
                        CommID = newID
                        SetAllItemsCommand()
                        '-------------------------------------------------------------------------------------
                    Case 3
                        If FlgPort Then
                            If comm_mode = "488.2" Then
                                Dim newID As Integer
                                Dim ret As Integer
connect1:
                                ret = tmctl.Finish(0)
                                ret = tmctl.Initialize(2, DTSettings.Rows(0)("id").substring(3, 1) & ",3,0,2", newID)
                                If ret <> 0 Then
                                    'If MsgBox("Connection failed, Please retry or confirm your settings again.", MsgBoxStyle.RetryCancel, "Error!") = MsgBoxResult.Retry Then
                                    '    GoTo connect1
                                    '    'Else
                                    '    '    Me.DialogResult = MsgBoxResult.Retry
                                    '    '    Exit Sub
                                    'End If
                                End If
                                CommID = newID
                                commid1 = newID
                                'AddHandler t.Tick, AddressOf Timer1_Tick
                                't.Interval = 250
                                't.Enabled = True
                            Else
                                If DTSettings.Rows(0)("ConnectionString") = "RS-232" Then
                                    MSComm1.PortName = DTSettings.Rows(0)("ComPort")
                                    MSComm1.BaudRate = DTSettings.Rows(0)("BaudRate")
                                    MSComm1.Parity = DTSettings.Rows(0)("Parity")
                                    MSComm1.DataBits = DTSettings.Rows(0)("DataBits")
                                    MSComm1.StopBits = DTSettings.Rows(0)("StopBits")
                                    MSComm1.Handshake = 0 ''DTSettings.Rows(0)("con_cable")
                                    MSComm1.ReadBufferSize = 512
                                    MSComm1.WriteBufferSize = 512
                                    MSComm1.Encoding = System.Text.Encoding.Default
                                    MSComm1.RtsEnable = False
                                Else
                                    MsgBox("Please Check instrument settings")
                                End If
                                If Not MSComm1.IsOpen Then
                                    MSComm1.Open()
                                    'MSComm1.DiscardInBuffer()
                                    'MSComm1.DiscardOutBuffer()
                                End If

                            End If
                        Else
                            MsgBox("Meter Not Connected", MsgBoxStyle.Critical, "Communication Error")
                        End If
                    Case 2
connect:
                        If DTSettings.Rows(0)("ConnectionString") = "USB" Then
                            ret = tmctl.Initialize(3, USBAddress, newID)
                            TestCode = 13

                        End If
                        If ret <> 0 Then
                            If MsgBox("Connection failed, Please retry or confirm your settings again.", MsgBoxStyle.RetryCancel, "Error!") = MsgBoxResult.Retry Then
                                GoTo connect
                            End If
                        Else
                            'AddHandler T.Elapsed, AddressOf T_Tick
                            'T.Interval = 200
                            'T.Enabled = True
                        End If
                        SetAllItemsCommand()
                    Case Else
                End Select
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    'Public Sub Timer1_Tick()
    '    Threading.Thread.Sleep(810)
    '    GetData_wt230()
    'End Sub
    Public Sub mscomm1_Disposed(ByVal Sender As Object, ByVal e As System.EventArgs)
        'T.Stop()
    End Sub
    Public Sub T_Tick()
        GetData()
    End Sub
    Public Enum databit As Integer
        eight = 8
        seven = 7
    End Enum

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub
End Class
