
Public Class PLCEthernetReadWrite
    Public modcom As New ModComTCP.ModComTCP
    Public IPAddress As String
    Public port As String
    Public Sub New(ByVal _IPAddress As String)
        'IPAddress = _IPAddress
        port = "502"
        IPAddress = _IPAddress
        modcom.IPaddress = _IPAddress
        modcom.TCPport = 502
        modcom.DataCommBusy = False
        modcom.PLCType = ModComTCP.ModComTCP.EnPLCType.EnModbusTCP
        'modcom.IsAccessible = True
        modcom.TCPconnect()
        'modcom.TriggerSendRecMessageEvent = False

    End Sub
    Public Sub New(ByVal _IPAddress As String, ByVal _port As String)
        IPAddress = _IPAddress
        port = _port
        modcom.IPaddress = _IPAddress
        modcom.TCPport = _port
        modcom.DataCommBusy = False
        modcom.PLCType = ModComTCP.ModComTCP.EnPLCType.EnModbusTCP
        modcom.TCPconnect()
        'modcom.TriggerSendRecMessageEvent = False
    End Sub
    Public Sub ConnectPLC()
        modcom.IPaddress = IPAddress
        modcom.TCPport = port
        modcom.DataCommBusy = False
        modcom.PLCType = ModComTCP.ModComTCP.EnPLCType.EnModbusTCP
        modcom.TCPconnect()
        modcom.TriggerSendRecMessageEvent = False
    End Sub

    ''' <summary>
    ''' Replaces the modcom instance and reconnects without calling TCPClose,
    ''' which blocks indefinitely on a broken/timed-out connection.
    ''' </summary>
    Public Sub Reconnect()
        modcom = New ModComTCP.ModComTCP()
        ConnectPLC()
    End Sub
#Region "Write Word"
    ''' <summary>
    ''' This Function is to Write Word Register in PLC
    ''' Mbus is Modbus address
    ''' Value is the data to be written in PLC Register
    ''' </summary>
    ''' <param name="Mbus"></param>
    ''' <param name="Value"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Sub writeword(ByVal Mbus As String, ByVal Value As Integer)
        Dim mbusRef As String = Mbus
        Dim valObj As Object = Value
        Dim sizeRef As Short = 2 ' DLL asks for Short
        Dim ioTypeRef As Short = 0

        Try
            Dim result As Short = modcom.WritePLCtcp(mbusRef, valObj, sizeRef, ioTypeRef)
        Catch
            ' TCP connection dropped — do NOT call TCPClose (hangs on a broken socket).
            ' Replace modcom instance and retry once.
            Try
                Reconnect()
                Dim result As Short = modcom.WritePLCtcp(mbusRef, valObj, sizeRef, ioTypeRef)
            Catch
            End Try
        End Try
    End Sub
#End Region
#Region "Read Word"
    ''' <summary>
    ''' This Function is used to Read Data from PLC
    ''' Mbus is Modbus address of the register to be read from PLC
    ''' </summary>
    ''' <param name="mbus"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ReadWord(ByVal mbus As String) As String
        Try

            Dim ReadValue(5) As Integer
            Dim resp As Short
            'ConnectPLC()

            resp = modcom.ReadPLCtcp(mbus, ReadValue, 3)
            ' If resp < 0 Then
            'modcom.TCPClose()
            '_writefile(mbus, ReadValue(1))
            Return ReadValue(1)
            'Else
            '    Return resp
            'End If
        Catch ex As Exception
            ' MsgBox(ex.Message)
            Return 0
        End Try
    End Function

#End Region

#Region "PLCLOG"
    Dim _readlines() As String
    Dim _find As Boolean = False
    Sub _writefile(ByVal mbus As String, ByVal value As String)
        If System.IO.File.Exists("c:\Windows\PLCValues.dat") Then
            _readlines = System.IO.File.ReadAllLines("c:\Windows\PLCValues.dat")
            For i = 0 To _readlines.Length - 1
                If _readlines(i).Split(" ")(0).Contains(mbus) Then
                    _readlines(i) = mbus & " " & value
                    _find = True
                End If
            Next
            System.IO.File.Delete("c:\Windows\PLCValues.dat")
            System.IO.File.WriteAllLines("c:\Windows\PLCValues.dat", _readlines)
            If Not _find Then
                System.IO.File.AppendAllText("c:\Windows\PLCValues.dat", mbus & " " & value)
            End If
            _find = False
        Else
            System.IO.File.Create("c:\Windows\PLCValues.dat")
            System.IO.File.AppendAllText("c:\Windows\PLCValues.dat", mbus & " " & value)
        End If
    End Sub


#End Region

End Class
