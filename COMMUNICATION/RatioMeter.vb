Imports System.Data
Imports System.IO
Imports System.IO.Ports
Imports Microsoft.Data.SqlClient
Imports System.Threading
Imports System.Text.RegularExpressions
Imports System.Windows.Forms

Public Class RatioMeter
    Dim Uphase, Vphase, Wphase As String
    Public VectorGroup_msg As String = ""
    Dim tapno As New Hashtable
    Dim str As String
    Dim varvalue As String
    Dim StrSql As String
    Dim ht As New HashSet(Of String())
    Dim str1 As String
    Dim phase As String
    Dim unit As String
    Dim channel As String
    Dim MSComData As String
    Dim MData As Double
    Public FlagDel As Boolean
    Public a_byteArray() As Char = New Char(100) {}
    Private m_lPower2(0 To 31) As Long
    Dim vara(1690) As Byte
    Dim bytereaded As Integer = 0
    Dim dt As New DataTable
    Public MSComm1 As New SerialPort() '"Com4", 19200, Parity.None, 8, StopBits.One)
    Dim data1 As String
    Dim polarityflag As Boolean = False
    Public Meter_Connected_ratio As Boolean = True
    Dim send_msg As String
    Dim instid As Integer
    Dim vec As String
    ''code by rahul pawar
    '' <param name="USBAddress">Only For WT3000 Meter </param>
    Dim DTSettings As DataTable

    Dim bytesVec() As Byte = {&HF0, &H3, &H0, &H0}
    ''END OF COde

    Dim bytes5() As Byte = {&HF0, &H8, &H8, &H8}


    Dim bytes() As Byte = {&HF3, &H0, &H0, &H0}  ''---Data Send to PC
    Dim bytesSendId() As Byte = {&HF0, &H0, &H1, &H2}  ''--Ask to send meter id
    Dim bytesStartTest() As Byte = {&HF0, &H1, &H0, &H1}  ''--Start Auto Test
    Dim bytesStopTest() As Byte = {&HF0, &H1, &H0, &H0}   ''--Stop Auto Test
    'New development for Detection and selection
    Dim bytesVgSelect() As Byte = {&HF0, &H5, &H0, &H1}  ''---Set VG Selection
    Dim bytesVgDetect() As Byte = {&HF0, &H5, &H0, &H2}  ''---Set Vg Detection 
    Dim bytesDTSendPc() As Byte = {&HF0, &H8, &H0, &H0}  ''---Data Send to PC With Ack Byte First
    ''END OF COde
    Dim workcompleted As Boolean = False
    Dim flagdetection As Boolean = False
    Dim flagselection As Boolean = False
    Dim vector As String = "00.023"
    Dim VgMeter As Integer
    Dim HexVgMeter As String = Nothing

    ''END

    Public Sub New(ByVal _con1 As Microsoft.Data.SqlClient.SqlConnection)
        Try
            '  InitRatio()
            VECGP()
            con1 = _con1
            Dim DTSettings As DataTable = GetDataTable("select * from auto inner join instrument on auto.instid=instrument.id left outer join setting on setting.srid = AUTO.SRID where pcname='" + Environment.MachineName + "' and instrumenttype='RO'")
            instid = DTSettings.Rows(0)("instid")
            Select Case DTSettings.Rows(0)("instid")
                Case 23
                    InitRatio()
                    MSComm1.PortName = DTSettings.Rows(0)("id")
                    MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                    MSComm1.Parity = DTSettings.Rows(0)("parity")
                    MSComm1.DataBits = DTSettings.Rows(0)("databit")
                    MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                    MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                Case 28
                    InitRatio()
                    MSComm1.PortName = DTSettings.Rows(0)("id")
                    MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                    MSComm1.Parity = DTSettings.Rows(0)("parity")
                    MSComm1.DataBits = DTSettings.Rows(0)("databit")
                    MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                    MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                    AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
                Case 33
                    AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
                Case 31
                    '[ initraytech()
                    MSComm1.PortName = DTSettings.Rows(0)("id")
                    MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                    MSComm1.Parity = DTSettings.Rows(0)("parity")
                    MSComm1.DataBits = DTSettings.Rows(0)("databit")
                    MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                    MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                    MSComm1.DtrEnable = True
                    MSComm1.RtsEnable = True
                    AddHandler MSComm1.DataReceived, AddressOf MSComm1_DataReceived
                Case 35
                    If DTSettings.Rows(0)("port") = "RS-232" Then

                        MSComm1.PortName = DTSettings.Rows(0)("id")
                        MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                        MSComm1.Parity = DTSettings.Rows(0)("parity")
                        MSComm1.DataBits = DTSettings.Rows(0)("databit")
                        MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                        MSComm1.RtsEnable = False
                        MSComm1.Open()
                    Else
                        MsgBox("Please Check instrument settings")
                    End If
                Case 47
                    MSComm1.PortName = DTSettings.Rows(0)("id")
                    MSComm1.BaudRate = DTSettings.Rows(0)("baudrate")
                    MSComm1.Parity = DTSettings.Rows(0)("parity")
                    MSComm1.DataBits = DTSettings.Rows(0)("databit")
                    MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                    MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                    MSComm1.ReadBufferSize = 4096
                Case Else
                    MsgBox("Meter Not Found", MsgBoxStyle.Critical, "Communication Error")
                    Meter_Connected_ratio = False
            End Select
            If Not MSComm1.IsOpen And Not Meter_Connected_ratio = False Then
                Meter_Connected_ratio = True
                MSComm1.Open()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            Meter_Connected_ratio = False
        End Try
    End Sub

    Dim HTRatio As New Hashtable
    Public Sub InitRatio()
        HTRatio.Clear()
        HTRatio.Add("Ph0", "1")
        HTRatio.Add("Ph6", "2")
        HTRatio.Add("Yy0", "3")
        HTRatio.Add("Yy6", "4")
        HTRatio.Add("Yyn0", "5")
        HTRatio.Add("Yyn6", "6")
        HTRatio.Add("YNy0", "7")
        HTRatio.Add("YNy6", "8")
        HTRatio.Add("YNyn0", "9")
        HTRatio.Add("YNyn6", "A")
        HTRatio.Add("Dy1", "B")
        HTRatio.Add("Dy7", "C")
        HTRatio.Add("Dy3", "D")
        HTRatio.Add("Dy9", "E")
        HTRatio.Add("Dy5", "F")
        HTRatio.Add("Dy11", "10")
        HTRatio.Add("Dyn1", "11")
        HTRatio.Add("Dyn7", "12")
        HTRatio.Add("DYn3", "13")
        HTRatio.Add("Dyn9", "14")
        HTRatio.Add("Dyn5", "15")
        HTRatio.Add("Dyn11", "16")
        HTRatio.Add("Yd1", "17")
        HTRatio.Add("Yd7", "18")
        HTRatio.Add("Yd5", "19")
        HTRatio.Add("Yd11", "1A")
        HTRatio.Add("YNd1", "1B")
        HTRatio.Add("YNd7", "1C")
        HTRatio.Add("YNd5", "1D")
        HTRatio.Add("YNd11", "1E")
        HTRatio.Add("Dd0", "1F")
        HTRatio.Add("Dd6", "20")
        HTRatio.Add("Dd2", "21")
        HTRatio.Add("Dd8", "22")
        HTRatio.Add("Dd4", "23")
        HTRatio.Add("Dd10", "24")
    End Sub

    Dim HTVG As New Hashtable
    Private Sub VECGP()
        HTVG.Clear()
        HTVG.Add("1", "Ph0")
        HTVG.Add("2", "Ph6")
        HTVG.Add("3", "Yy0")
        HTVG.Add("4", "Yy6")
        HTVG.Add("5", "Yyn0")
        HTVG.Add("6", "Yyn6")
        HTVG.Add("7", "YNy0")
        HTVG.Add("8", "YNy6")
        HTVG.Add("9", "YNyn0")
        HTVG.Add("A", "YNyn6")
        HTVG.Add("B", "Dy1")
        HTVG.Add("C", "Dy7")
        HTVG.Add("D", "Dy3")
        HTVG.Add("E", "Dy9")
        HTVG.Add("F", "Dy5")
        HTVG.Add("10", "Dy11")
        HTVG.Add("11", "Dyn1")
        HTVG.Add("12", "Dyn7")
        HTVG.Add("13", "DYn3")
        HTVG.Add("14", "Dyn9")
        HTVG.Add("15", "Dyn5")
        HTVG.Add("16", "Dyn11")
        HTVG.Add("17", "Yd1")
        HTVG.Add("18", "Yd7")
        HTVG.Add("19", "Yd5")
        HTVG.Add("1A", "Yd11")
        HTVG.Add("1B", "YNd1")
        HTVG.Add("1C", "YNd7")
        HTVG.Add("1D", "YNd5")
        HTVG.Add("1E", "YNd11")
        HTVG.Add("1F", "Dd0")
        HTVG.Add("20", "Dd6")
        HTVG.Add("21", "Dd2")
        HTVG.Add("22", "Dd8")
        HTVG.Add("23", "Dd4")
        HTVG.Add("24", "Dd10")

    End Sub

    Public Sub InitRatioDetection()
        HTVectorD.Clear()
        HTVectorD.Add("1Ph", "1")
        HTVectorD.Add("Yy", "2")
        HTVectorD.Add("Yyn", "3")
        HTVectorD.Add("Yny", "4")
        HTVectorD.Add("Ynyn", "5")
        HTVectorD.Add("Dy", "6")
        HTVectorD.Add("Dyn", "7")
        HTVectorD.Add("Yd", "8")
        HTVectorD.Add("Ynd", "9")
        HTVectorD.Add("Dd", "10")
    End Sub

    Public Sub senddata1(msg As String, ByVal VectorGrp As String, ByVal AutoDetection As Boolean)

        Dim vecint As String
        Dim VectorGrpFound As String
        Dim VectorGrpDetected As String
        If AutoDetection = True Then
            InitRatioDetection()
            VECGP()
            '  MSComm1.Write(bytesStartTest, 0, bytesStartTest.Length)
            Threading.Thread.Sleep(2000)
            MSComm1.Write(bytesVgDetect, 0, bytesVgDetect.Length)

            Threading.Thread.Sleep(2000)   ''--5000 by 2000 replaced
            Dim flagstr As String
            If VectorGrp.Contains("Ph") Then   ''--For Single
                VectorGrpFound = "1Ph"
            Else
                VectorGrpFound = Regex.Replace(VectorGrp, "[\d-]", "")
            End If
            vecint = HTVectorD(VectorGrpFound)
            flagstr = "&H" & vecint

            Dim bytesVecDet() As Byte = {&HF0, &H2, &H0, flagstr}
            MSComm1.Write(bytesVecDet, 0, bytesVecDet.Length)
            Threading.Thread.Sleep(2000)

            Dim bytesVec() As Byte = {&HF0, &H4, &H0, flagstr}
            MSComm1.Write(bytesVec, 0, bytesVec.Length)
            Threading.Thread.Sleep(2000)

            ''If detectdata = False Then

            ''    ''--Start ReadData Code on 19062019

            ''    MSComm1.Write(bytes, 0, bytes.Length)
            ''    Threading.Thread.Sleep(6000)
            ''    Dim MSComDataMeter As String
            ''    MSComDataMeter = MSComm1.ReadExisting
            ''    Threading.Thread.Sleep(2000)
            ''    If MSComDataMeter = "" Then
            ''        Exit Sub
            ''    End If
            ''    vector = MSComDataMeter.Split(",")(9).Substring(6, 6).ToString()
            ''    VgMeter = vector.Split(".")(1)
            ''    'convert into hexadecimal 
            ''    HexVgMeter = Hex(VgMeter)

            ''    ''--End ReadData Code on 19062019

            ''    VectorGrpDetected = HTVG(HexVgMeter)

            ''    Threading.Thread.Sleep(2000)
            ''    detectdata = True
            ''    '  GoTo dattrue
            ''End If

        Else

            ''--Commented As Said By Project Team because, without reading data directly Write VectorGroup From Software in Manual Selection.

            '' ''--Start ReadData Code on 19062019
            ''MSComm1.Write(bytes, 0, bytes.Length)
            ''Threading.Thread.Sleep(5000)
            ''Dim MSComDataMeter As String
            ''MSComDataMeter = MSComm1.ReadExisting
            ''Threading.Thread.Sleep(2000)
            ''If MSComDataMeter = "" Then
            ''    Exit Sub
            ''End If
            ''vector = MSComDataMeter.Split(",")(9).Substring(6, 6).ToString()
            ''VgMeter = vector.Split(".")(1)
            ' ''convert into hexadecimal 
            ''HexVgMeter = Hex(VgMeter)

            '' ''--End ReadData Code on 19062019


            MSComm1.Write(bytesVgSelect, 0, bytesVgSelect.Length)
            InitRatio()
            Threading.Thread.Sleep(2000)


            vecint = HTRatio(VectorGrp)

            Dim flagstr As String
            flagstr = "&H" & vecint

            Dim bytesVec() As Byte = {&HF0, &H3, &H0, flagstr}

            MSComm1.Write(bytesVec, 0, bytesVec.Length)
            Threading.Thread.Sleep(2000)

        End If

        If AutoDetection = True Then
            MSComm1.Write(bytesStartTest, 0, bytesStartTest.Length)
        Else
            MSComm1.Write(bytesStartTest, 0, bytesStartTest.Length)
        End If



        Threading.Thread.Sleep(3000)

        stron = MSComm1.ReadExisting

        If stron = "ACKACKACK" Or str = "ACKACKACKACK" Or ((stron = "ACK") And AutoDetection = True) Then
            'MsgBox("Meter is On")
            ''-- stron = "ACKACKACK"   for  And AutoDetection = False
            ''-- stron = "ACKACKACKACK"  for  And AutoDetection = True
        End If


        Do
            Application.DoEvents()   '---Added on 21-10-2021
            If stron = "ACKACKACK" Or stron = "ACKACKACKACK" Or ((stron = "ACK") And AutoDetection = True) Then
                Threading.Thread.Sleep(3000)
                MSComm1.Write(bytes, 0, bytes.Length)

                Do
                    Application.DoEvents()   '---Added on 21-10-2021
                    Threading.Thread.Sleep(1000)
                    tempstr = MSComm1.ReadExisting

                    If tempstr = "ACK1" Then   ''---"Test Completed Successfully"

                        Threading.Thread.Sleep(2000)
                        MSComm1.Write(bytes, 0, bytes.Length)
                        Threading.Thread.Sleep(3000)

                        MSComData = MSComm1.ReadExisting
                        If AutoDetection = True Then    ''--For Auto selection

                            ''--Start ReadData Code on 19062019
                            vector = MSComData.Split(",")(9).Substring(6, 6).ToString()
                            VgMeter = vector.Split(".")(1)
                            'convert into hexadecimal 
                            HexVgMeter = Hex(VgMeter)
                            ''--End ReadData Code on 19062019
                            VectorGrpDetected = HTVG(HexVgMeter)
                            Threading.Thread.Sleep(2000)

                            If (HexVgMeter = vecint) Or (VectorGrp = VectorGrpDetected) Then
                                If VectorGrp = "Ph0" Then   ''--For Single
                                    MsgBox("Substractive Polarily is detected.")
                                    VectorGroup_msg = "Substractive Polarily detected."
                                ElseIf VectorGrp = "Ph6" Then   ''--For Single
                                    MsgBox("Additive Polarily is detected.")
                                    VectorGroup_msg = "Additive Polarily detected."
                                Else
                                    MsgBox("Vectorgroup " & VectorGrp & " is Found & Confirmed.")
                                    VectorGroup_msg = VectorGrp & " " & "Vectorgroup Found & Confirmed."
                                End If
                            Else
                                If VectorGrp = "Ph0" Then   ''--For Single
                                    MsgBox("Substractive Polarily is detected.")
                                    VectorGroup_msg = "Substractive Polarily detected."
                                ElseIf VectorGrp = "Ph6" Then   ''--For Single
                                    MsgBox("Additive Polarily is detected.")
                                    VectorGroup_msg = "Additive Polarily detected."
                                Else
                                    VectorGroup_msg = VectorGrp & "Vectorgroup Not Found."
                                    If MsgBox("Vectorgroup " & VectorGrp & " is Not Found. Vectorgroup " & VectorGrpDetected & " is Detected. Are you continue Ratio Test?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Save") = MsgBoxResult.No Then
                                        VectorGroup_msg = VectorGrp & " " & "Vectorgroup Not Found."
                                        Exit Sub
                                    End If
                                End If
                            End If
                        Else

                            ''--For mannual selection
                            If VectorGrp = "Ph0" Then   ''--For Single
                                MsgBox("Substractive Polarily is detected.")
                                VectorGroup_msg = "Substractive Polarily detected."
                            ElseIf VectorGrp = "Ph6" Then   ''--For Single
                                MsgBox("Additive Polarily is detected.")
                                VectorGroup_msg = "Additive Polarily detected."
                            Else
                                MsgBox("Vectorgroup " & VectorGrp & " is Found & Confirmed.")
                                VectorGroup_msg = VectorGrp & " " & "Vectorgroup Found & Confirmed."
                            End If
                        End If

                        Console.ReadLine()

                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK2" Then

                        MsgBox("Hook up Error")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK3" Then

                        MsgBox("Test is Intrupted due to wrong selection of vector group Please select  right vector group ")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK4" Then

                        MsgBox("HV Over Load (HV More than 60V) ")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK5" Then

                        MsgBox(" LV Over Load (LV More than 60V)  ")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK6" Then

                        MsgBox(" HV LOW (Below Than 40V ) ")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK7" Then

                        MsgBox("HV Excitation Current OL (Current More Than 200mA) ")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    ElseIf tempstr = "ACK8" Then

                        MsgBox("Test Off by Pressing Test On/OFF Switch in  VTRM ")
                        MSComm1.Close()
                        flagstop = True
                        GoTo flag
                    End If
                Loop Until tempstr = "ACK1"
            End If
        Loop Until (stron = "ACKACKACK" Or stron = "ACKACKACKACK" Or ((stron = "ACK") And AutoDetection = True)) And flagstop = False

flag:
        If tempstr = "ACK1" Then
            MSComm1.Close()
            flagstop = True
        End If
    End Sub

#Region "Other Functions Related to calculations"

    Public Sub senddata(ByVal msg As String, Optional ByVal _values As String = "")
        If MSComm1.IsOpen Then
            If instid = 31 Then
                If _values = "" Then
                    MSComm1.Write(HTRatio(msg) & vbCrLf)
                Else
                    If msg = "SETTRAFO" Or msg = "TAPNO" Then
                        MSComm1.Write(HTRatio(msg) & " " & _values & vbCrLf)
                    Else
                        MSComm1.Write(HTRatio(msg) & _values & vbCrLf)
                    End If
                End If
                If msg = "GETDATA" Then
                    Thread.Sleep(500)
                    data1 = MSComm1.ReadExisting
                End If
            Else
                If MSComm1.IsOpen Then
                    send_msg = msg
                    MSComm1.Write(HTRatio(msg))
                    If msg = "ACTION" Then
                        Thread.Sleep(500)
                        data1 = MSComm1.ReadExisting
                    ElseIf msg = "READVG" Then
                        Thread.Sleep(500)
                        data1 = MSComm1.ReadTo("$")
                    End If
                End If
            End If
        End If
    End Sub

    Dim i As Integer
    Dim mscom(39) As Byte
    Public ReadOnly Property Phase_name() As String
        Get
            If Not data1 Is Nothing Then
                If data1.Length <= 40 Then
                    If data1.Split(",")(0) = "MH" Then
                        vec = data1.Split(",")(2) & data1.Split(",")(3) & data1.Split(",")(4)
                    End If
                    Return data1.Split(",")(0)

                End If
            End If
        End Get
    End Property
    Public Sub MSComm1_DataReceived(ByVal Sender As Object, ByVal e As System.EventArgs)
        Try
            If instid = 22 Then
                If MSComm1.IsOpen Then
                    Thread.Sleep(1000)
                    If MSComm1.IsOpen Then
                        MSComData = MSComm1.ReadTo("$")
                    End If
                    Thread.Sleep(1000)
                    data1 = MSComData
                End If
            ElseIf instid = 28 Then
                If MSComm1.IsOpen Then
                    Thread.Sleep(1000)
                    If MSComm1.IsOpen Then
                        MSComData = MSComm1.ReadTo("$")
                    End If
                    Thread.Sleep(1000)
                    data1 = MSComData

                End If

            ElseIf instid = 31 Then
                Thread.Sleep(200)
                data1 = IIf(MSComm1.IsOpen, MSComm1.ReadLine, "")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Function getdata() As String
        Return MSComData
    End Function

    'Public Sub InitRatioVector()
    '    HTVectorgroup.Add("Ph0", "1")
    '    HTVectorgroup.Add("Ph6", "2")
    '    HTVectorgroup.Add("Yy0", "3")
    '    HTVectorgroup.Add("Yy6", "4")
    '    HTVectorgroup.Add("Yyn0", "5")
    '    HTVectorgroup.Add("Yyn6", "6")
    '    HTVectorgroup.Add("YNy0", "7")
    '    HTVectorgroup.Add("YNy6", "8")
    '    HTVectorgroup.Add("YNyn0", "9")
    '    HTVectorgroup.Add("YNyn6", "10")
    '    HTVectorgroup.Add("Dy1", "11")
    '    HTVectorgroup.Add("Dy7", "12")
    '    HTVectorgroup.Add("Dy3", "D")
    '    HTVectorgroup.Add("Dy9", "E")
    '    HTVectorgroup.Add("Dy5", "15")
    '    HTVectorgroup.Add("Dy11", "16")
    '    HTVectorgroup.Add("Dyn1", "17")
    '    HTVectorgroup.Add("Dyn7", "18")
    '    HTVectorgroup.Add("DYn3", "19")
    '    HTVectorgroup.Add("Dyn9", "14")
    '    HTVectorgroup.Add("Dyn5", "21")
    '    HTVectorgroup.Add("Dyn11", "22")
    '    HTVectorgroup.Add("Yd1", "23")
    '    HTVectorgroup.Add("Yd7", "24")
    '    HTVectorgroup.Add("Yd5", "25")
    '    HTVectorgroup.Add("Yd11", "26")
    '    HTVectorgroup.Add("Ynd1", "27")
    '    HTVectorgroup.Add("Ynd7", "28")
    '    HTVectorgroup.Add("Ynd5", "29")
    '    HTVectorgroup.Add("Ynd11", "30")
    '    HTVectorgroup.Add("Dd0", "31")
    '    HTVectorgroup.Add("Dd6", "32")
    '    HTVectorgroup.Add("Dd2", "33")
    '    HTVectorgroup.Add("Dd8", "34")
    '    HTVectorgroup.Add("Dd4", "35")
    '    HTVectorgroup.Add("Dd10", "36")
    'End Sub

    Public ReadOnly Property V_Group() As String
        Get

            If Not vec Is Nothing Then
                If Not vec = "" Then
                    Return vec
                End If
            End If
        End Get
    End Property

    Public Property Voltage() As String
        Get
            If Not data1 Is Nothing Then
                If data1.Length > 24 Then
                    If Not data1.Substring(11, 5) = "00000" Then
                        Return data1.Substring(11, 5)
                    End If
                End If
            End If
        End Get
        Set(ByVal value As String)
            data1 = value
        End Set
    End Property

    Public Property UVoltage() As String
        Get
            Select Case instid
                Case 31
                    If Not data1 Is Nothing Then
                        If data1.Length >= 32 Then
                            If data1.Split(",")(0) = "MA" Then
                                Return data1.Split(",")(1)
                            End If
                        End If
                    End If
                Case 47
                    If Not MSComData Is Nothing Then
                        If MSComData.Length >= 32 Then
                            Return MSComData.Split(",")(0).Substring(10, 6).ToString
                        End If
                    End If
                Case Else
                    If send_msg = "ACTION" Then
                        If Not data1 Is Nothing Then
                            If data1.Length > 30 Then
                                If Not data1.Substring(24, 6) = "00000" Then
                                    Return data1.Substring(24, 6)
                                End If
                            End If
                        End If
                    End If
            End Select
        End Get
        Set(ByVal value As String)
            data1 = value
        End Set
    End Property

    Public Property VVoltage() As String
        Get
            Select Case instid
                Case 31
                    If Not data1 Is Nothing Then
                        If data1.Length >= 32 Then
                            If data1.Split(",")(0) = "MB" Then
                                Return data1.Split(",")(1)
                            End If
                        End If
                    End If
                Case 47
                    If Not MSComData Is Nothing Then
                        If MSComData.Length >= 32 Then
                            Return MSComData.Split(",")(1).Substring(4, 6).ToString
                        End If
                    End If
                Case Else
                    If send_msg = "ACTION" Then
                        If Not data1 Is Nothing Then
                            If data1.Length > 47 Then
                                If Not data1.Substring(41, 6) = "00000" Then
                                    Return data1.Substring(41, 6)
                                End If
                            End If
                        End If
                    End If
            End Select
        End Get
        Set(ByVal value As String)
            data1 = value
        End Set
    End Property

    Public Property WVoltage() As String
        Get
            Select Case instid
                Case 31
                    If Not data1 Is Nothing Then
                        If data1.Length >= 31 Then
                            If data1.Split(",")(0) = "MC" Then
                                Return data1.Split(",")(1)
                            End If
                        End If
                    End If
                Case 47
                    If Not MSComData Is Nothing Then
                        If MSComData.Length >= 32 Then
                            'If MSComData.Split(",")(0) = "MA" Then
                            Return MSComData.Split(",")(2).Substring(4, 6).ToString
                            ' End If
                        End If
                    End If
                Case Else
                    If send_msg = "ACTION" Then
                        If Not data1 Is Nothing Then
                            If data1.Length > 63 Then
                                If Not data1.Substring(58, 6) = "00000" Then
                                    Return data1.Substring(58, 6)
                                End If
                            End If
                        End If
                    End If
            End Select
        End Get
        Set(ByVal value As String)
            data1 = value
        End Set
    End Property

    Public Property VG() As String
        Get
            If Not data1 Is Nothing Then
                If data1.Length < 16 Then
                    If Not data1.Substring(6, 1) = "00000" Then
                        If data1.Substring(6, 1) = "2" Then
                            Return HTVG(data1.Substring(9, 2))
                        End If
                    End If
                End If
            End If
        End Get
        Set(ByVal value As String)
            data1 = value
        End Set
    End Property

    'Public Property Polarity() As Boolean
    '    Get
    '        Return polarityflag
    '    End Get
    '    Set(ByVal value As Boolean)
    '        polarityflag = value
    '    End Set
    'End Property

    ''Public Sub InitRatio()
    ''    HTRatio.Add("ACK", "#CD0101AA87FE$")
    ''    HTRatio.Add("START", "#CD0301AA85FE$")
    ''    HTRatio.Add("POLCHNG", "#CD0601AA82FE$")
    ''    HTRatio.Add("AUTO48V", "#CD020720028400010155002DFE$")
    ''    HTRatio.Add("AUTO4.8V", "#CD020720018400010155002EFE$")
    ''    HTRatio.Add("Dyn1148V", "#CD0207200284000101AA10C8FD$")
    ''    HTRatio.Add("Dyn114.8V", "#CD0207200184000101AA10C9FD$")
    ''    HTRatio.Add("Dyn148V", "#CD0207200284000101AA07D1FD$")
    ''    HTRatio.Add("Dyn14.8V", "#CD0207200184000101AA07D2FD$")
    ''    HTRatio.Add("READVG", "#CD0701AA81FE$")
    ''    HTRatio.Add("TAP", "#CD08025501D3FE$")
    ''    HTRatio.Add("ACTION", "#CD0901AA7FFE$")
    ''    HTRatio.Add("STOP", "#CD050155D8FE$")
    ''    HTRatio.Add("READDATA", "#CD0401AA84FE$")
    ''End Sub

    'Function Datasend(ByVal flag As Integer, Optional ByVal reportno As String = "")
    '    Dim byte_array(1690) As Char
    '    If flag = 1 Then
    '        MSComm1.Write(Chr(&H61))
    '        Thread.Sleep(75)
    '        MSComm1.Write(Chr(&H0))
    '        Thread.Sleep(500)
    '        Return MSComm1.Read(a_byteArray, 0, 100)
    '    Else
    '        MSComm1.Write(Chr(&H62))
    '        Thread.Sleep(75)
    '        MSComm1.Write(Chr("&H" + reportno))
    '        Thread.Sleep(1000)
    '        MSComm1.Read(byte_array, 0, 1690)
    '        'Return RatioData(byte_array)
    '    End If
    'End Function
    'Private Sub initraytech()
    '    HTRatio.Add("REMOTE", "RM")
    '    HTRatio.Add("START", "MF,1")
    '    HTRatio.Add("STARTA", "MA,1")
    '    HTRatio.Add("STARTB", "MB,1")
    '    HTRatio.Add("STARTC", "MC,1")
    '    HTRatio.Add("LOCAL", "SL")
    '    HTRatio.Add("GETDATA", "?TM")
    '    HTRatio.Add("SETTRAFO", "STT")
    '    HTRatio.Add("SETVOL", "SR 3")
    '    HTRatio.Add("TAPNO", "TS")
    '    HTRatio.Add("VectorGroup", "?STV")
    'End Sub

    Public Sub RatioRaytek()
        Dim Strarr() As String
        Dim StrData As String = "'"
        Dim ByteArry(1690) As Char
        Dim strsql As String = ""
        MSComm1.Write("?TM" & Chr(13))
        Do
            'System.windows.application.doevents()
            StrData &= MSComm1.Read(ByteArry, 0, 1690)
        Loop Until InStr(StrData, Chr(10)) > 0
        Strarr = Split(StrData, ",")
        strsql = "delete from ResMeterMaster;insert into ResMeterMaster(u,v,w) values('" & Strarr(2) & "','" & Strarr(5) & "','" & Strarr(8) & "')"
        UpdateData(strsql)


    End Sub
    Dim varvalue1 As String
    Public Function GetTapNo(ByVal arry_tap() As Byte)
        For i = 40 To 1690 Step 55
            tapno.Add(i, arry_tap(i))
        Next
        Return tapno
    End Function

    Public Function RatioData(ByVal array_data() As Byte)
        Dim varel2(5), temp1, temp3 As String
        Dim temp2 As Long
        Dim temp4, m As Integer
        For i = 0 To 1690 'Len(array_data)
            varvalue1 = varvalue1 & " " & array_data(i)
        Next
        tapno.Clear()
        GetTapNo(array_data)
        For m = 45 To 1690 Step 55
            For l = m To m + 11 Step 4
                temp1 = splitbit(Val(array_data(l))) & splitbit(Val(array_data(l + 1))) & splitbit(Val(array_data(l + 2))) & splitbit(Val(array_data(l + 3)))
                temp2 = Val(btod(temp1))
                temp3 = LShift(temp2, 20)

                temp4 = temp2 And &HFFFFF
                For j = 0 To 4
                    varel2(j) = LShift(temp4, (4 - j) * 4) And &HF
                Next
                For k = 0 To 4
                    varvalue += varel2(k)
                Next
                If m = 45 Then
                    str = "delete from scanner;"
                End If
                If l = m Then
                    Uphase = Left(varvalue, temp3).ToString & "." & Right(varvalue, Val(varvalue.Length) - Val(temp3)).ToString
                ElseIf l = m + 4 Then
                    Vphase = Left(varvalue, temp3).ToString & "." & Right(varvalue, Val(varvalue.Length) - Val(temp3)).ToString
                Else
                    Wphase = Left(varvalue, temp3).ToString & "." & Right(varvalue, Val(varvalue.Length) - Val(temp3)).ToString
                End If
                temp1 = ""
                temp2 = 0
                temp3 = ""
                temp4 = 0
                varvalue = ""
            Next
            If Not tapno(m - 5) = 0 Then
                str += "insert into scanner (tapno,uphase,vphase,wphase) values('" & tapno(m - 5) & "','" & Uphase & "','" & Vphase & "','" & Wphase & "');"
            End If
        Next
        UpdateData(str)
        'If v > 0 And v <= 2 Then
        '    Combo2.ListIndex = Combo2.ListIndex + 1
        '    Call cmdAcquire_Click()
        'End If
        'If v = 3 Then
        '    Frame6.Visible = False
        'End If
        'v = v + 1
        'varb = ""
        Return str
    End Function
    Public Sub Init()
        m_lPower2(0) = &H1&
        m_lPower2(1) = &H2&
        m_lPower2(2) = &H4&
        m_lPower2(3) = &H8&
        m_lPower2(4) = &H10&
        m_lPower2(5) = &H20&
        m_lPower2(6) = &H40&
        m_lPower2(7) = &H80&
        m_lPower2(8) = &H100&
        m_lPower2(9) = &H200&
        m_lPower2(10) = &H400&
        m_lPower2(11) = &H800&
        m_lPower2(12) = &H1000&
        m_lPower2(13) = &H2000&
        m_lPower2(14) = &H4000&
        m_lPower2(15) = &H8000&
        m_lPower2(16) = &H10000
        m_lPower2(17) = &H20000
        m_lPower2(18) = &H40000
        m_lPower2(19) = &H80000
        m_lPower2(20) = &H100000
        m_lPower2(21) = &H200000
        m_lPower2(22) = &H400000
        m_lPower2(23) = &H800000
        m_lPower2(24) = &H1000000
        m_lPower2(25) = &H2000000
        m_lPower2(26) = &H4000000
        m_lPower2(27) = &H8000000
        m_lPower2(28) = &H10000000
        m_lPower2(29) = &H20000000
        m_lPower2(30) = &H40000000
        m_lPower2(31) = &H80000000
    End Sub
    Public Function LShift(ByVal lThis As Long, ByVal lBits As Long) As Long
        If (lBits <= 0) Then
            LShift = lThis
        ElseIf (lBits > 63) Then
            ' ... error ...
        ElseIf (lBits > 31) Then
            LShift = 0
        Else
            If (lThis And m_lPower2(31)) = m_lPower2(31) Then
                LShift = (lThis And &H7FFFFFFF) \ m_lPower2(lBits) Or m_lPower2(31 - lBits)
            Else
                LShift = lThis \ m_lPower2(lBits)
            End If
        End If
    End Function
    'Public Sub senddata(ByVal msg As String)
    '    If MSComm1.IsOpen Then
    '        send_msg = msg
    '        MSComm1.Write(HTRatio(msg))
    '        If msg = "ACTION" Then
    '            Thread.Sleep(500)
    '            data1 = MSComm1.ReadExisting
    '        ElseIf msg = "READVG" Then
    '            Thread.Sleep(500)
    '            data1 = MSComm1.ReadTo("$")
    '        End If
    '    End If
    'End Sub
    Public ReadOnly Property GETRatioData() As String
        Get
            If Not MSComData Is Nothing Then
                Return MSComData
            Else
                Return "0"
            End If
        End Get
    End Property

    Public Sub disconnect()
        Try
            ' MSComm1 = Nothing
            MSComm1.Close()
            ' tmctl.Finish(CommID)
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))    ''Added by Rohini on 4th April 2018.
            '   Module1.WriteLog(ex, "PowerAnalyser")  ''-- Added by neha on 19042018 for Maintaining Exception Log File
        End Try
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

#End Region

End Class

