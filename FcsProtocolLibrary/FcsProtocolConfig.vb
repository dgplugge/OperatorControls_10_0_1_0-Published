Imports System.IO

Public Class FcsProtocolConfig

    Public Sub New(user As String)

        mProtocolUser = user
        mServerProtocol = New ServerConfigLibrary.ServerProtocols(user)

    End Sub

    Public Sub New(user As String, test As Boolean)

        mProtocolUser = user
        mServerProtocol = New ServerConfigLibrary.ServerProtocols(user)

    End Sub
    ' dgp rev 7/7/09 Global User
    Private mProtocolUser = Environment.UserName.ToString
    Public ReadOnly Property ProtocolUser() As String
        Get
            Return mProtocolUser
        End Get
    End Property

    Private mServerProtocol As ServerConfigLibrary.ServerProtocols
    Public ReadOnly Property ServerProtocol() As ServerConfigLibrary.ServerProtocols
        Get
            Return mServerProtocol
        End Get
    End Property

    Private mDefaultProtocol = Nothing
    Public ReadOnly Property DefaultProtocol() As ServerConfigLibrary.ServerProtocols
        Get
            If mDefaultProtocol Is Nothing Then mDefaultProtocol = New ServerConfigLibrary.ServerProtocols("Default")
            Return mDefaultProtocol
        End Get
    End Property

    Public ReadOnly Property UserPathExists() As Boolean
        Get
            Return System.IO.Directory.Exists(ServerProtocol.ActualUserProtocolPath)
        End Get
    End Property

    Private mSelectProtocolServerPath = Nothing
    Public ReadOnly Property SelectProtocolServerPath() As String
        Get
            If mSelectProtocolServerPath Is Nothing Then mSelectProtocolServerPath = ServerProtocol.SelectedProtocolPath
            Return mSelectProtocolServerPath
        End Get
    End Property

    Private mActualUserProtocolServerPath = Nothing
    Public ReadOnly Property ActualUserProtocolServerPath() As String
        Get
            If mActualUserProtocolServerPath Is Nothing Then mActualUserProtocolServerPath = ServerProtocol.ActualUserProtocolPath
            Return mActualUserProtocolServerPath
        End Get
    End Property

    Private mActualUserList = Nothing
    Public ReadOnly Property ActualUserList() As List(Of String)
        Get
            If mActualUserList Is Nothing Then mActualUserList = ServerProtocol.ActualUserList
            Return mActualUserList
        End Get
    End Property

    Public Function CreateInitialUserPath() As Boolean

        CreateInitialUserPath = False
        If HelperClasses.Utility.Create_Tree(ServerProtocol.ActualUserProtocolPath) Then
            If System.IO.Directory.GetFiles(ServerProtocol.ActualUserProtocolPath).Count = 0 Then
                Dim name = System.IO.Path.GetFileName(ServerProtocol.SampleTable)
                Dim target = System.IO.Path.Combine(ServerProtocol.ActualUserProtocolPath, name)
                Try
                    System.IO.File.Copy(ServerProtocol.SampleTable, target)
                    CreateInitialUserPath = True
                Catch ex As Exception
                End Try
            End If
        End If

    End Function

    Public ReadOnly Property ServerReady() As Boolean
        Get
            Return Not ServerConfigLibrary.ServerPaths.ServerUsersSpaceRootList.Count = 0
        End Get
    End Property

    Private Sub ProtocolInfo()



    End Sub

    Private Sub DynScanProtocolFiles()

        mProtocolList = New ArrayList
        If System.IO.Directory.Exists(ServerProtocol.SelectedProtocolPath) Then
            If Not System.IO.Directory.GetFiles(ServerProtocol.SelectedProtocolPath, "*.xml").Count = 0 Then
                Dim info = New DirectoryInfo(ServerProtocol.SelectedProtocolPath)
                Dim files = info.GetFiles("*.xml").OrderBy(Function(p) p.LastWriteTime).ToArray()
                For Each item In files
                    mProtocolList.add(System.IO.Path.GetFileNameWithoutExtension(item.FullName))
                Next
            End If
        End If

    End Sub

    Private Sub ScanProtocolFiles()

        mProtocolList = New ArrayList
        If System.IO.Directory.Exists(ServerProtocol.SelectedProtocolPath) Then
            If Not System.IO.Directory.GetFiles(ServerProtocol.SelectedProtocolPath, "*.xml").Count = 0 Then
                Dim info = New DirectoryInfo(ServerProtocol.SelectedProtocolPath)
                Dim files = info.GetFiles("*.xml").OrderBy(Function(p) p.LastWriteTime).ToArray()
                For Each item In files
                    mProtocolList.add(System.IO.Path.GetFileNameWithoutExtension(item.FullName))
                Next
            End If
        End If

    End Sub

    Private mProtocolList = Nothing
    Public ReadOnly Property ProtocolList() As ArrayList
        Get
            If mProtocolList Is Nothing Then ScanProtocolFiles()
            Return mProtocolList
        End Get
    End Property

    Public ReadOnly Property DynProtocolList As ArrayList
        Get
            DynScanProtocolFiles()
            Return mProtocolList
        End Get
    End Property

End Class
