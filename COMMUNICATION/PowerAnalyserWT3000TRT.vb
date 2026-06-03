Imports System.Text

' TRT-only partial extension of PowerAnalyser.
' Adds GetDataTRT() and C1TRT/C2TRT/C3TRT/V1TRT/V2TRT/V3TRT/W1TRT/W2TRT/W3TRT/FreqTRT properties.
' No existing file in COMMUNICATION is modified; TRT code calls these new members.
Partial Public Class PowerAnalyser

    Private _trtValues() As String  ' isolated from WT230's strvalue field

    ''' <summary>
    ''' Read one WT3000 sample for Temperature Rise Test.
    ''' Uses a corrected parse (full response string, not first char) and
    ''' handles any number of returned values — missing fields default to "0".
    ''' Does NOT call savedata() so existing scanner-DB behaviour is unchanged.
    ''' </summary>
    Public Sub GetDataTRT()
        If tmctl Is Nothing Then Return

        Dim value As New StringBuilder(20000)
        Dim maxLength As Integer = 300
        Dim realLength As Integer = 0

        tmctl.Send(CommID, ":NUMERIC:NORMAL:VALUE?")
        tmctl.Receive(CommID, value, maxLength, realLength)

        ' Strip leading/trailing whitespace and any LF header line
        Dim raw As String = value.ToString().Trim()
        Dim lfPos As Integer = raw.IndexOf(vbLf)
        If lfPos >= 0 Then raw = raw.Substring(lfPos + 1).Trim()

        Dim csv() As String = raw.Split(","c)

        ' WT3000 CSV order (SetAllItemsCommand):
        '   0=URMS,1(V1)  1=URMS,2(V2)  2=URMS,3(V3)
        '   3=I,1(I1)     4=I,2(I2)     5=I,3(I3)
        '   6=P,1(W1)     7=P,2(W2)     8=P,3(W3)
        '   9=FU,1(Freq)  10=UMN,1      11=UMN,2      12=UMN,3

        ' Voltage — numeric-validated for Vrms average
        Dim v1d As Double = TrtValAt(csv, 0)
        Dim v2d As Double = TrtValAt(csv, 1)
        Dim v3d As Double = TrtValAt(csv, 2)

        ' Current — numeric-validated for Iavg average
        Dim i1d As Double = TrtValAt(csv, 3)
        Dim i2d As Double = TrtValAt(csv, 4)
        Dim i3d As Double = TrtValAt(csv, 5)

        ' Watt — numeric-validated (IsNumeric equivalent via Double.TryParse)
        Dim w1d As Double = TrtValAt(csv, 6)
        Dim w2d As Double = TrtValAt(csv, 7)
        Dim w3d As Double = TrtValAt(csv, 8)

        ' Build _trtValues in WT230 instrumentid=3 layout so index-based
        ' reads are consistent (Vrms inserted at [3], Iavg at [7]).
        '   [0]V1 [1]V2 [2]V3 [3]Vrms [4]I1 [5]I2 [6]I3 [7]Iavg [8]W1 [9]W2 [10]W3 [11]FU
        _trtValues = New String() {
            CStr(v1d),
            CStr(v2d),
            CStr(v3d),
            CStr((v1d + v2d + v3d) / 3),
            CStr(i1d),
            CStr(i2d),
            CStr(i3d),
            CStr((i1d + i2d + i3d) / 3),
            CStr(w1d),
            CStr(w2d),
            CStr(w3d),
            TrtStrAt(csv, 9)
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

    Private Function TrtStrAt(csv() As String, i As Integer) As String
        If csv.Length > i Then Return csv(i).Trim()
        Return "0"
    End Function

    Private Function TrtValAt(csv() As String, i As Integer) As Double
        If csv.Length > i Then
            Dim d As Double
            If Double.TryParse(csv(i).Trim(), d) Then Return d
        End If
        Return 0.0
    End Function

    Private Function TrtGet(idx As Integer) As String
        If _trtValues IsNot Nothing AndAlso _trtValues.Length > idx Then
            Return _trtValues(idx)
        End If
        Return "0"
    End Function

End Class
