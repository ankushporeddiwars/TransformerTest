Imports System.IO.Ports
Imports System.Text
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports ModbusTCP.Master
Imports ModbusTCP
Imports System.Threading

Public Class TempScanRadix
    Public MSComm1 As New SerialPort("Com3", 9600, Parity.None, 8, StopBits.One)
    Public plctemp As PLCEthernetReadWrite
    'Public datalogger As ETGEthernetReadWrite  ' ETGEthernetReadWrite not available in this project — field declared but unused
    Dim varinstid As Integer
    Dim DTSettings As DataTable
    Dim Temp_Logger As Master
    Public Temp_Connected As Boolean
    Private data() As Byte
    Public GP_Temp1, GP_Temp2, GP_Temp3, GP_Temp4, GP_Temp5, GP_Temp6, GP_Temp7, GP_Temp8, GP_Temp9, GP_Temp10, GP_Temp11, GP_Temp12, GP_Temp13, GP_Temp14, GP_Temp15, GP_Temp16, GP_Temp17, GP_Temp18, GP_Temp19, GP_Temp20 As Double
    Dim agelentGPIB As New GPIB_USB_HS_PL.NI488_2
    Dim TSR As TempScanRadix

    ''' <summary>
    ''' Primary constructor — auto-detects instrument from DB settings table.
    ''' Provide Port Name and Use default setting 9600,Parity.None, 8, StopBits.One
    ''' </summary>
    Public Sub New(ByVal _con1 As SqlConnection)
        Try
            con1 = _con1
            DTSettings = GetDataTable("select * from InstrumentSettings where InstrumentType in ('Temprature Scanner','PLC')")
            If DTSettings.Rows.Count > 0 Then
                varinstid = DTSettings.Rows(0)("Id")
                If varinstid = 55 Then
                    Try
                        If Temp_Logger Is Nothing Then
                            Temp_Logger = New Master(DTSettings.Rows(0)("id"), 502)
                            Temp_Connected = Temp_Logger.connected
                        End If
                    Catch ex As Exception
                        Temp_Connected = False
                        Module1.WriteLog(ex, "InsulationTester")
                    End Try
                ElseIf varinstid = 5 Then   ''---Radix & Massibus Using RS-485
                    If DTSettings.Rows(0)("ConnectionString") = "RS-485" Then
                        MSComm1.PortName = DTSettings.Rows(0)("id")
                        MSComm1.BaudRate = DTSettings.Rows(0)("BaudRate")
                        MSComm1.Parity = DTSettings.Rows(0)("Parity")
                        MSComm1.DataBits = DTSettings.Rows(0)("DataBits")
                        MSComm1.StopBits = DTSettings.Rows(0)("StopBits")
                        MSComm1.Handshake = Handshake.None
                    ElseIf DTSettings.Rows(0)("ConnectionString") = "Ethernet" Then
                        plctemp = New PLCEthernetReadWrite(DTSettings.Rows(0)("ComPort"), "502")
                    Else
                        MsgBox("Temperature Scanner Not Found Using " & DTSettings.Rows(0)("ConnectionString") & ".")
                        Exit Sub
                    End If
                Else
                    If DTSettings.Rows(0)("ConnectionString") = "RS-232" Then
                        MSComm1 = New SerialPort()
                        MSComm1.BaudRate = DTSettings.Rows(0)("BaudRate")
                        MSComm1.Parity = DTSettings.Rows(0)("parity")
                        MSComm1.DataBits = DTSettings.Rows(0)("DataBits")
                        MSComm1.StopBits = DTSettings.Rows(0)("stopbit")
                        MSComm1.Handshake = DTSettings.Rows(0)("con_cable")
                        MSComm1.PortName = DTSettings.Rows(0)("id")
                        MSComm1.ReadTimeout = 30000
                    Else
                        plctemp = New PLCEthernetReadWrite(DTSettings.Rows(0)("ComPort"), "502")
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRadix")
        End Try
    End Sub

    Public Enum databit As Integer
        eight = 8
        seven = 7
    End Enum

    ''' <summary>
    ''' Use to customize setting of Serial Port
    ''' </summary>
    ''' <param name="PortName">Please provide Port Name where your instruemnt is connected i.e.Com4</param>
    ''' <param name="brate">Specify the Baud Rate of the instrument</param>
    ''' <param name="prty">Specify the Parity of the Instrument</param>
    ''' <param name="Dbit">Specify the Data bit of the Instrument</param>
    ''' <param name="sbit">Specify the Stop Bit of the Instruemnt</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal _con1 As Microsoft.Data.SqlClient.SqlConnection, ByVal PortName As String, ByVal brate As Long, Optional ByVal prty As Parity = Parity.None, Optional ByVal Dbit As databit = databit.eight, Optional ByVal sbit As StopBits = StopBits.One)
        Try
            MSComm1 = New SerialPort(PortName, brate, prty, Dbit, sbit)
            con1 = _con1
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRadix")
        End Try
    End Sub

#Region "RS-485"  ''---Massibus & Radix
    Dim newBin As String = ""
    Public Decvalue As String
    Dim AllAddressString As String = ""

    Public Property Ambtempr() As Double
        Get
            If AllAddressString.Length = 3 Then
                AllAddressString = Val(AllAddressString) / 10
            Else
                AllAddressString = AllAddressString
            End If
            Return AllAddressString
        End Get
        Set(ByVal value As Double)
            AllAddressString = value
        End Set
    End Property

    Public Sub TempScanRS485(Optional ByVal slave As Integer = 1, Optional ByVal FcCode As Integer = 3, Optional ByVal Staddress As Integer = 0, Optional ByVal Npoints As Integer = 1, Optional ByVal DataType As String = "Decimal")
        Try
            If Staddress = 0 Then
                Exit Sub
            End If
            Staddress = Staddress - 1
            If MSComm1.IsOpen Then
                MSComm1.Close()
            End If
            MSComm1.ReadBufferSize = 512
            MSComm1.WriteBufferSize = 512
            MSComm1.Encoding = System.Text.Encoding.Default
            MSComm1.RtsEnable = False
            MSComm1.Open()
            MSComm1.DiscardInBuffer()
            MSComm1.DiscardOutBuffer()
            Dim frame As Byte() = Me.ReadHoldingRegister(slave, FcCode, Staddress, Npoints)
            Dim SendData As String = Me.DisplayValue(frame)
            MSComm1.Write(frame, 0, frame.Length)
            Threading.Thread.Sleep(100)
            If MSComm1.BytesToRead >= 5 Then
                Dim buffRecei As Byte() = New Byte(MSComm1.BytesToRead) {}
                MSComm1.Read(buffRecei, 0, buffRecei.Length)
                Dim ReceivedData As String = Me.DisplayValue(buffRecei)
                Dim HexHighStringRes As String() = ReceivedData.Split(" ")
                Dim data As Byte()
                Dim i As Integer = 3
                Dim j As Integer = 3
                Dim SingleAddressString As String = ""
                AllAddressString = ""
                If DataType = "SwappFloat" Then
                    data = New Byte(buffRecei.Length - 7) {}
                    i = 3
                    For i = i To ((Npoints * 2) + 2)
                        If j <= ((Npoints * 2) + 1) Then
                            i = j
                            Dim HexHigh1 As String = HexHighStringRes(i) & HexHighStringRes(i + 1)
                            Dim HexLow1 As String = HexHighStringRes(i + 4) & HexHighStringRes(i + 3)
                            SingleAddressString = Hex2float(HexHigh1, HexLow1)
                            SingleAddressString = Math.Round(Convert.ToDouble(SingleAddressString), 4)
                            If AllAddressString = "" Then
                                AllAddressString = SingleAddressString
                            Else
                                AllAddressString = AllAddressString & " : " & SingleAddressString
                            End If
                            j = i + 4
                        End If
                    Next
                ElseIf DataType = "Decimal" Or DataType <> "Binary" Then
                    data = New Byte(buffRecei.Length - 7) {}
                    For i = i To ((Npoints * 2) + 2)
                        If j <= ((Npoints * 2) + 1) Then
                            i = j
                            Dim hexString1 As String = HexHighStringRes(i) & HexHighStringRes(i + 1)
                            SingleAddressString = HEX2DEC(hexString1)
                            SingleAddressString = Math.Round(Convert.ToDouble(SingleAddressString), 4)
                            If AllAddressString = "" Then
                                AllAddressString = SingleAddressString
                            Else
                                AllAddressString = AllAddressString & " : " & SingleAddressString
                            End If
                            j = i + 2
                        End If
                    Next
                    Dim Torque As String() = AllAddressString.Split(" : ")
                    If Npoints > 2 Then
                        '' additional registers available
                    End If
                Else
                End If
            End If
            MSComm1.Close()
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRS485")
        End Try
    End Sub

    Private Function Hex2float(ByVal HexHigh As String, ByVal HexLow As String)
        Try
            Dim C8 As String = HexHigh.ToUpper
            Dim E8 As String = HexLow.ToUpper

            Dim j9 As String = Int(HEX2DEC(C8) / 256)
            Dim j9bin As String = Dec2Bin(j9)
            If (j9bin.Length) <= 16 Then
                For i = j9bin.Length To 16 - 1
                    j9bin = "0" & j9bin
                Next
            End If
            Dim j10 As String = j9bin.Substring(j9bin.Length - 8)

            Dim J13 As String = j10.Substring(0, 1)
            Dim J14 As String = If(J13 = "0", 1, -1)

            Dim K9 As String = HEX2DEC(C8) - Int(HEX2DEC(C8) / 256) * 256
            Dim k9Bin As String = Dec2Bin(K9)
            If (k9Bin.Length) <= 16 Then
                For i = k9Bin.Length To 16 - 1
                    k9Bin = "0" & k9Bin
                Next
            End If
            Dim K10 As String = k9Bin.Substring(k9Bin.Length - 8)

            Dim j18 As String = j10.Substring(j10.Length - 7) & K10.Substring(0, 1)
            Dim J19 As String = Bin2Dec(j18)

            Dim M9 As String = HEX2DEC(E8) - Int(HEX2DEC(E8) / 256) * 256
            Dim M9Bin As String = Dec2Bin(M9)
            If (M9Bin.Length) <= 16 Then
                For i = M9Bin.Length To 16 - 1
                    M9Bin = "0" & M9Bin
                Next
            End If
            Dim M10 As String = M9Bin.Substring(M9Bin.Length - 8)

            Dim L9 As String = Int(HEX2DEC(E8) / 256)
            Dim L9Bin As String = Dec2Bin(L9)
            If (L9Bin.Length) <= 16 Then
                For i = L9Bin.Length To 16 - 1
                    L9Bin = "0" & L9Bin
                Next
            End If
            Dim L10 As String = L9Bin.Substring(L9Bin.Length - 8)

            Dim N15 As String = Bin2Dec(K10.Substring(K10.Length - 7)) * 256 * 256 + Bin2Dec(L10) * 256 + Bin2Dec(M10)
            Dim N16 As String = HEX2DEC(800000)
            Dim N17 As String = N15 / N16 + 1

            Dim O15 As String = N15
            Dim O16 As String = HEX2DEC(400000)
            Dim O17 As String = O15 / O16

            Dim N21 As String = IIf(J19 > 0, N17, O17)
            Dim K19 As String = J19 - 127
            Dim HextoFloat As String = J14 * N21 * 2 ^ K19

            Return HextoFloat
        Catch ex As Exception
        End Try
    End Function

    Private Function HEX2DEC(hexString As String) As String
        Try
            Decvalue = CInt("&H" & hexString)
            Return Decvalue
        Catch ex As Exception
        End Try
    End Function

    Private Function Dec2Bin(dec As Integer) As String
        Try
            Dim bin As String
            Dim output As String
            While dec <> 0
                If dec Mod 2 = 0 Then
                    bin = 0
                Else
                    bin = 1
                End If
                dec = dec \ 2
                output = Convert.ToString(bin) & output
            End While
            If output Is Nothing Then
                Return "0"
            Else
                Return output
            End If
        Catch ex As Exception
        End Try
    End Function

    Private Function Bin2Dec(ByVal var As String) As Double
        Try
            Dim myBin As String
            Dim i As Integer
            Dim myDec As Double
            Dim bVar As Double
            Dim dVar As Double
            i = 0
            For x As Integer = var.Length - 1 To 0 Step -1
                myBin = var.Substring(x, 1)
                If Not (myBin = "0" Or myBin = "1") Then
                    myDec = 0
                    Exit For
                End If
                Double.TryParse(myBin, bVar)
                dVar = bVar * (2 ^ i)
                myDec = myDec + dVar
                i = i + 1
            Next x
            Decvalue = myDec
            Return myDec
        Catch ex As Exception
        End Try
    End Function

    Public Function conv_ByteToBin(ByVal conv() As Byte)
        Try
            newBin = ""
            For Each c In conv
                If c <> 0 Then
                    Dim temp_bin As String
                    temp_bin = Convert.ToString(c, 2).PadLeft(8, "0")
                    newBin = newBin + temp_bin
                End If
            Next
            Return newBin
        Catch ex As Exception
        End Try
    End Function

    Private Function Bin2Float(ByVal data As String) As Double
        Try
            Dim A1 As String
            Dim A2 As String
            Dim A3 As String
            Dim A4 As String
            Dim A5 As String
            Dim A6 As String
            Dim x1 As String
            Dim Image_Sign As String
            Dim Sign As String
            A1 = data
            A2 = Microsoft.VisualBasic.Left(A1, 16)
            A3 = Microsoft.VisualBasic.Right(A1, 16)
            A4 = Microsoft.VisualBasic.Left(A3, 9)
            A5 = Microsoft.VisualBasic.Right(A3, 7)
            Image_Sign = A3.Substring(0, 1)
            x1 = Bin2Dec(A4) - 127
            Dim test As String = Bin2Dec(A4) - 127
            If test = -1 Then
                test = test + 1
                If test = 0 Then
                    A6 = Microsoft.VisualBasic.Left(A5, test)
                End If
            ElseIf test > 0 Then
                A6 = x1 + Microsoft.VisualBasic.Left(A5, test)
            End If
            Dim x As Long = 1
            Dim y As Integer = 1
            Dim A7 As Double
            Dim A11 As Integer
            Dim Ar(23) As Double
            For y = 1 To 23 - 1
                x = x * 2
                Int32.TryParse((Mid((A5 + A2), y, 1)), A11)
                A7 = (A7 + (A11 / x))
            Next
            A7 = 1.0 + A7
            If Image_Sign = 0 Then
                Sign = 1
            ElseIf Image_Sign = 1 Then
                Sign = -1
            End If
            Dim EXP As Integer
            Int32.TryParse(test, EXP)
            Dim str11 As Double = 0
            If EXP = -127 Then
                str11 = 0.0 * A7
            ElseIf EXP >= 0 Then
                str11 = (2 ^ EXP) * A7
            End If
            Bin2Float = Sign * str11
        Catch ex As Exception
        End Try
    End Function

    Private Function ReadHoldingRegister(slaveaddress As Byte, functioncode As Byte, startaddress As UShort, numberofpoints As UShort) As Byte()
        Try
            Dim frame1 As Byte() = New Byte(7) {}
            frame1(0) = "&H" & Hex(slaveaddress)
            frame1(1) = "&H" & Hex(functioncode)
            Dim startadd As String = Hex(startaddress)
            If startadd.Length <= 2 Then
                frame1(2) = "&H" & 0
                frame1(3) = "&H" & Hex(startaddress)
            Else
                frame1(2) = "&H" & Hex(startaddress).Remove(Hex(startaddress).Length - 2)
                frame1(3) = "&H" & Hex(startaddress).Substring(Hex(startaddress).Length - 2)
            End If
            Dim numberofpoint As String = Hex(numberofpoints)
            If numberofpoint.Length <= 2 Then
                frame1(4) = "&H" & 0
                frame1(5) = "&H" & Hex(numberofpoints)
            Else
                frame1(4) = "&H" & Hex(numberofpoints).Remove(Hex(numberofpoints).Length - 2)
                frame1(5) = "&H" & Hex(numberofpoints).Substring(Hex(numberofpoints).Length - 2)
            End If
            Dim crc1 As Byte() = Me.CRC16(frame1)
            frame1(6) = crc1(0)
            frame1(7) = crc1(1)
            Return frame1
        Catch ex As Exception
        End Try
    End Function

    Private Function CRC16(ByVal Data As Byte()) As Byte()
        Try
            Dim checksun As Byte() = New Byte(1) {}
            Dim reg_crc As UShort = &HFFFF
            For i As Integer = 0 To Data.Length - 3
                reg_crc = reg_crc Xor Data(i)
                For j As Integer = 0 To 7
                    If (reg_crc And &H1) = 1 Then
                        reg_crc = CUShort((reg_crc >> 1) Xor &HA001)
                    Else
                        reg_crc = CUShort(reg_crc >> 1)
                    End If
                Next
            Next
            checksun(1) = (CByte((reg_crc >> 8) And &HFF))
            checksun(0) = (CByte(reg_crc And &HFF))
            Return checksun
        Catch ex As Exception
        End Try
    End Function

    Private Function DisplayValue(values As Byte()) As String
        Try
            Dim result As String = String.Empty
            For Each item As Byte In values
                result += String.Format("{0:X2} ", item)
            Next
            Return result
        Catch ex As Exception
        End Try
    End Function

#End Region

#Region "Other"

    Public Sub getdataAgilent()
        Try
            Threading.Thread.Sleep(1000)
            agelentGPIB.writeDevice("DATA:LAST? (@101)")
            GP_Temp1 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@102)")
            GP_Temp2 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@103)")
            GP_Temp3 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@104)")
            GP_Temp4 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@105)")
            GP_Temp5 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@106)")
            GP_Temp6 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@107)")
            GP_Temp7 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@108)")
            GP_Temp8 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@109)")
            GP_Temp9 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@110)")
            GP_Temp10 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@111)")
            GP_Temp11 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@112)")
            GP_Temp12 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@113)")
            GP_Temp13 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@114)")
            GP_Temp14 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@115)")
            GP_Temp15 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@116)")
            GP_Temp16 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@117)")
            GP_Temp17 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@118)")
            GP_Temp18 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@119)")
            GP_Temp19 = Val(agelentGPIB.readDevice)
            agelentGPIB.writeDevice("DATA:LAST? (@120)")
            GP_Temp20 = Val(agelentGPIB.readDevice)
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRadix")
        End Try
    End Sub

    Dim SendSCPI As String = ""
    Dim scanList As String = "@101,102,110:112"

    Public Sub getdataAgelent()
        Try
            If MSComm1.IsOpen = False Then
                MSComm1.Open()
            End If
            Thread.Sleep(1000)
            MSComm1.Write("ROUTE:SCAN " & scanList)
            MSComm1.Write("FORMAT:READING:CHAN ON")
            Dim reading() As String
            reading = MSComm1.ReadExisting.ToString.Split("E00")
            If reading.Length <> 0 Then
                GP_Temp1 = reading(0)
                GP_Temp2 = reading(1)
                GP_Temp3 = reading(2)
                GP_Temp4 = reading(3)
                GP_Temp5 = reading(4)
                GP_Temp6 = reading(5)
                GP_Temp7 = reading(6)
                GP_Temp8 = reading(7)
                GP_Temp9 = reading(8)
                GP_Temp10 = reading(9)
                GP_Temp11 = reading(10)
                GP_Temp12 = reading(11)
            End If
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRadix")
        End Try
    End Sub

    Dim hex1 As UShort
    Public Sub getdata(str As String)
        Try
            Dim str1 As String
            str1 = str
            Dim str2 As String = str1.Replace("0x", "")
            hex1 = Convert.ToUInt16(str2, 16)
            Temp_Logger.ReadInputRegister(4, Convert.ToByte("1"), hex1, Convert.ToByte(8))
            AddHandler Temp_Logger.OnResponseData, AddressOf readdata
            Threading.Thread.Sleep(750)
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRadix")
        End Try
    End Sub

    Dim DTScanner As DataTable
    Dim StrSQL As String
    Public TempWord As String

    Public Sub readdata(ID As UShort, unit As Byte, function1 As Byte, values As Byte())
        On Error Resume Next
        data = values
        If data.Length < 2 Then
            Return
        End If
        Dim word() As Integer
        word = New Integer(data.Length / 2) {}
        Dim x As Integer = 0
        While x < data.Length
            word(x / 2) = data(x) * 256 + data(x + 1)
            x = x + 2
        End While
        TempWord = ""
        For i = 0 To word.Length
            TempWord = i & "--" & TempWord & "-" & word(i) & ","
        Next
        If Not word(0) = 0 Then
            GP_Temp1 = CDbl((word(0) / 10))
        End If
        If Not word(2) = 0 Then
            GP_Temp2 = CDbl((word(2) / 10))
        End If
        If Not word(4) = 0 Then
            GP_Temp3 = CDbl((word(4) / 10))
        End If
        If Not word(6) = 0 Then
            GP_Temp4 = CDbl((word(6) / 10))
        End If
        Temp_Logger.ReadInputRegister(4, Convert.ToByte("2"), hex1, Convert.ToByte(8))
        Threading.Thread.Sleep(100)
        AddHandler Temp_Logger.OnResponseData, AddressOf readdata1
        If GP_Temp4 > 0 Then
            RemoveHandler Temp_Logger.OnResponseData, AddressOf readdata
        End If
        Exit Sub
    End Sub

    Public Capt_Temp As Boolean

    Public Sub readdata1(ID As UShort, unit As Byte, function1 As Byte, values As Byte())
        On Error Resume Next
        data = values
        If data.Length < 2 Then
            Return
        End If
        Dim word1() As Integer
        word1 = New Integer(data.Length / 2) {}
        Dim x As Integer = 0
        While x < data.Length
            word1(x / 2) = data(x) * 256 + data(x + 1)
            x = x + 2
        End While
        If Not word1(0) = 0 Then
            GP_Temp5 = CDbl((word1(0) / 10))
        End If
        If Not word1(2) = 0 Then
            GP_Temp6 = CDbl((word1(2) / 10))
        End If
        If Not word1(4) = 0 Then
            GP_Temp7 = CDbl((word1(4) / 10))
        End If
        If Not word1(6) = 0 Then
            GP_Temp8 = CDbl((word1(6) / 10))
        End If
        Capt_Temp = True
        Temp_Logger.ReadInputRegister(4, Convert.ToByte("3"), hex1, Convert.ToByte(8))
        AddHandler Temp_Logger.OnResponseData, AddressOf readdata2
        If GP_Temp8 > 0 Then
            RemoveHandler Temp_Logger.OnResponseData, AddressOf readdata1
        End If
        Threading.Thread.Sleep(1000)
        Exit Sub
    End Sub

    Public Sub readdata2(ID As UShort, unit As Byte, function1 As Byte, values As Byte())
        On Error Resume Next
        data = values
        If data.Length < 2 Then
            Return
        End If
        Dim word2() As Integer
        word2 = New Integer(data.Length / 2) {}
        Dim x As Integer = 0
        While x < data.Length
            word2(x / 2) = data(x) * 256 + data(x + 1)
            x = x + 2
        End While
        If Not word2(0) = 0 Then
            GP_Temp9 = CDbl((word2(0) / 10))
        End If
        If Not word2(2) = 0 Then
            GP_Temp10 = CDbl((word2(2) / 10))
        End If
        If Not word2(4) = 0 Then
            GP_Temp11 = CDbl((word2(4) / 10))
        End If
        If Not word2(6) = 0 Then
            GP_Temp12 = CDbl((word2(6) / 10))
        End If
        Temp_Logger.ReadInputRegister(4, Convert.ToByte("4"), hex1, Convert.ToByte(8))
        AddHandler Temp_Logger.OnResponseData, AddressOf readdata3
        If GP_Temp12 > 0 Then
            RemoveHandler Temp_Logger.OnResponseData, AddressOf readdata2
        End If
        Threading.Thread.Sleep(1000)
        Exit Sub
    End Sub

    Public Sub readdata3(ID As UShort, unit As Byte, function1 As Byte, values As Byte())
        On Error Resume Next
        data = values
        If data.Length < 2 Then
            Return
        End If
        Dim word3() As Integer
        word3 = New Integer(data.Length / 2) {}
        Dim x As Integer = 0
        While x < data.Length
            word3(x / 2) = data(x) * 256 + data(x + 1)
            x = x + 2
        End While
        If Not word3(0) = 0 Then
            GP_Temp13 = CDbl((word3(0) / 10))
        End If
        If Not word3(2) = 0 Then
            GP_Temp14 = CDbl((word3(2) / 10))
        End If
        If Not word3(4) = 0 Then
            GP_Temp15 = CDbl((word3(4) / 10))
        End If
        If Not word3(6) = 0 Then
            GP_Temp16 = CDbl((word3(6) / 10))
        End If
        Threading.Thread.Sleep(1000)
        If GP_Temp16 > 0 Then
            RemoveHandler Temp_Logger.OnResponseData, AddressOf readdata3
        End If
        Exit Sub
    End Sub

    Public Property Capture_Temp As Boolean
        Get
            Return Capt_Temp
        End Get
        Set(value As Boolean)
            Capt_Temp = value
        End Set
    End Property

    Public ReadOnly Property ch1_val() As Double
        Get
            Return GP_Temp1
        End Get
    End Property

    Public ReadOnly Property ch2_val() As Double
        Get
            Return GP_Temp2
        End Get
    End Property

    Public ReadOnly Property ch3_val() As Double
        Get
            Return GP_Temp3
        End Get
    End Property

    Public ReadOnly Property ch4_val() As Double
        Get
            Return GP_Temp4
        End Get
    End Property

    Public ReadOnly Property ch5_val() As Double
        Get
            Return GP_Temp5
        End Get
    End Property

    Public ReadOnly Property ch6_val() As Double
        Get
            Return GP_Temp6
        End Get
    End Property

    Public ReadOnly Property ch7_val() As Double
        Get
            Return GP_Temp7
        End Get
    End Property

    Public ReadOnly Property ch8_val() As Double
        Get
            Return GP_Temp8
        End Get
    End Property

    Public ReadOnly Property ch9_val() As Double
        Get
            Return GP_Temp9
        End Get
    End Property

    Public ReadOnly Property ch10_val() As Double
        Get
            Return GP_Temp10
        End Get
    End Property

    Public ReadOnly Property ch11_val() As Double
        Get
            Return GP_Temp11
        End Get
    End Property

    Public ReadOnly Property ch12_val() As Double
        Get
            Return GP_Temp12
        End Get
    End Property

    Public ReadOnly Property ch13_val() As Double
        Get
            Return GP_Temp13
        End Get
    End Property

    Public ReadOnly Property ch14_val() As Double
        Get
            Return GP_Temp14
        End Get
    End Property

    Public ReadOnly Property ch15_val() As Double
        Get
            Return GP_Temp15
        End Get
    End Property

    Public ReadOnly Property ch16_val() As Double
        Get
            Return GP_Temp16
        End Get
    End Property

#End Region

    ''' <summary>
    ''' Main temperature scan — routes to the correct instrument based on varinstid and port type.
    ''' </summary>
    ''' <param name="InstrumentID">Id of the Instrument (1 = First, 2 = Second)</param>
    ''' <param name="ChNo">Channel No. (0 = all channels)</param>
    Public Sub tempscan(Optional ByVal InstrumentID As Integer = 1, Optional ByVal ChNo As Integer = 0)
        Try
            If varinstid = 46 Then
                VarAddr = 1
                Threading.Thread.Sleep(1250)
                getdata("0")
            ElseIf DTSettings.Rows(0)("ConnectionString") = "RS-232" Then
                If Not MSComm1.IsOpen Then
                    If MSComm1.IsOpen Then
                        MSComm1.Close()
                    End If
                    MSComm1.ReadBufferSize = 512
                    MSComm1.WriteBufferSize = 512
                    MSComm1.Encoding = System.Text.Encoding.Default
                    MSComm1.RtsEnable = False
                    MSComm1.Open()
                    MSComm1.DiscardInBuffer()
                    MSComm1.DiscardOutBuffer()
                End If
                Dim CRCValue As Long
                Dim CRCWord As Long
                Dim TxMessage As String
                Dim temp2 As String
                Dim i As Integer
                Dim vartotregister, varadd As Integer
                varinstid = 22
                varadd = 0
                TxMessage = Chr(InstrumentID) & Chr(3) & Chr(0) & Chr(0) & Chr(0) & Chr(32)
                CRCWord = GetCRC(TxMessage)
                TxMessage = TxMessage & Chr(CRCWord - Int(CRCWord / 256) * 256)
                TxMessage = TxMessage & Chr(Int(CRCWord / 256))
                RxMessage = ""
                MSComm1.Write(TxMessage)
                Dim vartimecount As Int32
                If varadd >= 32000 Then
                    vartimecount = vartimecount + 1
                Else
                    varadd = varadd + 1
                End If
                Dim iread As Integer = 69
                Dim newbuffer(68) As Char
                If varstart = True Then
                    Dim a_byteArray() As Char = New Char(iread) {}
                    Threading.Thread.Sleep(100)
                    MSComm1.Read(a_byteArray, 0, iread)
                    Dim dataReadToDisplay As New StringBuilder
                    Dim b As Char
                    For Each b In a_byteArray
                        dataReadToDisplay = dataReadToDisplay.Append(b)
                    Next
                    newbuffer = dataReadToDisplay.ToString
                Else
                    newbuffer = ""
                End If
                If Len(newbuffer) >= vartotregister Then
                    vartimecount = 0
                    RxCount = Len(newbuffer)
                    Dim CurrChNo As Integer
                    CurrChNo = ChNo
                    CRCValue = GetCRC(Mid(newbuffer, 1, RxCount - 2))
                    If (CLng(Asc(Mid(newbuffer, RxCount - 1, 1))) + (CLng(Asc(Mid(newbuffer, RxCount, 1))) * 256)) = CRCValue Then
                        ht.Clear()
                        If CurrChNo = 0 Then
                            For i = 0 To 63 Step 4
                                Try
                                    temp2 = splitbit(Asc(Mid(newbuffer, i + 4, 1))) & splitbit(Asc(Mid(newbuffer, i + 5, 1))) & splitbit(Asc(Mid(newbuffer, i + 6, 1))) & splitbit(Asc(Mid(newbuffer, i + 7, 1)))
                                    varscantemp = compute(Hex(btod(temp2)), False, 32)
                                    ChNo += 1
                                    If varscantemp <= 300 Then
                                        ht.Add("CH" + ChNo.ToString, compute(Hex(btod(temp2)), False, 32))
                                    End If
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                    Module1.WriteLog(ex, "TempScanRadix")
                                End Try
                            Next
                        Else
                            temp2 = splitbit(Asc(Mid(newbuffer, (ChNo * 4), 1))) & splitbit(Asc(Mid(newbuffer, (ChNo * 4) + 1, 1))) & splitbit(Asc(Mid(newbuffer, (ChNo * 4) + 2, 1))) & splitbit(Asc(Mid(newbuffer, (ChNo * 4) + 3, 1)))
                            varscantemp = compute(Hex(btod(temp2)), False, 32)
                            If varscantemp <= 300 Then
                                ht.Add("CH" + ChNo.ToString, compute(Hex(btod(temp2)), False, 32))
                            End If
                        End If
                    End If
                End If
                Dim str As String = ""
                Dim j As Integer = 0
                Dim InstId As Integer = 0
                InstId = GetDataTable("select * from InstrumentSettings where InstrumentType ='Temprature Scanner'").Rows(0)(0)
                str = "delete from scanner where InstrumentID='" & InstId.ToString & "';"
                str += "insert into scanner ( InstrumentID, TimeStamp,Ch1,Ch2,Ch3,Ch4,Ch5,Ch6,Ch7,Ch8,Ch9,Ch10,Ch11,Ch12,ch13,ch14,ch15,ch16) values ('" + InstId.ToString + "',getdate(),'" _
                & ht("CH" + (j + 1).ToString) + "','" _
                & ht("CH" + (j + 2).ToString) + "','" _
                & ht("CH" + (j + 3).ToString) + "','" _
                & ht("CH" + (j + 4).ToString) + "','" _
                & ht("CH" + (j + 5).ToString) + "','" _
                & ht("CH" + (j + 6).ToString) + "','" _
                & ht("CH" + (j + 7).ToString) + "','" _
                & ht("CH" + (j + 8).ToString) + "','" _
                & ht("CH" + (j + 9).ToString) + "','" _
                & ht("CH" + (j + 10).ToString) + "','" _
                & ht("CH" + (j + 11).ToString) + "','" _
                & ht("CH" + (j + 12).ToString) + "','" _
                & ht("CH" + (j + 13).ToString) + "','" _
                & ht("CH" + (j + 14).ToString) + "','" _
                & ht("CH" + (j + 15).ToString) + "','" _
                & ht("CH" + (j + 16).ToString) + "');"
                If str.Length > 0 Then
                    Dim cmd1 As SqlCommand = New SqlCommand(str, con1)
                    If con1.State = ConnectionState.Closed Then
                        con1.Open()
                    End If
                    cmd1.ExecuteNonQuery()
                    con1.Close()
                End If
                MSComm1.Close()
                MSComm1.Dispose()
            Else
                ' Ethernet / PLC path
                plctemp = New PLCEthernetReadWrite(DTSettings.Rows(0)("ComPort"), "502")
                Dim str As String
                str = "delete from scanner where InstrumentID='" & varinstid.ToString & "';"
                str += "insert into scanner ( InstrumentID, TimeStamp,Ch1,Ch2,Ch3,Ch4,Ch5,Ch6,Ch7,Ch8,Ch9,Ch10,Ch11,Ch12,Ch13,Ch14,Ch15,Ch16) values ('" + varinstid.ToString + "',getdate(),'" _
                  & plctemp.ReadWord("40100") / 100 & "','" _
                  & plctemp.ReadWord("40104") / 100 & "','" _
                  & plctemp.ReadWord("40108") / 100 & "','" _
                  & plctemp.ReadWord("40112") / 100 & "','" _
                  & plctemp.ReadWord("40116") / 100 & "','" _
                  & plctemp.ReadWord("40120") / 100 & "','" _
                  & plctemp.ReadWord("40124") / 100 & "','" _
                  & plctemp.ReadWord("40128") / 100 & "','" _
                  & plctemp.ReadWord("40132") / 100 & "','" _
                  & plctemp.ReadWord("40136") / 100 & "','" _
                  & plctemp.ReadWord("40140") / 100 & "','" _
                  & plctemp.ReadWord("40144") / 100 & "','" _
                  & plctemp.ReadWord("40148") / 100 & "','" _
                  & plctemp.ReadWord("40152") / 100 & "','" _
                  & plctemp.ReadWord("40156") / 100 & "','" _
                  & plctemp.ReadWord("40160") / 100 & "');"
                If str.Length > 0 Then
                    Dim cmd1 As SqlCommand = New SqlCommand(str, con1)
                    If con1.State = ConnectionState.Closed Then
                        con1.Open()
                    End If
                    cmd1.ExecuteNonQuery()
                    con1.Close()
                End If
            End If
        Catch ex As Exception
            MsgBox(Convert.ToString(ex.Message))
            Module1.WriteLog(ex, "TempScanRadix")
        End Try
    End Sub

    Public Property ScannerValue() As Double
        Get
            Return varscantemp
        End Get
        Set(ByVal value As Double)
            varscantemp = value
        End Set
    End Property

    Dim VarAddr As Integer = 1
    Dim TempVar As String

#Region "Read Temp From PLC"

    Public ReadOnly Property Ch1() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40100") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch2() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40104") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch3() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40108") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch4() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40112") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch5() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40116") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch6() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40120") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch7() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40124") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch8() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40128") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch9() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40132") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch10() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40136") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch11() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40140") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch12() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40144") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch13() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40148") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch14() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40152") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch15() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40156") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

    Public ReadOnly Property Ch16() As String
        Get
            Try
                If Not plctemp Is Nothing Then
                    Return plctemp.ReadWord("40160") / 100
                Else
                    Return "0"
                End If
            Catch ex As Exception
                Module1.WriteLog(ex, "TempScanRadix")
                Return "0"
            End Try
        End Get
    End Property

#End Region

End Class
