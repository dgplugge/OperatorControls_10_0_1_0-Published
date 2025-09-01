Imports System.Data.SqlClient

Public Class IsilonDBCytometers


    Private mDBConnection As IsilonDBConnection
    Public Property DBConnection() As IsilonDBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As IsilonDBConnection)
            mDBConnection = value
        End Set
    End Property


    Private mCytometerNameList As List(Of DBTableClasses.CytometerInfo)
    Public ReadOnly Property CytometerNameList() As List(Of DBTableClasses.CytometerInfo)
        Get
            If mCytometerNameList Is Nothing Then RetrieveCytometers()
            Return mCytometerNameList
        End Get
    End Property

    Private mQueryCytometers = Nothing
    Public ReadOnly Property QueryCytometers() As String
        Get
            If mQueryCytometers Is Nothing Then
                '                mQueryRunLocation = "SELECT [FCSRunLocationId],[UniqueName],[Path],[FCSRunInfoId] FROM [FCSRunsSamples].[dbo].[FCSRunLocation]"
                mQueryCytometers = "SELECT * FROM [FCSRunsSamples].[dbo].[CytometerInfo]"
            End If
            Return mQueryCytometers
        End Get
    End Property

    Private Function RetrieveCytometers() As Boolean

        RetrieveCytometers = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

        mCytometerNameList = New List(Of DBTableClasses.CytometerInfo)

        Dim SqlCom = New SqlCommand(QueryCytometers, DBConnection.MyDatabaseConnection)

        Try
            Using dr As IDataReader = SqlCom.ExecuteReader()

                While dr.Read
                    Try
                        Dim info = dr.GetValue(0)
                        Dim info1 = dr.GetValue(1)
                        Dim info2 = dr.GetValue(2)
                        Dim info3 = dr.GetValue(3)
                        Dim info4 = dr.GetValue(4)
                        mCytometerNameList.Add(New DBTableClasses.CytometerInfo(info1, info2, info3.ToString, info4.ToString))
                    Catch ex As Exception

                    End Try

                End While
                dr.Close()
                RetrieveCytometers = True

            End Using
            Catch ex As Exception

            End Try

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Public Function RetrieveCytometersX() As Boolean

        RetrieveCytometersX = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

        mCytometerNameList = New List(Of DBTableClasses.CytometerInfo)

        Try
            If DBConnection.MyDatabaseConnection.State = ConnectionState.Closed Then DBConnection.MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(QueryCytometers, DBConnection.MyDatabaseConnection)

            Dim dr = SqlCom.ExecuteReader(CommandBehavior.CloseConnection)

            While dr.Read
                For Each item In dr
                    mCytometerNameList.Add(item("CytometerName"))
                Next
            End While

            RetrieveCytometersX = True
        Catch ex As Exception

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function

    Public Sub New()



    End Sub

End Class
