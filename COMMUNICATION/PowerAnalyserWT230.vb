Imports System.IO
Imports System.IO.Ports
Imports System.Data.SqlClient
Imports System.Text
Imports Microsoft.Data.SqlClient
Imports System.Data
Imports System.Configuration

Partial Public Class PowerAnalyser
    Dim varadd As Integer
    Dim varend As Integer
    Dim abc As String
    Dim varwtstr As New StringBuilder
    Dim varwtstr1, varjstring As String
    Dim voltage1, voltage2, voltage3 As Double
    Dim current1, current2, current3 As Double
    Dim power1, power2, power3 As Double
    Dim frequency As Double
    Public IsHarmonic As Boolean = False
    Dim pa_v1 As String = "0.0"
    Dim pa_v2 As String = "0.0"
    Dim pa_v3 As String = "0.0"
    Dim pa_vavg As String = "0.0"
    Dim pa_c1 As String = "0.0"
    Dim pa_c2 As String = "0.0"
    Dim pa_c3 As String = "0.0"
    Dim pa_cavg As String = "0.0"
    Dim pa_w1 As String = "0.0"
    Dim pa_w2 As String = "0.0"
    Dim pa_w3 As String = "0.0"
    Dim pa_wavg As String = "0.0"

    Public Sub MSComm1_DataReceived(ByVal Sender As Object, ByVal e As System.EventArgs) ' ByVal e As SerialDataReceivedEventArgs)
        Try
            If Not IsHarmonic Then
                If CountStrings(varjstring, "END") >= 2 Then
                    varwtstr1 = varjstring

                    varjstring = ""
                    Call WT230(varwtstr1)

                Else
                    varjstring = varjstring & MSComm1.ReadExisting
                    varwtstr1 = varjstring
                End If
                If varadd > 15 Then
                    If varwtstr1 = "" And varend = 0 Then
                        MsgBox("Select Talk Only mode in Yokogawa WT230. For more details please refer manual & page no. 11-5")
                        varwtstr1 = "a"
                    Else
                        If CountStrings(varwtstr1, "END") >= 2 Then
                            Call WT230(varwtstr1)
                        End If
                    End If
                Else
                    If CountStrings(varwtstr1, "END") >= 2 Then
                        Call WT230(varwtstr1)
                    Else
                        varadd = varadd + 1
                    End If

                End If
            Else
                Call WT230Harmonic("ASD")
            End If
        Catch ex As Exception
        End Try

    End Sub

    Public Sub WT230(ByVal str As String)

        varadd = 0

        Dim varar() As String
        Dim vararr() As String
        Dim vararr1() As String
        Dim vararr2() As String
        Dim varwt230val(5) As String
        Dim varincwt As Integer

        varar = Split(str, "END")
        If UBound(varar) >= 1 Then
            vararr = Split(varar(1), Chr(10))
            For i = 0 To UBound(vararr)
                If vararr(i) <> Chr(13) Then
                    vararr1 = Split(vararr(i), ",")
                    varincwt = 0
                    For j = 0 To UBound(vararr1)
                        vararr1(j) = Replace(vararr1(j), "  ", " ")
                        vararr2 = Split(vararr1(j), " ")
                        If UBound(vararr2) >= 2 Or (Microsoft.VisualBasic.Left(vararr2(0), 2) = "Hz" And UBound(vararr2) >= 1) Then
                            If vararr2(0) = "V" Then
                                If Val(vararr2(1)) = 0 Then
                                    Exit For
                                End If
                                varwt230val(Val(vararr2(1)) - 1) = vararr2(2)

                                If Val(vararr2(1)) - 1 = 2 Then
                                    voltage1 = Val(varwt230val(0))
                                    voltage2 = Val(varwt230val(1))
                                    voltage3 = Val(varwt230val(2))
                                End If
                            ElseIf vararr2(0) = "A" Then
                                If Val(vararr2(1)) - 1 = 0 Then
                                    current1 = Val(vararr2(2))
                                End If
                                If Val(vararr2(1)) - 1 = 1 Then
                                    current2 = Val(vararr2(2))
                                ElseIf Val(vararr2(1)) - 1 = 2 Then
                                    current3 = Val(vararr2(2))
                                End If

                            ElseIf vararr2(0) = "W" Then
                                If Val(vararr2(1)) - 1 = 0 Then
                                    power1 = Val(vararr2(2))
                                End If

                                If Val(vararr2(1)) - 1 = 1 Then
                                    power2 = Val(vararr2(2))
                                ElseIf Val(vararr2(1)) - 1 = 2 Then
                                    power3 = Val(vararr2(2))
                                End If


                            ElseIf Microsoft.VisualBasic.Left(vararr2(0), 2) = "Hz" Then

                                frequency = Val(vararr2(1))



                            End If

                        End If
                    Next
                End If
            Next
        End If

        'jijo code end

        Dim instid As Integer = funInstID("Power Analyzer")
        If instid <> 0 Then
            If GetDataTable("select * from scanner where instrumentid='" & instid & "'").Rows.Count = 0 Then
                str1 = "insert into scanner ( InstrumentID, TimeStamp,Ch1,Ch2,Ch3,Ch4,Ch5,Ch6,Ch7,Ch8,Ch9,Ch10) values (" & instid & ",getdate()," & voltage1 & "," & voltage2 & "," & voltage3 & " ," & current1 & "," & current2 & "," & current3 & "," & power1 & "," & power2 & "," & power3 & "," & frequency & ")"
            Else
                str1 = "update scanner set " _
                & "InstrumentID='" & instid _
                & "',timestamp= getdate()" _
                & ",Ch1='" & voltage1 _
                & "',Ch2='" & voltage2 _
                & "',Ch3='" & voltage3 _
                & "',Ch4='" & current1 _
                & "',Ch5='" & current2 _
                & "',Ch6='" & current3 _
                & "',Ch7='" & power1 _
                & "',Ch8='" & power2 _
                & "',Ch9='" & power3 _
                & "',Ch10='" & frequency _
                & "' where InstrumentID=" & instid & ""
            End If
        End If
        If str1.Length > 0 Then
            Dim cmd1 As SqlCommand = New SqlCommand(str1, con1)
            If con1.State = ConnectionState.Closed Then
                con1.Open()
            End If
            cmd1.ExecuteNonQuery()
            con1.Close()
        End If


    End Sub
    Public Sub WT230Harmonic(ByVal str As String)

        voltage1 = 100
        voltage2 = 110
        voltage3 = 120
        current1 = 130
        current2 = 140
        current3 = 150
        power1 = 160
        power2 = 170
        power3 = 180
        frequency = 190
        Dim instid As Integer = funInstID("Power Analyzer")
        If instid <> 0 Then
            If GetDataTable("select * from scanner where instrumentid='" & instid & "'").Rows.Count = 0 Then
                str1 = "insert into scanner ( InstrumentID, TimeStamp,Ch1,Ch2,Ch3,Ch4,Ch5,Ch6,Ch7,Ch8,Ch9,Ch10) values (" & instid & ",getdate()," & voltage1 & "," & voltage2 & "," & voltage3 & " ," & current1 & "," & current2 & "," & current3 & "," & power1 & "," & power2 & "," & power3 & "," & frequency & ")"
            Else
                str1 = "update scanner set " _
                & "InstrumentID='" & instid _
                & "',timestamp= getdate()" _
                & ",Ch1='" & voltage1 _
                & "',Ch2='" & voltage2 _
                & "',Ch3='" & voltage3 _
                & "',Ch4='" & current1 _
                & "',Ch5='" & current2 _
                & "',Ch6='" & current3 _
                & "',Ch7='" & power1 _
                & "',Ch8='" & power2 _
                & "',Ch9='" & power3 _
                & "',Ch10='" & frequency _
                & "' where InstrumentID=" & instid & ""
            End If
        End If
        If str1.Length > 0 Then
            UpdateData(str1)
            '' ''Dim cmd1 As SqlCommand = New SqlCommand(str1, con1)
            '' ''If con1.State = ConnectionState.Closed Then
            '' ''    con1.Open()
            '' ''End If
            '' ''cmd1.ExecuteNonQuery()
            '' ''con1.Close()
        End If


    End Sub
    Public Sub GetData_wt230(Optional ByVal Root3 As Double = 1.732)
        Dim rtn As Short 'return flag
        Dim msg As String 'message to be send
        Dim realLength As Integer 'real length tmctl returned
        Dim maxLength As Integer = 480 'max length can be receive
        Dim value As StringBuilder 'receive buffer

        Dim n As Short 'loop
        Dim tmpbuf As String
        Dim sourcebuf As String
        Dim sysTime As DateTime
        Dim isEnd As Integer
        Dim valueB(1000) As Byte 'receive buffer
        Dim singleValue(1) As Single 'var for conversion use(4byte -> 1single)

        value = New StringBuilder(20000)

        '--Get Data--
        If instrumentid = 1 Then
            msg = ":NUMERIC:NORMAL:VALUE?"
            ret = tmctl.Send(0, msg)
        ElseIf instrumentid = 3 Then
            msg = ":MEASURE:NORMAL:VALUE?"
            rtn = tmctl.Send(CommID, msg)
        End If

        maxLength = 650
        'value(0) = Space(maxLength)

        'tmctl.Finish(0)
        'ret = tmctl.Initialize(2, DTSettings.Rows(0)("id").substring(3, 1) & ",3,0,2", newID)
        ' rtn = tmctl.Receive(CommID, value, maxLength, realLength)


        rtn = tmctl.Receive(CommID, value, maxLength, realLength)
        '--Result Edit--
        If rtn = 0 Then
            savedata1(value.ToString, Root3)
        Else
            Try
                tmctl.Finish(0)
                Select Case DTSettings.Rows(0)("Id")
                    Case 1
                        Dim newID As Integer
                        Dim ret As Integer
                        Dim encode As StringBuilder
                        Dim ConnectionInfo As String

                        Dim nChkID As Integer
                        Dim sChkAdr As String = ""


                        CommID = -1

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
                        ' rtn = tmctl.Receive(CommID, value, maxLength, realLength)
                        Threading.Thread.Sleep(500)
                        senddata(PTCommand)
                        Threading.Thread.Sleep(250)
                        senddata(CTCommand)
                    Case 3
                        ret = tmctl.Initialize(2, DTSettings.Rows(0)("id").substring(3, 1) & ",3,0,2", newID)
                End Select
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
    Dim strvalue() As String

    Public Sub savedata1(ByVal valuestr As String, ByVal Root3 As Double)
        Try
            strvalue = valuestr.Split(",")
            If strvalue(0).Length > 15 Then

            End If
            Select Case instrumentid
                Case 3
                    If strvalue.Length > 49 Then
                        If Not strvalue(0) = "9.91E+37" Then
                            strsql1 = "delete from scanner where instrumentid='3';"
                            strsql1 += "insert into scanner (InstrumentID,TimeStamp,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10,ch11,ch12,ch13) values(3,getdate(),'" & CDbl(strvalue(0) * Root3) & "','" & CDbl(strvalue(1) * Root3) & "','" & CDbl(strvalue(2) * Root3) & "','" & CDbl(strvalue(3)) & "','" & CDbl(strvalue(4)) & "','" & CDbl(strvalue(5)) & "','" & CDbl(strvalue(6)) & "','" & CDbl(strvalue(7)) & "','" & CDbl(strvalue(8)) & "','" & CDbl(strvalue(9)) & "','" & CDbl(strvalue(10)) & "','" & CDbl(strvalue(11)) & "','" & CDbl(strvalue(28)) & "')"
                            UpdateData(strsql1)
                        End If
                        ' If strvalue(3) = TTP.Voltage_Applied Then
                        tmctl.Finish(0)
                        ret = tmctl.Initialize(2, DTSettings.Rows(0)("id").substring(3, 1) & ",3,0,2", newID)
                        'End If
                    End If
                Case 1
                    If strvalue.Length > 9 Then
                        If Not strvalue(0) = "9.91E+37" Then
                            strsql1 = "delete from scanner where instrumentid='1';"
                            Dim V1 As Double = Math.Round((CDbl(strvalue(0).Split("E").GetValue(0) * (10 ^ strvalue(0).Split("E").GetValue(1)))) * 1.732, 3)
                            Dim V2 As Double = Math.Round((CDbl(strvalue(1).Split("E").GetValue(0) * (10 ^ strvalue(1).Split("E").GetValue(1)))) * 1.732, 3)
                            Dim V3 As Double = Math.Round((CDbl(strvalue(2).Split("E").GetValue(0) * (10 ^ strvalue(2).Split("E").GetValue(1)))) * 1.732, 3)
                            Dim Vrms As Double = Math.Round((V1 + V2 + V3) / 3, 3)

                            Dim I1 As Double = Math.Round(CDbl(strvalue(3).Split("E").GetValue(0) * (10 ^ strvalue(3).Split("E").GetValue(1))), 5)
                            Dim I2 As Double = Math.Round(CDbl(strvalue(4).Split("E").GetValue(0) * (10 ^ strvalue(4).Split("E").GetValue(1))), 5)
                            Dim I3 As Double = Math.Round(CDbl(strvalue(5).Split("E").GetValue(0) * (10 ^ strvalue(5).Split("E").GetValue(1))), 5)
                            Dim Iavg As Double = Math.Round((I1 + I2 + I3) / 3, 5)

                            Dim W1 As Double = Math.Round(CDbl(strvalue(6).Split("E").GetValue(0) * (10 ^ strvalue(6).Split("E").GetValue(1))), 5)
                            Dim W2 As Double = Math.Round(CDbl(strvalue(7).Split("E").GetValue(0) * (10 ^ strvalue(7).Split("E").GetValue(1))), 5)
                            Dim W3 As Double = Math.Round(CDbl(strvalue(8).Split("E").GetValue(0) * (10 ^ strvalue(8).Split("E").GetValue(1))), 5)
                            Dim Wavg As Double = Math.Round((W1 + W2 + W3), 5)

                            Dim Vmean As Double = Math.Round((CDbl((CDbl(strvalue(10)) + CDbl(strvalue(11)) + CDbl(strvalue(12))) / 3) * 1.732), 3)

                            If strvalue(9).Contains("INF") Then
                                strsql1 += "insert into scanner (InstrumentID,TimeStamp,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10,ch11,ch12,ch13,ch14) values(1,getdate(),'" & V1 & "','" & V2 & "','" & V3 & "','" & Vrms & "','" & I1 & "','" & I2 & "','" & I3 & "','" & Iavg & "','" & W1 & "','" & W2 & "','" & W3 & "','" & Wavg & "','0','" & Vmean & "')"
                            Else
                                strsql1 += "insert into scanner (InstrumentID,TimeStamp,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10,ch11,ch12,ch13,ch14) values(1,getdate(),'" & V1 & "','" & V2 & "','" & V3 & "','" & Vrms & "','" & I1 & "','" & I2 & "','" & I3 & "','" & Iavg & "','" & W1 & "','" & W2 & "','" & W3 & "','" & Wavg & "','" & CDbl(strvalue(9)) & "','" & Vmean & "')"
                            End If
                            UpdateData(strsql1)
                        End If
                    End If
            End Select
        Catch
        End Try
    End Sub
    Dim CTCommand As String = ""
    Dim PTCommand As String = ""
    Public Sub senddata(ByVal _msg As String)
        Dim rtn As Short
        Dim msg As String
        Dim realLength As Integer
        Dim maxLength As Integer
        Dim buf As StringBuilder
        If _msg.Contains("CT") Then
            CTCommand = _msg
        Else
            PTCommand = _msg
        End If

        buf = New StringBuilder(20000)

        '--Test Command Send--
        msg = _msg
        If msg = "" Then
            Exit Sub
        End If

        rtn = tmctl.Send(CommID, msg)
    End Sub
    ''' <summary>
    ''' Get R Phase Voltage From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property V1() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 0 Then
                    If IsNumeric(strvalue(0)) Then
                        pa_v1 = Val(strvalue(0))
                    End If
                End If
            End If
            Return pa_v1
        End Get
        Set(ByVal value As String)
            pa_v1 = value
        End Set
    End Property
    ''' <summary>
    ''' Get Y Phase Voltage From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property V2() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 1 Then
                    If IsNumeric(strvalue(1)) Then
                        pa_v2 = (Val(strvalue(1)))
                    End If
                End If
            End If
            Return pa_v2
        End Get
        Set(ByVal value As String)
            pa_v2 = value
        End Set
    End Property
    ''' <summary>
    ''' Get B Phase Voltage From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property V3() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 2 Then
                    If IsNumeric(strvalue(2)) Then
                        pa_v3 = Val(strvalue(2))
                    End If
                End If
            End If
            Return pa_v3
        End Get
        Set(ByVal value As String)
            pa_v3 = value
        End Set

    End Property
    ''' <summary>
    ''' Get Average Voltage From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Vavg(Optional ByVal Root3 As Double = 1.732) As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 3 Then
                    If IsNumeric(strvalue(3)) Then
                        If instrumentid = 3 Then
                            pa_vavg = Val(strvalue(3))
                        ElseIf instrumentid = 1 Then
                            pa_vavg = Val((Val(strvalue(0)) + Val(strvalue(1)) + Val(strvalue(2))) / 3) * Root3
                        End If

                    End If
                End If
            End If
            Return pa_vavg
        End Get
        Set(ByVal value As String)
            pa_vavg = value
        End Set
    End Property
    ''' <summary>
    ''' Get R Phase Current From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property C1() As String

        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 4 Then
                    If instrumentid = 3 Then
                        pa_c1 = (Val(strvalue(4)))
                    ElseIf instrumentid = 1 Then
                        pa_c1 = (Val(strvalue(3)))
                    End If
                End If
            End If
            Return pa_c1
        End Get
        Set(ByVal value As String)
            pa_c1 = value
        End Set
    End Property
    ''' <summary>
    ''' Get Y Phase Current From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property C2() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 5 Then
                    If instrumentid = 3 Then
                        pa_c2 = (Val(strvalue(5)))
                    ElseIf instrumentid = 1 Then
                        pa_c2 = (Val(strvalue(4)))
                    End If
                End If
            End If
            Return pa_c2
        End Get
        Set(ByVal value As String)
            pa_c2 = value
        End Set
    End Property
    ''' <summary>
    ''' Get B Phase Current From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property C3() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 6 Then
                    If instrumentid = 3 Then
                        pa_c3 = (Val(strvalue(6)))
                    ElseIf instrumentid = 1 Then
                        pa_c3 = (Val(strvalue(5)))
                    End If
                End If
            End If
            Return pa_c3
        End Get
        Set(ByVal value As String)
            pa_c3 = value
        End Set
    End Property
    ''' <summary>
    ''' Get Average Current From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Cavg() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 7 Then
                    If instrumentid = 3 Then
                        pa_cavg = Val(strvalue(7))
                    ElseIf instrumentid = 1 Then
                        pa_cavg = (Val(strvalue(3)) + Val(strvalue(4)) + Val(strvalue(5))) / 3
                    End If
                End If
            End If
            Return pa_cavg
        End Get
        Set(ByVal value As String)
            pa_cavg = value
        End Set
    End Property
    ''' <summary>
    ''' Get R Phase Watt From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property W1() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 8 Then
                    If instrumentid = 3 Then
                        pa_w1 = Val(strvalue(8))
                    ElseIf instrumentid = 1 Then
                        pa_w1 = Val(strvalue(6))
                    End If
                End If
            End If
            Return pa_w1
        End Get
        Set(ByVal value As String)
            pa_w1 = value
        End Set
    End Property
    ''' <summary>
    ''' Get Y Phase Watt From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property W2() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 9 Then
                    If instrumentid = 3 Then
                        pa_w2 = Val(strvalue(9))
                    ElseIf instrumentid = 1 Then
                        pa_w2 = Val(strvalue(7))
                    End If
                End If
            End If
            Return pa_w2
        End Get
        Set(ByVal value As String)
            pa_w2 = value
        End Set
    End Property
    ''' <summary>
    ''' Get B Phase Watt From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property W3() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 10 Then
                    If instrumentid = 3 Then
                        pa_w3 = Val(strvalue(10))
                    ElseIf instrumentid = 1 Then
                        pa_w3 = Val(strvalue(8))
                    End If
                End If
            End If
            Return pa_w3
        End Get
        Set(ByVal value As String)
            pa_w3 = value
        End Set
    End Property
    ''' <summary>
    ''' Get Average Watt From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Wavg() As String
        Get
            If Not strvalue Is Nothing Then
                If strvalue.Length > 11 Then
                    If instrumentid = 3 Then
                        pa_wavg = Val(strvalue(11))
                    ElseIf instrumentid = 1 Then
                        pa_wavg = Val(strvalue(6)) + Val(strvalue(7)) + Val(strvalue(8))
                    End If
                End If
            End If
            Return pa_wavg
        End Get
        Set(ByVal value As String)
            pa_wavg = value
        End Set
    End Property
    ''' <summary>
    ''' Get Voltage Frequency From Power Analyser
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public ReadOnly Property Frq() As String
        Get
            If Not strvalue Is Nothing Then
                If instrumentid = 3 Then
                    If strvalue.Length > 28 Then
                        Return Val(strvalue(28))
                    End If
                ElseIf instrumentid = 1 Then
                    If strvalue.Length > 9 Then
                        Return Val(strvalue(9))
                    End If
                End If
            End If
        End Get
    End Property
End Class
