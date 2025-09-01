Public Class AppsDatabase

    Private mLocalAppTableTableAdapter = Nothing
    Public ReadOnly Property LocalAppTableTableAdapter() As LocalAppsDataSetTableAdapters.LocalAppTableTableAdapter
        Get
            If mLocalAppTableTableAdapter Is Nothing Then mLocalAppTableTableAdapter = New LocalAppsDataSetTableAdapters.LocalAppTableTableAdapter
            Return mLocalAppTableTableAdapter
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private Shared mAppName As String = "App Name"
    Public Shared ReadOnly Property AppName() As String
        Get
            Return mAppName
        End Get
    End Property

    Public Sub New(name As String)

        mAppName = name

    End Sub

    Private mKeyword As String = "Keyword"
    Public Property Keyword() As String
        Get
            Return mKeyword
        End Get
        Set(ByVal value As String)
            mKeyword = value
        End Set
    End Property

    Private mKeyValue As String = "Value"
    Public Property KeyValue() As String
        Get
            Return mKeyValue
        End Get
        Set(ByVal value As String)
            mKeyValue = value
        End Set
    End Property

    Public Function InsertNewValue(key As String, val As String) As Boolean

        mKeyword = key
        mKeyValue = val
        InsertNewValue = InsertNewValue()

    End Function

    Public Function AppExists() As Boolean

        AppExists = False
        Dim info = LocalAppTableTableAdapter.ScalarQueryComputerApp(Computer, AppName)
        AppExists = Not info = 0

    End Function

    Private Sub ScanUNCList()

        Dim info = (From row In LocalAppTableTableAdapter.GetDataByComputer(Computer)).ToList

        mUNCList = (From row In info Where
           row.Keyword.Trim = "UNC" Select row.Value.Trim).ToList

    End Sub

    Private mUNCList As List(Of String)
    Public ReadOnly Property UNCList() As List(Of String)
        Get
            If mUNCList Is Nothing Then ScanUNCList()
            Return mUNCList
        End Get
    End Property

    Public Function InsertNewValue() As Boolean

        InsertNewValue = False
        Try
            LocalAppTableTableAdapter.Insert(Computer, AppName, Keyword, KeyValue)
            InsertNewValue = True
        Catch ex As Exception

        End Try

    End Function

End Class
