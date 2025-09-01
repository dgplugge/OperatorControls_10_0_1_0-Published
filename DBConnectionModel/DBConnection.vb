Imports System.Data.SqlClient
Public Class DBConnection
    Public Sub New()

    End Sub

    Private mConnectionString As String = "Server=NCI-02115264;Database=FCSRunsSamples;User ID=""FlowDBAdmin"";Password=""Cell1quest!"""
    '    Private mConnectionString As String = "Server=NCI-02115264;Database=FCSRunsSamples;Trusted_Connection=Yes"
    Public ReadOnly Property ConnectionString() As String
        Get
            Return mConnectionString
        End Get
    End Property

    Private mMyDatabaseConnection = Nothing
    Public ReadOnly Property MyDatabaseConnection() As SqlConnection
        Get
            If mMyDatabaseConnection Is Nothing Then
                Try
                    mMyDatabaseConnection = New SqlConnection(ConnectionString)
                    IO.File.AppendAllText("C:\Users\Public\Documents\ConnectionLog.txt", String.Format("{0}{1}", Environment.NewLine, ConnectionString))
                Catch ex As Exception

                End Try

            End If
            Return mMyDatabaseConnection
        End Get
    End Property

End Class
