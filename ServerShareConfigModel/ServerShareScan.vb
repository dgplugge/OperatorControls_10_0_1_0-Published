Imports System.Management

Public Class ServerShareScan

    ' dgp rev 9/13/2010
    Public Shared Function LocateSharePath(sharename As String) As String

        LocateSharePath = ""

        For idx = 0 To ShareNames.Count - 1
            If sharename.ToLower = SharePart(idx).ToString.ToLower Then
                If System.IO.Directory.Exists(ShareNames(idx)) Then
                    LocateSharePath = ShareNames(idx)
                    Exit Function
                End If
            End If
        Next

    End Function

    Private Shared mServerShareList As List(Of String)
    Public Shared Property ServerShareList() As List(Of String)
        Get
            Return mServerShareList
        End Get
        Set(ByVal value As List(Of String))
            mServerShareList = value
        End Set
    End Property
    ' dgp rev 9/13/2010
    Public Shared Sub GetSharePaths()

        mShareNames = New ArrayList
        mSharePart = New ArrayList
        mServerPart = New ArrayList

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT * FROM Win32_Share"

        ServerShareList = New List(Of String)
        For Each server In ServersList.ActiveServerList

            Dim msc As ManagementScope = New ManagementScope("\\" & server.ToString &
             "\root\cimv2")

            Dim select_query As SelectQuery = New SelectQuery(query_command)

            query = New ManagementObjectSearcher(msc, select_query)
            queryCollection = query.Get()

            Dim management_object As ManagementObject
            Dim share As String
            For Each management_object In queryCollection
                Try
                    share = management_object("Name")
                    If Not share.ToString.EndsWith("$") Then
                        If management_object("Type") = 0 Then
                            ServerShareList.Add(String.Format("\\{0}\{1}", server, share))
                        End If
                    End If
                Catch ex As Exception

                End Try
            Next management_object

        Next

    End Sub

    Private Shared mShareNames = Nothing
    Public Shared ReadOnly Property ShareNames As ArrayList
        Get
            If mShareNames Is Nothing Then GetSharePaths()
            Return mShareNames
        End Get
    End Property

    Private Shared mSharePart = Nothing
    Public Shared ReadOnly Property SharePart As ArrayList
        Get
            If mSharePart Is Nothing Then GetSharePaths()
            Return mSharePart
        End Get
    End Property

    Private Shared mServerPart = Nothing
    Public Shared ReadOnly Property ServerPart As ArrayList
        Get
            If mServerPart Is Nothing Then GetSharePaths()
            Return mServerPart
        End Get
    End Property

End Class
