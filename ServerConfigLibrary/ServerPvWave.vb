Public Class ServerPvWave

    ' dgp rev 4/19/07 server scan flag
    Private m_scan_on_set As Boolean = False
    Public Property Scan_On_Set() As Boolean
        Get
            Return m_scan_on_set
        End Get
        Set(ByVal value As Boolean)
            m_scan_on_set = value
        End Set
    End Property

    ' dgp rev 3/27/08
    Private Shared mImpFlag As Boolean = False
    Public Shared Property ImpFlag() As Boolean
        Get
            Return mImpFlag
        End Get
        Set(ByVal value As Boolean)
            mImpFlag = value
        End Set
    End Property

    ' dgp rev 3/27/08
    Private Shared mObjImp As New RunAs_Impersonator
    Public Shared Property ObjImp() As RunAs_Impersonator
        Get
            Return mObjImp
        End Get
        Set(ByVal value As RunAs_Impersonator)
            mObjImp = value
        End Set
    End Property

    ' dgp rev 3/27/08
    Private Shared mAccount As String
    Public Shared Property Account() As String
        Get
            Return mAccount
        End Get
        Set(ByVal value As String)
            mAccount = value
        End Set
    End Property
    ' dgp rev 3/27/08
    Private Shared mPassword As String
    Public Shared Property Password() As String
        Get
            Return mPassword
        End Get
        Set(ByVal value As String)
            mPassword = value
        End Set
    End Property

    ' dgp rev 2/22/07 list of local versions
    Private Shared m_Server_List As Collection
    Public Shared ReadOnly Property Server_List() As Collection
        Get
            Return m_Server_List
        End Get
    End Property

    ' dgp rev 2/22/07 scan for local Servers
    Public Shared Sub Scan_Server_Vers()

        Dim tmp As New Collection

        If (ImpFlag) Then ObjImp.ImpersonateStart("NIH", Account, Password)
        If (System.IO.Directory.Exists(ServerPaths.ServerPVWVersionPath)) Then
            Dim item
            For Each item In System.IO.Directory.GetDirectories(ServerPaths.ServerPVWVersionPath)
                tmp.Add(System.IO.Path.GetFileName(item))
            Next
        End If
        If (ImpFlag) Then ObjImp.ImpersonateStop()

        m_Server_List = tmp

    End Sub

    ' dgp rev 2/22/07 member for local root
    Private Shared m_Server_Valid As Boolean = False
    Public Shared Property Server_Valid() As Boolean
        Get
            Return m_Server_Valid
        End Get
        Set(ByVal value As Boolean)
            m_Server_Valid = value
        End Set
    End Property

    ' dgp rev 2/22/07 member for local Server
    Private Shared m_Server_Ver As String
    Public Shared Property Server_Ver() As String
        Get
            Return m_Server_Ver
        End Get
        Set(ByVal value As String)
            m_Server_Ver = value
            Validate_Server()
        End Set
    End Property

    ' dgp rev 2/23/07 Validate the current Server path
    Public Shared Sub Validate_Server()

        Server_Valid = False

        If (ServerConfigLibrary.ServerPaths.ServerPVWVersionPath = "") Then Exit Sub
        If (Server_Ver Is Nothing) Then Exit Sub

        Dim fullpath As String = ServerConfigLibrary.ServerPaths.ServerPVWVersionPath

        fullpath = System.IO.Path.Combine(fullpath, Server_Ver)
        If (ImpFlag) Then ObjImp.ImpersonateStart("NIH", Account, Password)
        If (System.IO.Directory.Exists(fullpath)) Then
            Server_Valid = (System.IO.File.Exists(System.IO.Path.Combine(fullpath, "flow_control.cpr")))
        End If
        If (ImpFlag) Then ObjImp.ImpersonateStop()

    End Sub

    ' dgp rev 2/23/07 member for local root
    Private m_Share As String
    Public Property Share() As String
        Get
            Return m_Share
        End Get
        Set(ByVal value As String)
            ' did anything change
            If (m_Share <> value) Then
                m_Share = value
                ' when Share root changed, rescan
                If (Scan_On_Set And Not Server Is Nothing) Then
                    Scan_Server_Vers()
                    Validate_Server()
                End If
            End If
        End Set
    End Property


    ' dgp rev 2/23/07 member for local root
    '    Private m_Server As String
    Private m_Server = Nothing
    Public Property Server() As String
        Get
            Return m_Server
        End Get
        Set(ByVal value As String)
            ' did anything change
            If (m_Server <> value) Then
                m_Server = value
                ' when Server root changed, rescan
                'Scan_Server_Vers()
                'Validate_Server()
            End If
        End Set
    End Property

End Class
