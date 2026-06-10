Imports System.Text

' TRT-only partial extension of PowerAnalyser.
' GetDataTRT mirrors GetData() from PowerAnalyserWT3000.vb exactly —
' same commid, maxLength, SplitStr call, Val() parsing — but populates
' _trtValues in memory instead of saving to the scanner DB table.
Partial Public Class PowerAnalyser

    Private _trtValues() As String  ' isolated from WT230's strvalue field

    Public Sub GetDataTRT()
        If tmctl Is Nothing Then Return

        Dim rtn As Short
        Dim msg As String = ":NUMERIC:NORMAL:VALUE?"
        Dim realLength As Integer
        Dim maxLength As Integer
        Dim value As New StringBuilder(20000)

        rtn = tmctl.Send(commid, msg)

        maxLength = 120
        rtn = tmctl.Receive(commid, value, maxLength, realLength)

        ' Same header-strip call as GetData() for consistency
        Call SplitStr(value(0), vbLf, value(0))

        ' Parse exactly as savedata() does — comma split + Val()
        Dim str() As String = value.ToString().Split(",")

        Dim v1 As Double = Val(SafeAt(str, 0))
        Dim v2 As Double = Val(SafeAt(str, 1))
        Dim v3 As Double = Val(SafeAt(str, 2))
        Dim i1 As Double = Val(SafeAt(str, 3))
        Dim i2 As Double = Val(SafeAt(str, 4))
        Dim i3 As Double = Val(SafeAt(str, 5))
        Dim w1 As Double = Val(SafeAt(str, 6))
        Dim w2 As Double = Val(SafeAt(str, 7))
        Dim w3 As Double = Val(SafeAt(str, 8))

        ' Layout matches TRT property indices:
        '   [0]V1 [1]V2 [2]V3 [3]Vrms_avg
        '   [4]I1 [5]I2 [6]I3 [7]Iavg
        '   [8]W1 [9]W2 [10]W3 [11]Freq
        _trtValues = New String() {
            CStr(v1), CStr(v2), CStr(v3), CStr((v1 + v2 + v3) / 3),
            CStr(i1), CStr(i2), CStr(i3), CStr((i1 + i2 + i3) / 3),
            CStr(w1), CStr(w2), CStr(w3),
            SafeAt(str, 9)
        }
    End Sub

    ' ---- TRT-specific properties ----

    Public ReadOnly Property C1TRT() As String
        Get
            Return TrtGet(4)   ' I,1
        End Get
    End Property

    Public ReadOnly Property C2TRT() As String
        Get
            Return TrtGet(5)   ' I,2
        End Get
    End Property

    Public ReadOnly Property C3TRT() As String
        Get
            Return TrtGet(6)   ' I,3
        End Get
    End Property

    Public ReadOnly Property V1TRT() As String
        Get
            Return TrtGet(0)   ' URMS,1
        End Get
    End Property

    Public ReadOnly Property V2TRT() As String
        Get
            Return TrtGet(1)   ' URMS,2
        End Get
    End Property

    Public ReadOnly Property V3TRT() As String
        Get
            Return TrtGet(2)   ' URMS,3
        End Get
    End Property

    Public ReadOnly Property W1TRT() As String
        Get
            Return TrtGet(8)   ' P,1
        End Get
    End Property

    Public ReadOnly Property W2TRT() As String
        Get
            Return TrtGet(9)   ' P,2
        End Get
    End Property

    Public ReadOnly Property W3TRT() As String
        Get
            Return TrtGet(10)  ' P,3
        End Get
    End Property

    Public ReadOnly Property FreqTRT() As String
        Get
            Return TrtGet(11)  ' FU,1
        End Get
    End Property

    ' ---- private helpers ----

    Private Function SafeAt(str() As String, i As Integer) As String
        If str.Length > i Then Return str(i).Trim()
        Return "0"
    End Function

    Private Function TrtGet(idx As Integer) As String
        If _trtValues IsNot Nothing AndAlso _trtValues.Length > idx Then
            Return _trtValues(idx)
        End If
        Return "0"
    End Function

End Class
