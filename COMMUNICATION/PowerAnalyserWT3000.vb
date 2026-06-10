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
            ret = tmctl.Send(0, msg)

            msg = ":NUMERIC:NORMAL:NUMBER 13"
            ret = tmctl.Send(0, msg)

            ' msg = ":NUMERIC:NORMAL:ITEM1 U,1;ITEM2 U,2;ITEM3 U,3;ITEM4 I,1;ITEM5 I,2;ITEM6 I,3;ITEM7 P,1;ITEM8 P,2;ITEM9 P,3;ITEM10 FU,1"
            msg = ":NUMERIC:NORMAL:ITEM1 URMS,1;ITEM2 URMS,2;ITEM3 URMS,3;ITEM4 I,1;ITEM5 I,2;ITEM6 I,3;ITEM7 P,1;ITEM8 P,2;ITEM9 P,3;ITEM10 FU,1;ITEM11 UMN,1;ITEM12 UMN,2;ITEM13 UMN,3"
            ret = tmctl.Send(0, msg)

            If rtn <> 0 Then
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub GetData()
        Dim rtn As Short 'return flag
        Dim msg As String 'message to be send
        Dim realLength As Integer 'real length tmctl returned
        Dim maxLength As Integer = 1000 ''480 'max length can be receive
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
        msg = ":NUMERIC:NORMAL:VALUE?"
        'ASCII:TmctlDev.TmcSend(), FLOAT:TmctlDev.TmcSendByLength()
        rtn = tmctl.Send(CommID, msg)
        ' setSendMonitor(Trim(msg))

        maxLength = 120
        'value(0) = Space(maxLength)

        rtn = tmctl.Receive(CommID, value, maxLength, realLength)



        '--Result Edit--
        Call SplitStr(value(0), vbLf, value(0))
        savedata(value.ToString)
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
