Imports Microsoft.Data.SqlClient
Imports System.Text
Imports System.IO

Module Module1
    Public tsql As String
    Public varcomstr As String
    Public Flg As Boolean = True
    Public varstart As Boolean = True
    Public varinstid, RxCount As Integer
    Public RxMessage As String
    Public varscantemp As Double
    Public cmd1 As SqlCommand
    Public myStringBuilder As StringBuilder
    Public varSize As Object
    Public varBinaryPower As Object
    Public varDecValue As String
    Public varFullDecValue As Object
    Public varDispStr As Object
    Public varConvert2Bin As Object
    Public varConvert2Hex As Object
    Public varConvert2Dec As Object
    Public varHex2Bin As Object
    Public varStatCond As Object
    Public varBinString As Object
    Public binval() As Object
    Public varExpBias As Object
    Public varMaxExp As Object
    Public varMinExp As Object
    Public ht As New Hashtable
    'Result = new Array(64)
    Public varresult() As Object
    Public con1 As SqlConnection
    Public commid1 As Integer


    Public stron As String
    Public readflag As String = ""
    Public tempstr As String
    Public flagstop As Boolean = False
    Public HTRatio As New Hashtable
    Public HTVectorgroup As New Hashtable
    Public HTVectorD As New Hashtable

    Public Function splitbit(ByVal strval As String) As String
        Dim a, c, k As Integer
        Dim temp As String
        Dim temp1 As String
        c = Val(strval)
        k = 1
        temp = ""
        temp1 = ""
        Do
            a = c Mod 2
            c = Int(c / 2)
            temp = a & temp
            k = k + 1
        Loop While c >= 1
        a = Len(temp)
        If a < 8 Then
            For b = a To 7
                temp = "0" & temp
            Next
        End If
        splitbit = temp
    End Function
    Public Function btod(ByVal strval As String) As String
        Dim tmp1, ctmp1, txt6 As Integer
        tmp1 = Len(strval)
        ctmp1 = tmp1 - 1
        txt6 = 0
        For i = 0 To tmp1 - 1
            txt6 = txt6 + Val(Mid(strval, i + 1, 1)) * 2 ^ ctmp1
            ctmp1 = ctmp1 - 1
        Next
        btod = txt6
    End Function
    Public Function GetCRC(ByVal MBuffer As String) As Long
        Dim CRCValue As Long
        Dim MLength As Long
        Dim i As Integer
        Dim j As Integer
        Dim LsbSet As Boolean
        'get message length:
        MLength = Len(MBuffer)
        'initialize the CRC register:
        CRCValue = 65535
        For i = 1 To MLength
            'this routine is called for each character of a message
            CRCValue = CRCValue Xor CInt(Asc(Mid(MBuffer, i, 1)))
            'for each bit in the new character,
            'do this loop:
            For j = 1 To 8
                'determine if LSB is now a 1:
                LsbSet = ((CRCValue And 1) = 1)
                'shift the crc (buffer) one bit to the right:
                CRCValue = Int(CRCValue / 2)
                'if LSB was a 1,
                If LsbSet Then
                    'XOR buffer value with the CRC polynomial:
                    CRCValue = CRCValue Xor 40961 '&HA001
                End If
            Next j
        Next i
        GetCRC = CRCValue
    End Function
    Public Function RemoveBlanks(ByRef input1 As String) As Object
        Dim Output As Object
        Dim start1, stop1 As Object
        start1 = 1
        If Len(input1) = 0 Then
            Exit Function
        End If
        Do While ((Mid(input1, start1, 1) = "") And (start1 < Len(input1)))
            start1 = start1 + 1
        Loop
        stop1 = Len(input1)
        Do While ((Mid(input1, stop1, 1) = "") And (stop1 >= 1))
            stop1 = stop1 - 1
        Loop
        Output = Mid(input1, start1, stop1) ' input.substring(start, stop + 1)
        Return Output
    End Function
    Dim Output As Object
    Public Function Convert2Hex() As Object
        Dim numerals As Object
        Dim Index11, temp, i As Object
        numerals = "0123456789ABCDEF"
        '  //convert binary result to hex and output
        ' for (index = 0; index < this.Size; index +=4)
        For Index11 = 0 To varSize Step 4
            temp = 0
            For i = 0 To 4 'for (i = 0; i < 4; i++)
                temp = temp + ((2 ^ (3 - i)) * varresult(Index11 + i)) 'temp += pow(2, 3 - i)*this.Result[index + i]
            Next
            Output = Output + Mid(numerals, temp, 1) '.charAt(temp)
        Next
        Convert2Hex = Output
    End Function
    Dim expstr As Object
    Dim start As Object
    Public Function numStrClipOff(ByRef input1 As String, ByRef precision As Double) As Object
        Dim result As Object
        Dim Index1 As Object
        Dim signstr As Object
        Dim tempstr As Object
        Dim numerals As Object
        Dim expdelta, MSDfound, start1, expnum, locE, stop1, locDP, MSD, digits As Object
        Dim Number As Object
        numerals = "0123456789"
        tempstr = UCase(input1)
        locE = InStr(tempstr, "E") 'tempstr.indexOf("E");
        If (locE <> 0) Then
            stop1 = locE
            expstr = Mid(input1, locE + 1, Len(input1)) ' input.substring(locE + 1, input.length)
            expnum = expstr * 1
        Else
            stop1 = Len(input1)
            expnum = 0
        End If

        If (InStr(input1, ".") = 0) Then
            tempstr = Mid(input1, 1, stop1) 'input.substring(0, stop)
            tempstr = tempstr + "."
            If (Len(input1) <> stop1) Then
                tempstr = tempstr + Mid(input1, locE, Len(input1)) 'input.substring(locE, input.length)
            End If
            input1 = tempstr
            locE = locE + 1
            stop1 = stop1 + 1
        End If
        locDP = InStr(input1, ".") ' .indexOf(".");
        start1 = 1
        If (Mid(input1, start1, 1) = "-") Then
            start1 = start1 + 1
            signstr = "-"
        Else
            signstr = ""
        End If
        MSD = start1
        MSDfound = False
        Do While ((MSD < stop1) And Not (MSDfound))
            Index1 = 1
            Do While (Index1 <= Len(numerals))
                If (Mid(input1, MSD, 1) = Mid(numerals, Index1, 1)) Then
                    MSDfound = True
                    Exit Do
                End If
                Index1 = Index1 + 1
            Loop
            MSD = MSD + 1
        Loop
        MSD = MSD - 1

        If (MSDfound) Then
            expdelta = locDP - MSD
            If (expdelta > 0) Then
                expdelta = expdelta - 1
            End If
            expnum = expnum + expdelta
            expstr = "e" & Trim(Str(expnum))
        Else '//No significant digits found, value is zero
            MSD = start1
        End If
        digits = stop1 - MSD
        tempstr = Mid(input1, MSD, stop1)
        If (InStr(tempstr, ".") <> 0) Then
            digits = digits - 1
        End If
        Number = digits
        If (precision < digits) Then
            Number = precision
        End If
        tempstr = Mid(input1, MSD, MSD + Number + 1)
        If ((MSD <> start1) Or (InStr(tempstr, ".") = 0)) Then
            result = signstr
            result = result + Mid(input1, MSD, MSD + 1)
            result = result + "."
            result = result + Mid(input1, MSD + 1, MSD + Number)
            While (digits < precision)
                result = result + "0"
                digits = digits + 1
            End While
            result = result + expstr
        Else
            result = Mid(input1, 1, start + Number + 1)
            While (digits < precision)
                result = result + "0"
                digits = digits + 1
            End While
            If (Len(input1) <> stop1) Then
                result = result + Mid(input1, locE, Len(input1))
            End If
        End If
        numStrClipOff = result
    End Function
    Public Function numCutOff(ByRef input1 As Double, ByRef precision As Double) As Object
        Dim result As Object
        Dim tempstr As String
        Dim temp As Object
        temp = input1
        If (temp < 1) Then
            temp = temp + 1
        End If
        tempstr = Trim(Str(temp))
        tempstr = numStrClipOff(tempstr, precision)
        If (temp = input1) Then
            result = Mid(tempstr, 1, 2)
        Else
            result = "0"
        End If
        result = Val(result) + Val(Mid(tempstr, 1, Len(tempstr)))
        numCutOff = result
    End Function
    Public Function Convert2Dec() As Object
        Dim Output As Object
        Dim DecValue, i, dp, power As Object
        Dim s As Double
        Dim varVal As Double

        If (varSize = 32) Then
            s = 9
        Else
            s = 12
        End If
        If ((varBinaryPower < varMinExp) Or (varBinaryPower > varMaxExp)) Then
            dp = 0
            varVal = 0
        Else
            dp = -1
            varVal = 1
        End If
        For i = s To varSize - 1 '(i = s; i < this.Size; i++)
            varVal = varVal + Val(varresult(i)) * (2 ^ (dp + s - i))
        Next
        DecValue = varVal * (2 ^ varBinaryPower)
        varFullDecValue = DecValue
        If (varSize = 32) Then

            s = 8
            If (varVal > 0) Then

                power = System.Math.Round(System.Math.Log(DecValue) / 2.302)
                DecValue = DecValue + 0.5 * (10 ^ (power - s + 1))
                varVal = varVal + 0.00000005
            End If

        Else
            s = 17
        End If
        If (varresult(0) = 1) Then
            DecValue = -DecValue
            varFullDecValue = -varFullDecValue
        End If
        '//the system refuses to display negative "0"s with a minus sign
        varDecValue = Trim(CStr(DecValue))
        If ((varDecValue = "0") And (varresult(0) = 1)) Then
            varDecValue = "-" & varDecValue
        End If
        varDecValue = numStrClipOff(varDecValue, s)
        Output = numCutOff(varVal, s)
        Convert2Dec = Output
    End Function
    Public Function ieee(ByRef Size As Object) As Object
        Dim varMinUnnormExp As Object
        varSize = Size
        varBinaryPower = 0
        varDecValue = ""
        varFullDecValue = 0
        varDispStr = ""
        '  varConvert2Bin = Convert2Bin   '//convert input to bin.
        ' varConvert2Hex = Convert2Hex   '//convert bin. to hex.
        ' varConvert2Dec = Convert2Dec   '//convert bin. significand to dec.
        ' varHex2Bin = Hex2Bin           '//convert hex. to bin.
        varStatCond = "normal"
        varBinString = ""
        ' // 1 (carry bit) + 1023 + 1 + 1022 + 53 + 2 (round bits)
        ReDim binval(2102)
        ' varBinVal = new Array(2102)    //Binary Representation
        If (Size = 32) Then
            varExpBias = 127
            varMaxExp = 127
            varMinExp = -126
            varMinUnnormExp = -149
            'this.Result = new Array(32)
            ReDim varresult(32)
        ElseIf (Size = 64) Then
            varExpBias = 1023
            varMaxExp = 1023
            varMinExp = -1022
            varMinUnnormExp = -1074
            'Result = new Array(64)
            ReDim varresult(64)
        End If
        Return True
    End Function
    Public Function compute(ByRef obj As String, ByRef rounding As Boolean, ByRef vart As Short) As Object
        Dim ieee64 As Object
        Dim vardec32 As Object
        Dim varentered As Object
        Dim vardec32sig As Object
        Dim varbinpwr32f As Object
        Dim varbinpwr32 As Object
        Dim varstat32 As Object
        Dim varbin32_9 As Object
        Dim varbin32_1 As Object
        Dim varbin32_0 As Object
        Dim ieee32 As Object '{
        If vart = 32 Then
            ieee32 = ieee(vart)
            varBinString = Hex2Bin(obj)
            If (varBinString <> "exit") Then
                varbin32_0 = Mid(varBinString, 1, 1)
                varbin32_1 = Mid(varBinString, 2, 9)
                If ((varBinaryPower < varMinExp) Or (varBinaryPower > varMaxExp)) Then
                    varbin32_9 = "  "
                    varbin32_9 = varbin32_9 + Mid(varBinString, 10, 10)
                    varbin32_9 = varbin32_9 + "."
                    varbin32_9 = varbin32_9 + Mid(varBinString, 11, 32)
                Else
                    varbin32_9 = "1 ."
                    varbin32_9 = varbin32_9 + Mid(varBinString, 10, 32)
                End If
                varstat32 = varStatCond
                varbinpwr32 = varBinaryPower
                varbinpwr32f = varBinaryPower + varExpBias
                vardec32sig = Convert2Dec()
                If (varDispStr <> "") Then
                    varentered = varDispStr
                    vardec32 = varDispStr
                    vardec32sig = ""
                Else
                    varentered = varFullDecValue
                    vardec32 = varDecValue
                End If
            End If
        ElseIf vart = 64 Then
            ieee64 = ieee(64)
            varBinString = Hex2Bin(obj)
            If (varBinString <> "exit") Then
                varbin32_0 = Mid(varBinString, 1, 1)
                varbin32_1 = Mid(varBinString, 2, 12)
                If ((varBinaryPower < varMinExp) Or (varBinaryPower > varMaxExp)) Then
                    varbin32_9 = "  "
                    varbin32_9 = varbin32_9 + Mid(varBinString, 12, 13)
                    varbin32_9 = varbin32_9 + "."
                    varbin32_9 = varbin32_9 + Mid(varBinString, 13, 64)
                Else
                    varbin32_9 = "1 ."
                    varbin32_9 = varbin32_9 + Mid(varBinString, 12, 64)
                End If
                varstat32 = varStatCond
                varbinpwr32 = varBinaryPower
                varbinpwr32f = varBinaryPower + varExpBias
                vardec32sig = Convert2Dec()
                If (varDispStr <> "") Then
                    varentered = varDispStr
                    vardec32 = varDispStr
                    vardec32sig = ""
                Else
                    varentered = varFullDecValue
                    vardec32 = varDecValue
                End If
            End If
        End If
        Return vardec32
    End Function
    Dim varMinUnnormExp As Object
    Dim zeroFirst, bias, binexpnt, i, Index1, nibble, cnst, index2, zeroRest As Object
    Public Function Hex2Bin(ByRef input1 As String) As Object
        Dim temp As Object
        Dim Output As Object
        Dim numerals As Object
        '  output = new String()                 //Output
        ' numerals = new String()
        Dim binexpnt2, index3 As Object
        cnst = 2102 '  // 1 (carry bit) + 1023 + 1 + 1022 + 53 + 2 (round bits)
        bias = 1024
        ' //init
        numerals = "0123456789ABCDEF"
        'for (index1 = 0; index1 < cnst; index1++)  this.BinVal[index1] = 0
        For Index1 = 0 To cnst
            binval(Index1) = 0
        Next
        'for (index1 = 0; index1 < this.Size; index1++)  this.Result[index1] = 0
        For Index1 = 0 To varSize
            varresult(Index1) = 0
        Next
        'With (Math)
        input1 = RemoveBlanks(input1)
        If Len(input1) > (varSize / 4) Then
            MsgBox("too many hex digits")
            Output = "exit"
            Hex2Bin = Output
            Exit Function
        ElseIf (Len(input1) < (varSize / 4)) Then
            MsgBox("too few hex digits")
            Output = "exit"
            Hex2Bin = Output
            Exit Function
        Else
            input1 = UCase(input1)
            'for (index1 = 0; index1 < this.Size; index1 +=4)
            For Index1 = 0 To varSize - 1 Step 4
                'nibble = numerals.indexOf(input.charAt(index1 / 4))
                nibble = InStr(numerals, Mid(input1, (Index1 / 4) + 1, 1)) - 1 ' .charAt(index1 / 4))
                If (nibble = -1) Then
                    'MsgBox ("invalid hex digit")
                    Output = "exit"
                    Hex2Bin = Output
                    Exit Function
                End If
                temp = nibble / 16
                For i = 0 To 3
                    temp = temp * 2
                    If (temp >= 1) Then
                        varresult(Index1 + i) = 1
                        temp = temp - 1
                    Else
                        varresult(Index1 + i) = 0
                    End If
                Next
            Next
        End If
        '//obtain exponent value
        binexpnt = 0
        If (varSize = 32) Then
            index2 = 9
        Else
            index2 = 12
        End If
        'for (index1 = 1; index1 < index2; index1++)
        For Index1 = 1 To index2
            binexpnt = binexpnt + (Val(varresult(Index1)) * 2 ^ (index2 - Index1 - 1)) 'pow(2, index2 - index1 - 1))
        Next
        binexpnt = Fix(binexpnt) - varExpBias '//bias
        varBinaryPower = binexpnt
        Index1 = bias - binexpnt
        '//regular normalized numbers
        If ((binexpnt >= varMinExp) And (binexpnt <= varMaxExp)) Then
            '//the encoding's hidden 1 is inserted
            binval(Index1) = 1
            Index1 = Index1 + 1
        End If '}//if normalized numbers
        index3 = Index1
        '//copy the input
        If (varresult(index2) = 0) Then
            zeroFirst = True
        End If
        binval(Index1) = varresult(index2)
        index2 = index2 + 1 '++
        Index1 = Index1 + 1 '++
        zeroRest = True
        Do While ((index2 < varSize) And (Index1 < cnst))
            If (varresult(index2) = 1) Then
                zeroRest = False
            End If
            binval(Index1) = varresult(index2)
            index2 = index2 + 1 '++
            Index1 = Index1 + 1 '++
        Loop  '
        '//find most significant bit of significand
        '//for the actual denormalized exponent test for zero
        Do While ((index3 < cnst) And (binval(index3) <> 1))
            index3 = index3 + 1
        Loop
        binexpnt2 = bias - index3
        '//zero and denormalized numbers
        If (binexpnt < varMinExp) Then
            If (binexpnt2 = bias - cnst) Then
                '//value is truely zero
                varStatCond = "normal"
            ElseIf (binexpnt2 < varMinUnnormExp) Then
                varStatCond = "underflow"
            Else
                varStatCond = "denormalized"
            End If
            '}//if zero or denormalized
            '//max exponent for this precision
        ElseIf (binexpnt > varMaxExp) Then
            If (zeroFirst And zeroRest) Then
                '//Infinity
                varStatCond = "overflow"
                varDispStr = "Infinity"
                '}//if Infinity
            ElseIf (Not (zeroFirst) And zeroRest And (varresult(0) = 1)) Then
                '//Indeterminate quiet NaN
                varStatCond = "quiet"
                varDispStr = "Indeterminate"
                '}//if Indeterminate quiet NaN (else if section)
            ElseIf (Not (zeroFirst)) Then
                '//quiet NaN
                varStatCond = "quiet"
                varDispStr = "NaN"
                '}//if quiet NaN (else if section)
            Else
                '  //signaling NaN
                varStatCond = "signaling"
                varDispStr = "NaN"
            End If '}//if signaling NaN (else section)
            If ((varresult(0) = 1) And (varDispStr <> "Indeterminate")) Then
                varDispStr = "-" + varDispStr
            End If
        End If '}//if max exponent (else if section)
        '//output binary result
        Output = ""
        'for (index1 = 0; index1 < this.Size; index1++)
        For Index1 = 0 To varSize - 1
            Output = Output + Trim(Str(varresult(Index1)))
        Next
        'return output
        Hex2Bin = Output
        ' }//with Math
    End Function

    Function funInstID(ByVal instrumenttype As String) As Integer
        Try
            Dim InstId As Integer
            InstId = GetDataTable("select Id from InstrumentSettings where instrumenttype='" + instrumenttype + "'").Rows(0)(0)
            Return IIf(IsDBNull(InstId), 0, InstId)
        Catch ex As Exception

        End Try
    End Function

    Function CountStrings(ByVal longstring As String, ByVal targetstring As String)
        Dim position As Integer
        Dim Count As Integer
        position = 1


        Do While InStr(position, longstring, targetstring)
            position = InStr(position, longstring, targetstring) + 1
            Count = Count + 1
        Loop
        CountStrings = Count
    End Function

#Region "Log file"
    Public Function WriteLog(ByVal ex As Exception, ByVal Name As String) As Boolean
        Try
            Dim objFileName As String = "ErrorLog.txt"
            If Not File.Exists(objFileName) Then
                File.Create(objFileName).Dispose()
            End If
            Using sw As New StreamWriter(File.Open(objFileName, FileMode.Append))
                Dim line = Environment.NewLine + Environment.NewLine
                Dim Errormsg As String = Convert.ToString(ex.Message)
                Dim ErrorDetail As String = Convert.ToString(ex.StackTrace)
                sw.WriteLine("-----------Exception Details on " & " " + DateTime.Now.ToString() & "-----------------")
                sw.WriteLine("-------------------------------------------------------------------------------------")
                sw.WriteLine("Form Name : " & " " & Name & line)
                sw.WriteLine("Error : " & " " & Errormsg & line)
                sw.WriteLine("Error Detail : " & " " & ErrorDetail)
                sw.WriteLine("--------------------------------*End*------------------------------------------")
                sw.WriteLine(line)
            End Using
            Return True
        Catch exr As Exception
            MsgBox(Convert.ToString(exr.Message))
            Return False
        End Try
    End Function
#End Region
End Module
