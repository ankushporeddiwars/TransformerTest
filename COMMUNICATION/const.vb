'/*==========================================================
' Copyright (C) 2005 YOKOGAWA ELECTRIC CORPORATION

'ALL RIGHTS RESERVED BY YOKOGAWA ELECTRIC CORPORATION.
'THIS CODE AND INFORMATION ARE PROVIDED "AS IS" WITHOUT
'WARRANTY OF ANY KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING
'BUT NOT LIMITED TO THE IMPLIED WARRANTIES OF MERCHANTABILITY
'AND/OR FITNESS FOR A PARTICULAR PURPOSE.

'              YOKOGAWA ELECTRIC CORPORATION
'==========================================================*/
Option Strict Off
Option Explicit On

Module Consts

    '#------define crest factor-----#
    Public cFactor As String 'crest factor

    '#------Harmonic option---------#
    Public HarmonicOption As Integer

    '#-------Stuct Definations------#
    Public Structure FunStr
        Public FunctionNane As String
        Public ElementFlag As Boolean
        Public OrderFlag As Boolean
    End Structure

    '#--------------------------------------------#
    '### Var Definations ###
    '#--------------------------------------------#
    Private List1(82) As FunStr
    Private rs232baud(6) As String
    Private rs232port(4) As String

    Private ErrorInfo(12) As String
    Private rangeListAuto As String
    Private voltageList(2, 12) As String
    Private currentList(4, 19) As String

    Private eList(6) As String
    Private oList(102) As String
    Private updateRateList(9) As String

    Private nList(52) As String
    Private hlist(17) As String

    Private id As Integer
    Private element_last As Short

    '#--------------------------------------------#
    '### Properties ###
    '#--------------------------------------------#
    Public ReadOnly Property tmError(ByVal i As Integer) As String
        Get
            tmError = ErrorInfo(i)
        End Get
    End Property
    Public ReadOnly Property BaudList(ByVal i As Short) As String
        Get
            BaudList = rs232baud(i)
        End Get
    End Property
    Public ReadOnly Property PortList(ByVal i As Short) As String
        Get
            PortList = rs232port(i)
        End Get
    End Property

    Public ReadOnly Property VoltList(ByVal i As Short, ByVal j As Short) As String
        Get
            VoltList = voltageList(i, j)
        End Get
    End Property

    Public ReadOnly Property CurrList(ByVal i As Short, ByVal j As Short) As String
        Get
            CurrList = currentList(i, j)
        End Get
    End Property

    Public ReadOnly Property AutoRange() As String
        Get
            AutoRange = rangeListAuto
        End Get
    End Property

    Public ReadOnly Property ElementList(ByVal i As Short) As String
        Get
            ElementList = eList(i)
        End Get
    End Property

    Public ReadOnly Property OrderList(ByVal i As Short) As String
        Get
            OrderList = oList(i)
        End Get
    End Property

    Public ReadOnly Property RateList(ByVal i As Short) As String
        Get
            RateList = updateRateList(i)
        End Get
    End Property

    Public ReadOnly Property NmlList(ByVal i As Short) As String
        Get
            NmlList = nList(i)
        End Get
    End Property
    Public ReadOnly Property HmncList(ByVal i As Short) As String
        Get
            HmncList = hlist(i)
        End Get
    End Property

    Public Property CommID() As Integer
        Get
            CommID = id
        End Get
        Set(ByVal Value As Integer)
            id = Value
        End Set
    End Property

    Public Property LastElement() As Integer
        Get
            LastElement = element_last
        End Get
        Set(ByVal Value As Integer)
            element_last = Value
        End Set
    End Property

    Public ReadOnly Property FunList(ByVal i As Short) As String
        Get
            FunList = List1(i).FunctionNane
        End Get
    End Property

    Public ReadOnly Property ElemList(ByVal i As Short) As Boolean
        Get
            ElemList = List1(i).ElementFlag
        End Get
    End Property

    Public ReadOnly Property OrdList(ByVal i As Short) As Boolean
        Get
            OrdList = List1(i).OrderFlag
        End Get
    End Property

    '#--------------------------------------------#
    '### Initialize Vars ###
    '#--------------------------------------------#
    Public Function commConstInit() As Object
        rs232baud(0) = "1200"
        rs232baud(1) = "2400"
        rs232baud(2) = "4800"
        rs232baud(3) = "9600"
        rs232baud(4) = "19200"
        rs232baud(5) = "38400"

        rs232port(0) = "COM1"
        rs232port(1) = "COM2"
        rs232port(2) = "COM3"
        rs232port(3) = "COM4"
        Return 0
    End Function

    '#--------------------------------------------#
    '### constInit ###
    '#--------------------------------------------#
    Public Function constInit() As Object
        '===========================
        'Error Code from Tmctl
        '===========================
        'Error Number  Problem                                Solutions
        ErrorInfo(1) = "Device not found"              '   2  1 Check the wiring.
        ErrorInfo(2) = "Connection to device failed"   '   4  2 Check the wiring.
        ErrorInfo(3) = "Device not connected"          '   8  3 Connect the device using the initialization function.
        ErrorInfo(4) = "Device already connected"      '  16  4 Two connections cannot be opened.
        ErrorInfo(5) = "Incompatible PC"               '  32  5 Check the hardware you are using.
        ErrorInfo(6) = "Illegal parameter"             '  64  6 Check parameter type etc.
        ErrorInfo(7) = ""
        ErrorInfo(8) = "Send error"                    ' 256  8 Check the wiring, address, and ID.
        ErrorInfo(9) = "Receive error"                 ' 512  9 Check whether an error occurred on the device.
        ErrorInfo(10) = "Received data not block data"  '1024 10
        ErrorInfo(11) = "System error"                 '4096 11 There is a problem with the operating environment.
        ErrorInfo(12) = "Illegal device ID"            '8192 12 Use the ID of the device acquired by the initialization function.

        '===========================
        'Voltage Range List
        '===========================
        'CrestFactor = 3
        voltageList(0, 0) = "15V"
        voltageList(0, 1) = "30V"
        voltageList(0, 2) = "60V"
        voltageList(0, 3) = "100V"
        voltageList(0, 4) = "150V"
        voltageList(0, 5) = "300V"
        voltageList(0, 6) = "600V"
        voltageList(0, 7) = "1000V"
        voltageList(0, 8) = ""
        voltageList(0, 9) = ""
        voltageList(0, 10) = ""
        voltageList(0, 11) = ""

        'CrestFactor = 6
        voltageList(1, 0) = "7.5V"
        voltageList(1, 1) = "15V"
        voltageList(1, 2) = "30V"
        voltageList(1, 3) = "50V"
        voltageList(1, 4) = "75V"
        voltageList(1, 5) = "150V"
        voltageList(1, 6) = "300V"
        voltageList(1, 7) = "500V"
        voltageList(1, 8) = ""
        voltageList(1, 9) = ""
        voltageList(1, 10) = ""
        voltageList(1, 11) = ""

        rangeListAuto = "AUTO"

        '===========================
        'Current Range List
        '===========================
        'CrestFactor = 3
        currentList(0, 0) = "500mA"
        currentList(0, 1) = "1A"
        currentList(0, 2) = "2A"
        currentList(0, 3) = "5A"
        currentList(0, 4) = "10A"
        currentList(0, 5) = "20A"
        currentList(0, 6) = "30A"

        'Selecting the External Current Sensor Range
        currentList(0, 7) = "50mV"
        currentList(0, 8) = "100mV"
        currentList(0, 9) = "200mV"
        currentList(0, 10) = "500mV"
        currentList(0, 11) = "1V"
        currentList(0, 12) = "2V"
        currentList(0, 13) = "5V"
        currentList(0, 14) = "10V"
        currentList(0, 15) = ""
        currentList(0, 16) = ""
        currentList(0, 17) = ""
        currentList(0, 18) = ""

        'CrestFactor = 6
        currentList(1, 0) = "250mA"
        currentList(1, 1) = "500mA"
        currentList(1, 2) = "1A"
        currentList(1, 3) = "2.5A"
        currentList(1, 4) = "5A"
        currentList(1, 5) = "10A"
        currentList(1, 6) = "15A"

        'Selecting the External Current Sensor Range
        currentList(1, 7) = "25mV"
        currentList(1, 8) = "50mV"
        currentList(1, 9) = "100mV"
        currentList(1, 10) = "250mV"
        currentList(1, 11) = "500mV"
        currentList(1, 12) = "1V"
        currentList(1, 13) = "2.5V"
        currentList(1, 14) = "5V"
        currentList(1, 15) = ""
        currentList(1, 16) = ""
        currentList(1, 17) = ""
        currentList(1, 18) = ""

        '===========================
        'Update Rate List
        '===========================
        updateRateList(0) = "50ms"
        updateRateList(1) = "100ms"
        updateRateList(2) = "250ms"
        updateRateList(3) = "500ms"
        updateRateList(4) = "1s"
        updateRateList(5) = "2s"
        updateRateList(6) = "5s"
        updateRateList(7) = "10s"
        updateRateList(8) = "20s"

        '===========================
        'Element List
        '===========================
        eList(0) = "1"
        eList(1) = "2"
        eList(2) = "3"
        eList(3) = "4"
        eList(4) = "SIGMA"
        eList(5) = "SIGMB"

        '===========================
        'Order List
        '===========================
        oList(0) = "Total"
        oList(1) = "DC"
        oList(2) = "1"
        oList(3) = "2"
        oList(4) = "3"
        oList(5) = "4"
        oList(6) = "5"
        oList(7) = "6"
        oList(8) = "7"
        oList(9) = "8"
        oList(10) = "9"
        oList(11) = "10"
        oList(12) = "11"
        oList(13) = "12"
        oList(14) = "13"
        oList(15) = "14"
        oList(16) = "15"
        oList(17) = "16"
        oList(18) = "17"
        oList(19) = "18"
        oList(20) = "19"
        oList(21) = "20"
        oList(22) = "21"
        oList(23) = "22"
        oList(24) = "23"
        oList(25) = "24"
        oList(26) = "25"
        oList(27) = "26"
        oList(28) = "27"
        oList(29) = "28"
        oList(30) = "29"
        oList(31) = "30"
        oList(32) = "31"
        oList(33) = "32"
        oList(34) = "33"
        oList(35) = "34"
        oList(36) = "35"
        oList(37) = "36"
        oList(38) = "37"
        oList(39) = "38"
        oList(40) = "39"
        oList(41) = "40"
        oList(42) = "41"
        oList(43) = "42"
        oList(44) = "43"
        oList(45) = "44"
        oList(46) = "45"
        oList(47) = "46"
        oList(48) = "47"
        oList(49) = "48"
        oList(50) = "49"
        oList(51) = "50"
        oList(52) = "51"
        oList(53) = "52"
        oList(54) = "53"
        oList(55) = "54"
        oList(56) = "55"
        oList(57) = "56"
        oList(58) = "57"
        oList(59) = "58"
        oList(60) = "59"
        oList(61) = "60"
        oList(62) = "61"
        oList(63) = "62"
        oList(64) = "63"
        oList(65) = "64"
        oList(66) = "65"
        oList(67) = "66"
        oList(68) = "67"
        oList(69) = "68"
        oList(70) = "69"
        oList(71) = "70"
        oList(72) = "71"
        oList(73) = "72"
        oList(74) = "73"
        oList(75) = "74"
        oList(76) = "75"
        oList(77) = "76"
        oList(78) = "77"
        oList(79) = "78"
        oList(80) = "79"
        oList(81) = "80"
        oList(82) = "81"
        oList(83) = "82"
        oList(84) = "83"
        oList(85) = "84"
        oList(86) = "85"
        oList(87) = "86"
        oList(88) = "87"
        oList(89) = "88"
        oList(90) = "89"
        oList(91) = "90"
        oList(92) = "91"
        oList(93) = "92"
        oList(94) = "93"
        oList(95) = "94"
        oList(96) = "95"
        oList(97) = "96"
        oList(98) = "97"
        oList(99) = "98"
        oList(100) = "99"
        oList(101) = "100"

        '===========================
        'init Struct
        '===========================
        List1(0).FunctionNane = "U" '"U(Umrs/Umn/Udc/Urmn)"
        List1(0).ElementFlag = True
        List1(0).OrderFlag = True

        List1(1).FunctionNane = "I" '"I(Imrs/Imn/Idc/Irmn)"
        List1(1).ElementFlag = True
        List1(1).OrderFlag = True

        List1(2).FunctionNane = "P" '"P" 
        List1(2).ElementFlag = True
        List1(2).OrderFlag = True

        List1(3).FunctionNane = "S" '"S"
        List1(3).ElementFlag = True
        List1(3).OrderFlag = True

        List1(4).FunctionNane = "Q" '"Q"
        List1(4).ElementFlag = True
        List1(4).OrderFlag = True

        'List(5).FunctionNane = "LAMBda" '"LAMBda"
        'List(5).FunctionNane = "LAMB" '"LAMBda"
        List1(5).FunctionNane = "LAMBDA" '"LAMBda"
        List1(5).ElementFlag = True
        List1(5).OrderFlag = True

        List1(6).FunctionNane = "PHI" '"PHI"
        List1(6).ElementFlag = True
        List1(6).OrderFlag = True

        List1(7).FunctionNane = "FU" '"FreqU(fU)"
        List1(7).ElementFlag = True
        List1(7).OrderFlag = False

        List1(8).FunctionNane = "FI" '"FreqI(fI)"
        List1(8).ElementFlag = True
        List1(8).OrderFlag = False

        'List(9).FunctionNane = "UPPeak" '"U+peak(U+peak)"
        'List(9).FunctionNane = "UPP" '"U+peak(U+peak)"
        List1(9).FunctionNane = "UPPEAK" '"U+peak(U+peak)"
        List1(9).ElementFlag = True
        List1(9).OrderFlag = False

        'List(10).FunctionNane = "UMPeak" '"U-peak(U-peak)"
        'List(10).FunctionNane = "UMP" '"U-peak(U-peak)"
        List1(10).FunctionNane = "UMPEAK" '"U-peak(U-peak)"
        List1(10).ElementFlag = True
        List1(10).OrderFlag = False

        'List(11).FunctionNane = "IPPeak" '"i +peak"
        'List(11).FunctionNane = "IPP" '"i +peak"
        List1(11).FunctionNane = "IPPEAK" '"i +peak"
        List1(11).ElementFlag = True
        List1(11).OrderFlag = False

        'List(12).FunctionNane = "IMPeak" '"i -peak"
        'List(12).FunctionNane = "IMP" '"i -peak"
        List1(12).FunctionNane = "IMPEAK" '"i -peak"
        List1(12).ElementFlag = True
        List1(12).OrderFlag = False

        List1(13).FunctionNane = "CFU" '"CfU"
        List1(13).ElementFlag = True
        List1(13).OrderFlag = False

        List1(14).FunctionNane = "CFI" '"CfI"
        List1(14).ElementFlag = True
        List1(14).OrderFlag = False

        List1(15).FunctionNane = "PC" '"Pc"
        List1(15).ElementFlag = True
        List1(15).OrderFlag = False

        List1(16).FunctionNane = "TIME" '"i -Time"
        List1(16).ElementFlag = True
        List1(16).OrderFlag = False

        List1(17).FunctionNane = "WH" '"Wp"
        List1(17).ElementFlag = True
        List1(17).OrderFlag = False

        List1(18).FunctionNane = "WHP" '"Wp+"
        List1(18).ElementFlag = True
        List1(18).OrderFlag = False

        List1(19).FunctionNane = "WHM" '"Wp-"
        List1(19).ElementFlag = True
        List1(19).OrderFlag = False

        List1(20).FunctionNane = "AH" '"q"
        List1(20).ElementFlag = True
        List1(20).OrderFlag = False

        List1(21).FunctionNane = "AHP" '"q+"
        List1(21).ElementFlag = True
        List1(21).OrderFlag = False

        List1(22).FunctionNane = "AHM" '"q-"
        List1(22).ElementFlag = True
        List1(22).OrderFlag = False

        List1(23).FunctionNane = "WS" '"WS"
        List1(23).ElementFlag = True
        List1(23).OrderFlag = False

        List1(24).FunctionNane = "WQ" '"WQ"
        List1(24).ElementFlag = True
        List1(24).OrderFlag = False

        List1(25).FunctionNane = "ETA1" '"ETA1"
        List1(25).ElementFlag = False
        List1(25).OrderFlag = False

        List1(26).FunctionNane = "ETA2" '"ETA2"
        List1(26).ElementFlag = False
        List1(26).OrderFlag = False

        List1(27).FunctionNane = "ETA3" '"ETA"
        List1(27).ElementFlag = False
        List1(27).OrderFlag = False

        List1(28).FunctionNane = "ETA4" '"ETA4"
        List1(28).ElementFlag = False
        List1(28).OrderFlag = False

        '-------------F1~F20----------------
        List1(29).FunctionNane = "F1"
        List1(29).ElementFlag = False
        List1(29).OrderFlag = False

        List1(30).FunctionNane = "F2"
        List1(30).ElementFlag = False
        List1(30).OrderFlag = False

        List1(31).FunctionNane = "F3"
        List1(31).ElementFlag = False
        List1(31).OrderFlag = False

        List1(32).FunctionNane = "F4"
        List1(32).ElementFlag = False
        List1(32).OrderFlag = False

        List1(33).FunctionNane = "F5"
        List1(33).ElementFlag = False
        List1(33).OrderFlag = False

        List1(34).FunctionNane = "F6"
        List1(34).ElementFlag = False
        List1(34).OrderFlag = False

        List1(35).FunctionNane = "F7"
        List1(35).ElementFlag = False
        List1(35).OrderFlag = False

        List1(36).FunctionNane = "F8"
        List1(36).ElementFlag = False
        List1(36).OrderFlag = False

        List1(37).FunctionNane = "F9"
        List1(37).ElementFlag = False
        List1(37).OrderFlag = False

        List1(38).FunctionNane = "F10"
        List1(38).ElementFlag = False
        List1(38).OrderFlag = False

        List1(39).FunctionNane = "F11"
        List1(39).ElementFlag = False
        List1(39).OrderFlag = False

        List1(40).FunctionNane = "F12"
        List1(40).ElementFlag = False
        List1(40).OrderFlag = False

        List1(41).FunctionNane = "F13"
        List1(41).ElementFlag = False
        List1(41).OrderFlag = False

        List1(42).FunctionNane = "F14"
        List1(42).ElementFlag = False
        List1(42).OrderFlag = False

        List1(43).FunctionNane = "F15"
        List1(43).ElementFlag = False
        List1(43).OrderFlag = False

        List1(44).FunctionNane = "F16"
        List1(44).ElementFlag = False
        List1(44).OrderFlag = False

        List1(45).FunctionNane = "F17"
        List1(45).ElementFlag = False
        List1(45).OrderFlag = False

        List1(46).FunctionNane = "F18"
        List1(46).ElementFlag = False
        List1(46).OrderFlag = False

        List1(47).FunctionNane = "F19"
        List1(47).ElementFlag = False
        List1(47).OrderFlag = False

        List1(48).FunctionNane = "F20"
        List1(48).ElementFlag = False
        List1(48).OrderFlag = False

        '------------MV motor function-----------

        'List(49).FunctionNane = "SPEed" '"Speed"
        'List(49).FunctionNane = "SPE" '"Speed"
        List1(49).FunctionNane = "SPEED" '"Speed"
        List1(49).ElementFlag = False
        List1(49).OrderFlag = False

        'List(50).FunctionNane = "TORQue" '"Torque"
        'List(50).FunctionNane = "TORQ" '"Torque"
        List1(50).FunctionNane = "TORQUE" '"Torque"
        List1(50).ElementFlag = False
        List1(50).OrderFlag = False

        'List(51).FunctionNane = "SYNCsp" '"SyncSP"
        'List(51).FunctionNane = "SYNC" '"SyncSP"
        List1(51).FunctionNane = "SYNCSP" '"SyncSP"
        List1(51).ElementFlag = False
        List1(51).OrderFlag = False

        List1(52).FunctionNane = "SLIP" '"Slip"
        List1(52).ElementFlag = False
        List1(52).OrderFlag = False

        List1(53).FunctionNane = "PM" '"Pm"
        List1(53).ElementFlag = False
        List1(53).OrderFlag = False

        '---------------/DT delta computation version-------

        List1(54).FunctionNane = "DELTA1" '"DELTAF1"
        List1(54).ElementFlag = False
        List1(54).OrderFlag = False

        List1(55).FunctionNane = "DELTA2" '"DELTAF2"
        List1(55).ElementFlag = False
        List1(55).OrderFlag = False

        List1(56).FunctionNane = "DELTA3" '"DELTAF3"
        List1(56).ElementFlag = False
        List1(56).OrderFlag = False

        List1(57).FunctionNane = "DELTA4" '"DELTAF4"
        List1(57).ElementFlag = False
        List1(57).OrderFlag = False

        '-------------'/G5 /G6 optional--------------

        List1(58).FunctionNane = "PHIU" '"PHIu"
        List1(58).ElementFlag = True
        List1(58).OrderFlag = True

        List1(59).FunctionNane = "PHII" '"PHIi"
        List1(59).ElementFlag = True
        List1(59).OrderFlag = True

        List1(60).FunctionNane = "Z"
        List1(60).ElementFlag = True
        List1(60).OrderFlag = True

        List1(61).FunctionNane = "RS" '"Rs"
        List1(61).ElementFlag = True
        List1(61).OrderFlag = True

        List1(62).FunctionNane = "XS" '"Xs"
        List1(62).ElementFlag = True
        List1(62).OrderFlag = True

        List1(63).FunctionNane = "RP" '"Rp"
        List1(63).ElementFlag = True
        List1(63).OrderFlag = True

        List1(64).FunctionNane = "XP" '"Xp"
        List1(64).ElementFlag = True
        List1(64).OrderFlag = True

        List1(65).FunctionNane = "UHDF" '"Uhdf"
        List1(65).ElementFlag = True
        List1(65).OrderFlag = True

        List1(66).FunctionNane = "IHDF" '"Ihdf"
        List1(66).ElementFlag = True
        List1(66).OrderFlag = True

        List1(67).FunctionNane = "PHDF" '"Phdf"
        List1(67).ElementFlag = True
        List1(67).OrderFlag = True

        'Harmonics Data Function but NO ORDER SETTINGS

        List1(68).FunctionNane = "UTHD" '"Uthd"
        List1(68).ElementFlag = True
        List1(68).OrderFlag = False

        List1(69).FunctionNane = "ITHD" '"Ithd"
        List1(69).ElementFlag = True
        List1(69).OrderFlag = False

        List1(70).FunctionNane = "PTHD" '"Pthd"
        List1(70).ElementFlag = True
        List1(70).OrderFlag = False

        List1(71).FunctionNane = "UTHF" '"Uthf"
        List1(71).ElementFlag = True
        List1(71).OrderFlag = False

        List1(72).FunctionNane = "ITHF" '"Ithf"
        List1(72).ElementFlag = True
        List1(72).OrderFlag = False

        List1(73).FunctionNane = "UTIF" '"Utif"
        List1(73).ElementFlag = True
        List1(73).OrderFlag = False

        List1(74).FunctionNane = "ITIF" '"Itif"
        List1(74).ElementFlag = True
        List1(74).OrderFlag = False

        List1(75).FunctionNane = "HVF" '"Hvf"
        List1(75).ElementFlag = True
        List1(75).OrderFlag = False

        List1(76).FunctionNane = "HCF" '"Hcf"
        List1(76).ElementFlag = True
        List1(76).OrderFlag = False

        List1(77).FunctionNane = "PHI_U1U2" '"PHIU1-U2"
        List1(77).ElementFlag = True
        List1(77).OrderFlag = False

        List1(78).FunctionNane = "PHI_U1U3" '"PHIU1-U3"
        List1(78).ElementFlag = True
        List1(78).OrderFlag = False

        List1(79).FunctionNane = "PHI_U1I1" '"PHIU1-I1"
        List1(79).ElementFlag = True
        List1(79).OrderFlag = False

        List1(80).FunctionNane = "PHI_U1I2" '"PHIU1-I2"
        List1(80).ElementFlag = True
        List1(80).OrderFlag = False

        List1(81).FunctionNane = "PHI_U1I3" '"PHIU1-I3
        List1(81).ElementFlag = True
        List1(81).OrderFlag = False

        Return 0
    End Function

    '#-------------- SplitString Function ---------------#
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

    '------------------------Find functon_name positon-------------
    Public Function FinFunPos(ByVal fun As String) As Integer
        Dim i As Integer
        Dim postion As Integer
        For i = 0 To 82
            If fun = List1(i).FunctionNane Then
                postion = i
                Exit For
            End If
        Next i
        Return postion
    End Function
End Module