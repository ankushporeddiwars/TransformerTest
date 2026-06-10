Imports System.IO
Imports System.IO.Ports
Imports System.Data.SqlClient
Imports System.Text


Partial Public Class PowerAnalyser

    Private Sub SetAllItemsCommand()
        Try
            Dim rtn As Short
            Dim msg As String
            Dim n As Short

            msg = ":NUMERIC:FORMAT ASCII"
            ret = tmctl.Send(CommID, msg)

            msg = ":NUMERIC:NORMAL:NUMBER 13"
            ret = tmctl.Send(CommID, msg)

            ' msg = ":NUMERIC:NORMAL:ITEM1 U,1;ITEM2 U,2;ITEM3 U,3;ITEM4 I,1;ITEM5 I,2;ITEM6 I,3;ITEM7 P,1;ITEM8 P,2;ITEM9 P,3;ITEM10 FU,1"
            msg = ":NUMERIC:NORMAL:ITEM1 URMS,1;ITEM2 URMS,2;ITEM3 URMS,3;ITEM4 I,1;ITEM5 I,2;ITEM6 I,3;ITEM7 P,1;ITEM8 P,2;ITEM9 P,3;ITEM10 FU,1;ITEM11 UMN,1;ITEM12 UMN,2;ITEM13 UMN,3"
            ret = tmctl.Send(CommID, msg)

            If rtn <> 0 Then
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub GetData()
        Try
            Threading.Thread.Sleep(1000)

            Dim rtn As Short
            Dim msg As String
            Dim realLength As Integer
            Dim maxLength As Integer = 650
            Dim value As New StringBuilder(20000)

            msg = "NUMERIC:NORMAL:VALUE?"
            rtn = tmctl.Send(CommID, msg)
            If rtn <> 0 Then
                ReconnectAndSetup()
                rtn = tmctl.Send(CommID, msg)
            End If

            Threading.Thread.Sleep(250)
            rtn = tmctl.Receive(CommID, value, maxLength, realLength)

            If rtn <> 0 OrElse value.Length = 0 Then
                ReconnectAndSetup()
                rtn = tmctl.Send(CommID, msg)
                Threading.Thread.Sleep(250)
                rtn = tmctl.Receive(CommID, value, maxLength, realLength)
            End If

            If value.Length > 0 Then
                savedata1(value.ToString, 1.732)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ReconnectAndSetup()
        Try
            tmctl.Finish(CommID)
            Select Case DTSettings.Rows(0)("Id")
                Case 1
                    Dim newConnID As Integer
                    Dim encode As New StringBuilder(30)
                    Dim ConnectionInfo As String = If(DTSettings.Rows(0)("MeterSerialNumber") IsNot DBNull.Value, DTSettings.Rows(0)("MeterSerialNumber").ToString().Trim(), "")
                    ret = tmctl.EncodeSerialNumber(encode, encode.Capacity, ConnectionInfo)
                    ret = tmctl.Initialize(7, encode.ToString(), newConnID)
                    CommID = newConnID
                Case 3
                    Dim newConnID As Integer
                    ret = tmctl.Initialize(2, DTSettings.Rows(0)("id").Substring(3, 1) & ",3,0,2", newConnID)
                    CommID = newConnID
            End Select
            Threading.Thread.Sleep(500)
            SetAllItemsCommand()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Dim strsql1 As String
    Public Sub savedata(ByVal valuestr As String)
        Dim str() As String
        str = valuestr.Split(",")
        strsql1 = "delete from scanner where instrumentid='2';"
        strsql1 += "insert into scanner (InstrumentID,TimeStamp,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) values(2,getdate(),'" & Val(str(0)) & "','" & Val(str(1)) & "','" & Val(str(2) * 1.732) & "','" & Val(str(3)) & "','" & Val(str(4)) & "','" & Val(str(5)) & "','" & Val(str(6)) & "','" & Val(str(7)) & "','" & Val(str(8)) & "','" & Val(str(9)) & "')"
        UpdateData(strsql1)
    End Sub

    Public Function SplitStr(ByRef InString As String, ByRef SplitString As String, ByRef OutString As String) As String
        Dim symbol As Integer
        Dim tmpstr As String

        tmpstr = InString
        symbol = InStr(tmpstr, SplitString)
        If symbol <= 0 Then
            OutString = tmpstr
            SplitStr = ""
            Exit Function
        End If

        OutString = Left(tmpstr, symbol - 1)
        SplitStr = Mid(tmpstr, symbol + 1)
    End Function

End Class
