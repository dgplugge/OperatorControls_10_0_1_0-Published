Imports System.Data.SqlClient
Public Class IsilonDBSearch

    Private mMissingList = Nothing
    Public ReadOnly Property MissingList() As List(Of String)
        Get
            If mMissingList Is Nothing Then CheckDatabase()
            Return mMissingList
        End Get
    End Property

    Private mFoundList = Nothing
    Public ReadOnly Property FoundList() As List(Of String)
        Get
            If mFoundList Is Nothing Then CheckDatabase()
            Return mFoundList
        End Get
    End Property

    Private mSearchList As List(Of String)
    Public ReadOnly Property SearchList() As List(Of String)
        Get
            Return mSearchList
        End Get
    End Property

    Private mDBConnection As IsilonDBConnection
    Public Property DBConnection() As IsilonDBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As IsilonDBConnection)
            mDBConnection = value
        End Set
    End Property

    Private mQueryCurrentPath = Nothing
    Public ReadOnly Property QueryCurrentPath() As String
        Get
            If mQueryCurrentPath Is Nothing Then
                mQueryCurrentPath = "SELECT COUNT(*) FROM [FCSRunsSamples].[dbo].[FCSRunLocation] WHERE Path = @Path"
            End If
            Return mQueryCurrentPath
        End Get
    End Property

    Private Sub CheckDatabase()

        mFoundList = New List(Of String)
        mMissingList = New List(Of String)

        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Dim SqlCom = New SqlCommand(QueryCurrentPath, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@Path", SqlDbType.NVarChar).Value = ""

        For Each item In SearchList

            Try
                SqlCom.Parameters("@Path").Value = item
                If SqlCom.ExecuteScalar() = 0 Then
                    mMissingList.add(item)
                Else
                    mFoundList.add(item)
                End If

            Catch ex As Exception

            End Try

        Next

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Sub
    Public Sub New(lst As List(Of String))

        mSearchList = lst

    End Sub

End Class
