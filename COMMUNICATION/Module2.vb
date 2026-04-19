Imports System.Data

Imports Microsoft.Data.SqlClient
Imports System.Configuration
Module Module2
    Dim Cmd As SqlCommand
    Dim Ds As New DataSet
    Dim Dr As SqlDataReader
    Dim Da As SqlDataAdapter
    Public varcomputername As String
    Public Ans As String
    Public VarVector As String
    Public VarRefSTD As String
    Public VarNormal(), StrParam(3) As String
    Public mrec As String
    Public StrVectorSelected, strparamkey As String
    Public DtTernot As DataTable
    Public BoolNeutral, BoolSingle As Boolean
    Public TestKey As String = "0"
    Public VarPrint As Integer = -1
    Public MVAKVA
    Public MVAKVAval 'Used to convert MVA value to KVA.
    'Dim SrNo as
#Region "Global Variables"
    Public WorkOrderNo As String = ""
    Public JobRating As String = ""
    Public Mno As String = ""
    Public wflag As Integer
    Public ReportApp As String = "TTP Reports"
    'Public BulkMainID As Integer
    Public Vectorkey As String
    Public BoolShortReport As Boolean
    'Public root3 As Double = 1.732
    Public PortName As String = ""
#End Region
#Region "LoginInfo"
    Public CompName As String
    Public UserID, UserTest As String
    '// UserID is used for current user
    '// UserTest is referred to the user who tested
    Public LogIn As Boolean
#End Region
#Region "data function GetDataTable"
    ''' <summary>
    ''' This Function return a DataTable
    ''' </summary>
    '''  <param name="SQLStatement">SQL Statement to Retrive Data</param>
    ''' <returns>SQL Statement to Retrive Data</returns>
    Public Function GetDataTable(ByVal SQLStatement As String) As DataTable
        Dim Dt As New DataTable
        Dt.Clear()
        Da = New SqlDataAdapter(SQLStatement, con1)
        Da.Fill(Dt)
        Return Dt
    End Function

#End Region
#Region "data function GetDataSet"
    ''' <summary>
    ''' This Function return a DataSet use ;(SemiColan) to Separate Sql Statments 
    ''' </summary>
    '''  <param name="SQLStatemnt">SQL Statement to Retrive Data</param>
    ''' <returns>SQL Statement to Retrive Data</returns>
    Public Function GetDataSet(ByVal SQLStatemnt As String) As DataSet
        Ds.Tables.Clear()
        Da = New SqlDataAdapter(SQLStatemnt, con1)
        Da.Fill(Ds)
        Return Ds
    End Function
#End Region
#Region "data function Insert, Update, Delete"
    ''' <summary>
    '''  This Function return No. of Rows Insert, Update, Delete using Transaction
    ''' </summary>
    ''' <param name="SQLStatemnt">SQL Statement to Insert, Update, Delete Data</param>
    ''' <param name="TestDate">Test Date [Optional] </param>
    ''' <returns>SQL Statement to Insert, Update, Delete Data using Transaction</returns>
    ''' <remarks></remarks>
    Public Function UpdateData(ByVal SQLStatemnt As String, Optional ByVal TestDate As String = "") As Integer
        Cmd = New SqlCommand(SQLStatemnt, con1)

        Dim RowsEffected As Integer
        'IIf(Con.State = ConnectionState.Open, Con.Close(), Con.Open())
        If Not con1.State = ConnectionState.Open Then
            con1.Open()
        End If
        RowsEffected = Cmd.ExecuteNonQuery()
        If Not con1.State = ConnectionState.Closed Then
            con1.Close()
        End If

        'If Not TestDate = "" Then
        '    If Not con1.State = ConnectionState.Open Then
        '        con1.Open()
        '    End If
        '    Cmd.CommandText = "update test set testdate='" + TestDate + "' where srno='" + SerialNo + "' and mno='" + Mno + "' "
        '    RowsEffected = Cmd.ExecuteNonQuery()
        '    If Not con1.State = ConnectionState.Closed Then
        '        con1.Close()
        '    End If
        'End If

        Return RowsEffected
    End Function
    ''' <summary>
    '''  This Function return No. of Rows Insert, Update, Delete using Transaction
    ''' </summary>
    ''' <param name="SQLStatemnt">SQL Statement to Insert, Update, Delete Data</param>
    ''' <param name="MySqlTransaction">SQL Transaction to secure data </param>
    ''' <returns>SQL Statement to Insert, Update, Delete Data using Transaction</returns>
    ''' <remarks></remarks>
    Public Function UpdateData(ByVal SQLStatemnt As String, ByVal MySqlTransaction As SqlTransaction) As Integer
        Try
            Cmd = New SqlCommand(SQLStatemnt, con1, MySqlTransaction)
            Dim RowsEffected As Integer

            'Con.Open()
            RowsEffected = Cmd.ExecuteNonQuery()
            'Con.Close()
            Return RowsEffected
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    ''''' <summary>
    ''''' This Function return No. of Rows Insert, Update, Delete
    ''''' </summary>
    '''''  <param name="SQLStatemnt">SQL Statement to Insert, Update, Delete Data</param>
    ''''' <returns>SQL Statement to Insert, Update, Delete Data</returns>
    ''Public Function UpdateData(ByVal SQLStatemnt As String) As Integer
    ''    Cmd = New SqlCommand(SQLStatemnt, Con)
    ''    Dim RowsEffected As Integer
    ''    'IIf(Con.State = ConnectionState.Open, Con.Close(), Con.Open())
    ''    If Not Con.State = ConnectionState.Open Then
    ''        Con.Open()
    ''    End If
    ''    RowsEffected = Cmd.ExecuteNonQuery()
    ''    If Not Con.State = ConnectionState.Closed Then
    ''        Con.Close()
    ''    End If
    ''    Return RowsEffected
    ''End Function
#End Region
#Region "Data Function to GetFirstColumn"
    ''' <summary>
    ''' This Function returns First Column from First Row i.e only one value which is String or Integer
    ''' </summary>
    ''' <param name="SQLStatement">SQL Statement to Retrive Data</param>
    ''' <returns>returns only one value</returns>
    ''' <remarks></remarks>
    Public Function GetFirstData(ByVal SQLStatement As String)
        con1.Open()
        Cmd = New SqlCommand(SQLStatement, con1)
        Dim FirstData = Cmd.ExecuteScalar
        con1.Close()
        Return FirstData
    End Function
#End Region
End Module
