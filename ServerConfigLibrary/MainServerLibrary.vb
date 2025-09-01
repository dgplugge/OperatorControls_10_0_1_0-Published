Imports System.Management

Public Class MainServerLibrary

    Private Enum ServerTypes

        WindowsServer2003 = 0
        WindowsServer2007 = 1

    End Enum

    Private Shared ServerList As Hashtable = New Hashtable
    Public Shared ReadOnly Property ServerInfo(server As String) As ServerInfo
        Get
            If Not ServerList.ContainsKey(server) Then
                ServerList.Add(server, New ServerInfo(server))
            End If
            Return ServerList(server)
        End Get
    End Property

End Class
