Imports System.Data
Imports System.IO
Imports System.IO.Ports
Imports Microsoft.Data.SqlClient
Imports XAppDLL


Public Class ResistanceMeter
    Dim mscomdata As String
    Public MSComm1 As New SerialPort("Com4", 19200, Parity.None, 8, StopBits.One)
    Dim data1 As String
    Public Meter_Connected As Boolean = True
    Dim hT_RAYTECH As New Hashtable
    Dim HT As New Hashtable
    Dim instid As Integer
    Dim state_chk As String = ""
    Public WithEvents objXWRM As New XAppDLL.AccessXWRM
    Public Sub New(ByVal _con1 As Microsoft.Data.SqlClient.SqlConnection)
        con1 = _con1
        Dim DTSettings As DataTable = GetDataTable("select * from auto inner join instrument on auto.instid=instrument.id left outer join setting on setting.srid = AUTO.SRID where pcname='" + Environment.MachineName + "' and instrumenttype='RE'")
        instid = DTSettings.Rows(0)("instid")
        Select Case DTSettings.Rows(0)("instid")
            Case 22
                Init()
                MSComm1.PortName = DTSettings.Rows(0)("id")
                MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                MSComm1.Parity = DTSettings.Rows(0)("parity")
                MSComm1.DataBits = DTSettings.Rows(0)("databit")
                MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
            Case 29
                AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
            Case 30
                raytechinit()
                MSComm1.PortName = DTSettings.Rows(0)("id")
                MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                MSComm1.Parity = DTSettings.Rows(0)("parity")
                MSComm1.DataBits = DTSettings.Rows(0)("databit")
                MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
            Case 34

                objXWRM.ConnectPortName = DTSettings.Rows(0)("id")
                objXWRM.ConnectCon()

            Case Else
                MsgBox("Meter Not Found", MsgBoxStyle.Critical, "Communication Error")
                Meter_Connected = False
        End Select
        'If Not MSComm1.IsOpen And Not Meter_Connected = False Then
        '    MSComm1.Open()
        '    Meter_Connected = True
        'End If
    End Sub
    Private Sub MSComm1_DataReceived(ByVal Sender As Object, ByVal e As System.EventArgs)
        Select Case instid

            Case 22
                If MSComm1.IsOpen Then
                    'Threading.Thread.Sleep(2000)
                    'mscomdata = MSComm1.ReadTo("$")
                    mscomdata = MSComm1.ReadExisting
                    Threading.Thread.Sleep(2000)
                    If mscomdata.Length > 23 Then
                        data1 = mscomdata
                    Else
                        data1 = "10000000000000000000000000000000000000000"
                    End If
                End If
            Case 30
                Try
                    If MSComm1.IsOpen Then
                        'Threading.Thread.Sleep(2000)
                        'mscomdata = MSComm1.ReadTo("$")
                        Dim acqCount As Integer = 0
AcqAgain:
                        mscomdata = MSComm1.ReadExisting
                        Threading.Thread.Sleep(1000)
                        If mscomdata.Length > 23 Then
                            data1 = mscomdata
                        ElseIf mscomdata.Length >= 7 Then
                            data1 = mscomdata
                        Else
                            data1 = "10000000000000000000000000000000000000000"
                        End If
                        If acqCount <= 5 Then
                            If ResistanceCH1() = "" Then
                                acqCount += 1
                                GoTo AcqAgain
                            Else
                                Dim Result As String
                                Result = Replace(ResistanceCH1().Trim, " ", "", , , CompareMethod.Text).Replace(vbCrLf, "")
                                If Result <= 0 Then
                                    acqCount += 1
                                    GoTo AcqAgain
                                End If
                            End If
                        End If
                    End If
                Catch ex As Exception
                End Try
        End Select
    End Sub




#Region "Raytech"

    Public Property STATE() As String
        Get
            If Not data1 Is Nothing Then
                If data1.Length > 3 Then
                    state_chk = data1.Split(",")(0)
                    Return state_chk

                End If
            End If
        End Get
        Set(ByVal value As String)
            state_chk = value
        End Set
    End Property
    Private Sub raytechinit()
        hT_RAYTECH.Add("REMOTE0", "SETREMOTE 0")
        hT_RAYTECH.Add("REMOTE1", "SETREMOTE 1")
        hT_RAYTECH.Add("REMOTE2", "SETREMOTE 2")
        hT_RAYTECH.Add("Current", "SETIR")
        hT_RAYTECH.Add("START", "CSTART")
        hT_RAYTECH.Add("STOP", "CSTOP")
        hT_RAYTECH.Add("GETSTATE", "?GRES0")
        hT_RAYTECH.Add("GETRESULT", "?GRES1")
        hT_RAYTECH.Add("LOCAL", "SETLOCAL")
    End Sub

#End Region
    Public ReadOnly Property ResistanceCH1() As String
        Get
            If instid = 22 Then
                If data1.Length > 24 Then
                    If Not data1 Is Nothing Then
                        If Not data1.Substring(17, 7) = "00000" Then
                            Return IIf(data1.Substring(17, 7) = "", 0.0, data1.Substring(17, 7))
                        End If
                    End If
                End If
            ElseIf instid = 30 Then
                If Not data1 Is Nothing Then
                    If data1.Length >= 50 Then
                        Return IIf(data1.Split(",")(2) = "", 0.0, data1.Split(",")(2))
                    End If
                End If
            ElseIf instid = 34 Then
                If data1 = Nothing Then
                    Return ""
                Else
                    Return data1
                End If
            End If
        End Get

    End Property
    Public ReadOnly Property ResistanceCH2() As String
        Get
            If instid = 22 Then
                If data1.Length > 32 Then
                    If Not data1 Is Nothing Then
                        If Not data1.Substring(26, 7) = "00000" Then
                            Return IIf(data1.Substring(26, 7) = "", 0.0, data1.Substring(26, 7))
                        End If
                    End If
                End If
            ElseIf instid = 30 Then
                If Not data1 Is Nothing Then
                    If data1.Length >= 50 Then
                        Return IIf(data1.Split(",")(2) = "", 0.0, data1.Split(",")(2))
                    End If
                End If
            End If
        End Get

    End Property
    Public Sub senddata(ByVal msg As String, Optional ByVal _curr As String = "")
        Try
            If instid = 22 Then
                If Not msg = "" Then
                    If MSComm1.IsOpen = False Then
                        MSComm1.Open()
                    Else
                        MSComm1.Write(HT(msg))
                        If msg = "READDATA" Then
                            Threading.Thread.Sleep(1000)
                            data1 = MSComm1.ReadExisting
                        End If
                    End If
                End If
            ElseIf instid = 30 Then
                If Not msg = "" Then
                    If MSComm1.IsOpen = False Then
                        MSComm1.Open()
                    Else
                        If Not _curr = "" Then
                            MSComm1.Write(hT_RAYTECH(msg) & " " & _curr & vbCrLf)
                        Else
                            MSComm1.Write(Trim(hT_RAYTECH(msg)) & vbCrLf)
                        End If
                    End If
                End If
            ElseIf instid = 34 Then
                If objXWRM.IsConnected = False Then
                    Threading.Thread.Sleep(2000)
                    objXWRM.ConnectCon()
                End If
                If Not msg = "" Then
                    If objXWRM.IsConnected Then
                        If msg.Contains("SET_RANGE") Then
                            Dim msgarr() As String
                            msgarr = _curr.Split("-")
                            objXWRM.SetTestMode(AccessXWRM.enTestMode.NORMAL)
                            Threading.Thread.Sleep(2000)
                            If objXWRM.IsTestOn = False Then
                                Select Case msgarr(0)
                                    Case "100mA"
                                        objXWRM.SetCurrent(AccessXWRM.enCurrent.C100mA)
                                    Case "10A"
                                        objXWRM.SetCurrent(AccessXWRM.enCurrent.C10A)
                                    Case "10mA"
                                        objXWRM.SetCurrent(AccessXWRM.enCurrent.C10mA)
                                    Case "1A"
                                        objXWRM.SetCurrent(AccessXWRM.enCurrent.C1A)
                                End Select
                            End If

                            Threading.Thread.Sleep(2000)
                            If objXWRM.IsTestOn = False Then
                                Select Case msgarr(1)
                                    Case "2 Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R2)
                                    Case "20 Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R20)
                                    Case "200 Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R200)
                                    Case "2K Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R2K)
                                    Case "2m Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R2m)
                                    Case "20m Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R20m)
                                    Case "200m Ohm"
                                        objXWRM.SetCH1Range(AccessXWRM.enRangeCH1.R200m)
                                End Select
                            End If
                            Threading.Thread.Sleep(2000)
                            objXWRM.SetTestOn()
                            Threading.Thread.Sleep(3000)
                        ElseIf msg = "TRIGER" Then
                            If objXWRM.IsTestOn = False Then
                                Threading.Thread.Sleep(1000)
                                objXWRM.SetTestOn()
                            End If
                        ElseIf msg = "READDATA" Then
                            If objXWRM.IsTestOn Then
                                Threading.Thread.Sleep(1000)
                                objXWRM.GetLatestReading()
                                Threading.Thread.Sleep(500)
                                ''If objXWRM.RCH1_Measured.Contains(" kΩ") Then
                                ''    ''--Code added by Rohini on 232-March-2019 for conversion of Resistance ("kΩ") to ("Ω") 
                                ''    Dim RCH1_Measured As String = objXWRM.RCH1_Measured
                                ''    RCH1_Measured = RCH1_Measured.Substring(0, RCH1_Measured.Length - 3)
                                ''    RCH1_Measured = RCH1_Measured * 1000
                                ''    data1 = RCH1_Measured.Insert(RCH1_Measured.Length, " Ω")
                                ''    '0.4468 kΩ
                                ''ElseIf objXWRM.RCH1_Measured.Contains(" mΩ") Then
                                ''    ''--Code added by Rohini on 232-March-2019 for conversion of Resistance ("mΩ") to ("Ω") 
                                ''    Dim RCH1_Measured As String = objXWRM.RCH1_Measured
                                ''    RCH1_Measured = RCH1_Measured.Substring(0, RCH1_Measured.Length - 3)
                                ''    RCH1_Measured = RCH1_Measured / 1000
                                ''    data1 = RCH1_Measured.Insert(RCH1_Measured.Length, " Ω")
                                ''    '0.4468 mΩ
                                ''Else
                                ''    data1 = objXWRM.RCH1_Measured
                                ''End If
                                data1 = objXWRM.RCH1_Measured
                            End If

                        ElseIf msg = "STOP" Then
                            If objXWRM.IsTestOn Then
                                Threading.Thread.Sleep(1000)
                                objXWRM.SetTestOFF()
                                Threading.Thread.Sleep(1000)
                                objXWRM.DisconnectCon()
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MSComm1.Close()
        End Try
    End Sub
#Region "Sivananda"


    Public ReadOnly Property unit1() As String
        Get
            If data1.Length > 24 Then
                If Not data1 Is Nothing Then
                    If Not data1.Substring(24, 2) = "00000" Then
                        Return IIf(data1.Substring(24, 2) = "", "N", data1.Substring(24, 2))
                    End If
                End If
            End If
        End Get

    End Property
    Public ReadOnly Property unit2() As String
        Get
            If data1.Length > 24 Then
                If Not data1 Is Nothing Then
                    If Not data1.Substring(33, 2) = "00000" Then
                        Return IIf(data1.Substring(33, 2) = "", "N", data1.Substring(33, 2))
                    End If
                End If
            End If
        End Get

    End Property
    Private Sub Init()
        HT.Add("ACK", "#EF0101AA65FE$")
        HT.Add("START", "#EF0301AA63FE$")
        HT.Add("5A2mE", "#EF0202070402FF$")
        HT.Add("5A2mE2mE", "#EF0202770492FE$")
        HT.Add("10A2mE", "#EF0202070501FF$")
        HT.Add("10A2mE2mE", "#EF0202770591FE$")
        HT.Add("10mA200E", "#EF020202010AFF$")
        HT.Add("10mA2k200m", "#EF02021201FAFE$")
        HT.Add("100mA200E20E", "#EF02022302E8FE$")
        HT.Add("1A20E2E", "#EF02023403D6FE$")
        HT.Add("5A20E2E", "#EF02023404D5FE$")
        HT.Add("5A2E200mE", "#EF02024504C4FE$")
        HT.Add("5A2E20mE", "#EF02024604C3FE$")
        HT.Add("5A2E2mE", "#EF0202070402FF$")
        HT.Add("5A200mE20mE", "#EF02025604B3FE$")
        HT.Add("5A200mE2mE", "#EF02025704B2FE$")
        HT.Add("5A20mE2mE", "#EF02026704A2FE$")
        HT.Add("10A2E200mE", "#EF02024505C3FE$")
        HT.Add("10A2E20E", "#EF02024605C2FE$")
        HT.Add("10A2E2mE", "#EF02024705C1FE$")
        HT.Add("10A200mE20mE", "#EF02025605B2FE$")
        HT.Add("10A200mE2mE", "#EF02025705B1FE$")
        HT.Add("10A20mE2mE", "#EF02026705A1FE$")
        HT.Add("100mA20E", "#EF0202030208FF$")
        HT.Add("1A2E", "#EF0202040306FF$")
        HT.Add("10mA2K", "#EF020201010BFF$")
        HT.Add("10mA2K2K", "#EF02021101FBFE$")
        HT.Add("100mA200E", "#EF0202020209FF$")
        HT.Add("100mA200E200E", "#EF02022202E9FE$")
        HT.Add("1A20E", "#EF0202030307FF$")
        HT.Add("1A20E20E", "#EF02023303D7FE$")
        HT.Add("5A20E", "#EF0202030406FF$")
        HT.Add("5A20E20E", "#EF02023304D6FE$")
        HT.Add("5A2E", "#EF0202040405FF$")
        HT.Add("5A2E2E", "#EF02024404C5FE$")
        HT.Add("10A2E", "#EF0202040504FF$")
        HT.Add("10A2E2E", "#EF02024405C4FE$")
        HT.Add("5A200mE", "#EF0202050404FF$")
        HT.Add("5A200mE200mE", "#EF02025504B4FE$")
        HT.Add("10A200mE", "#EF0202050503FF$")
        HT.Add("10A200mE200mE", "#EF02025505B3FE$")
        HT.Add("5A20mE", "#EF0202060403FF$")
        HT.Add("5A20mE20mE", "#EF02026604A3FE$")
        HT.Add("10A20mE", "#EF02026604A3FE$")
        HT.Add("10A20mE20mE", "#EF02026605A2FE$")
        HT.Add("STOP", "#EF050155B6FE$")
        HT.Add("READDATA", "#EF0401AA62FE$")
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
#End Region
End Class

