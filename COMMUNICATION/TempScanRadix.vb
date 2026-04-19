Imports System.Data
Imports System.IO.Ports
Imports System.Text
Imports Microsoft.Data.SqlClient

Public Class TempScanRadix
    '("Data Source=dbserverttp;Initial Catalog=pdatabase;Persist Security Info=True;User ID=sa;Password=prolific")

    Dim MSComm1 As New SerialPort("Com3", 9600, Parity.None, 8, StopBits.One)
    ''' <summary>
    ''' Provide Port Name and Use default setting 9600,Parity.None, 8, StopBits.One
    ''' </summary>
    ''' <param name="PortName">Please provide Port Name where your instruemnt is connected i.e.Com4</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal PortName As String, ByVal _con1 As SqlConnection)
        MSComm1.PortName = PortName
        con1 = _con1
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
        MSComm1 = New SerialPort(PortName, brate, prty, Dbit, sbit)
        con1 = _con1
    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="InstrumentID">Id of the Instrument 1 for First Instrument 2 for Second Instrument</param>
    ''' <param name="ChNo">Chanel No for selected Chanel if Chanel No = 0 then for all chanels</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Sub tempscan(Optional ByVal InstrumentID As Integer = 1, Optional ByVal ChNo As Integer = 0) 'As Hashtable
        Try

            If Not MSComm1.IsOpen Then
                If MSComm1.IsOpen Then
                    MSComm1.Close()
                End If
                MSComm1.ReadBufferSize = 512
                MSComm1.WriteBufferSize = 512
                MSComm1.Encoding = System.Text.Encoding.Default
                MSComm1.RtsEnable = False
                'If Not MSComm1.IsOpen Then
                MSComm1.Open()
                MSComm1.DiscardInBuffer()
                MSComm1.DiscardOutBuffer()
                'End If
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
            Dim iread As Integer = 69 ' IIf(MSComm1.BytesToRead >= 53, 53, MSComm1.BytesToRead)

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
            'Threading.Thread.Sleep(100)
            Dim j As Integer = 0
            str = "delete from scanner where instrumentid='" & InstrumentID.ToString & "';"
            str += "insert into scanner ( InstrumentID, TimeStamp,Ch1,Ch2,Ch3,Ch4,Ch5,Ch6,Ch7,Ch8,Ch9,Ch10,Ch11,Ch12,ch13,ch14,ch15,ch16) values ('" + InstrumentID.ToString + "',getdate(),'" _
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
            'Return ht
        Catch ex As Exception
            MsgBox(ex.Message)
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
End Class
