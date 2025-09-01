Imports System.Management

Public Class ServerShares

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

    Private Shared mConnectOpt = Nothing
    Public Shared ReadOnly Property ConnectOpt() As ConnectionOptions
        Get
            If mConnectOpt Is Nothing Then
                mConnectOpt = New ConnectionOptions()
                mConnectOpt.Authentication = AuthenticationLevel.[Call]
                mConnectOpt.Impersonation = ImpersonationLevel.Impersonate
                mConnectOpt.EnablePrivileges = True
            End If
            Return mConnectOpt
        End Get
    End Property

    ' dgp rev 9/13/2010
    Private Shared Sub GetSharePaths()

        mShareNames = New ArrayList
        mSharePart = New ArrayList
        mServerPart = New ArrayList

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT * FROM Win32_Share"

        For Each server In ServersList.ActiveServerList

            Try

                Dim msc As ManagementScope = New ManagementScope("\\" & server.ToString & _
                 "\root\cimv2", ConnectOpt)

                Dim select_query As SelectQuery = New SelectQuery(query_command)

                query = New ManagementObjectSearcher(msc, select_query)
                queryCollection = query.Get()

                Dim management_object As ManagementObject
                Dim name
                For Each management_object In queryCollection
                    Try
                        name = management_object("Name")
                        If Not name.ToString.EndsWith("$") Then
                            If management_object("Type") = 0 Then
                                mShareNames.Add(String.Format("\\{0}\{1}", server, name))
                                mServerPart.Add(server)
                                mSharePart.Add(name)
                            End If
                        End If
                    Catch ex As Exception

                    End Try
                Next management_object

            Catch ex As Exception

            End Try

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
