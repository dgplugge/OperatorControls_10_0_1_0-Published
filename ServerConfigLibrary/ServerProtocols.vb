Public Class ServerProtocols

    'Private mLabUserProtocolServerPath = Nothing
    'Public ReadOnly Property LabUserProtocolServerPath As String
    '    Get
    '        If mLabUserProtocolServerPath Is Nothing Then ScanLabUserProtocolServerPath()
    '        Return mLabUserProtocolServerPath
    '    End Get
    'End Property

    'Public ReadOnly Property DynamicLabUserProtocolServerPath As String
    '    Get
    '        ScanLabUserProtocolServerPath()
    '        Return mLabUserProtocolServerPath
    '    End Get
    'End Property

    Private mSelectedUser As String
    Public ReadOnly Property SelectedUser() As String
        Get
            Return mSelectedUser
        End Get
    End Property

    Private mActualUser As String = Environment.UserName
    Public ReadOnly Property ActualUser() As String
        Get
            Return mActualUser
        End Get
    End Property

    Public Sub New(user As String)

        mSelectedUser = user

    End Sub

    'Private mTmpPaths = Nothing
    'Public ReadOnly Property TmpPaths As ArrayList
    '    Get
    '        If mTmpPaths Is Nothing Then
    '            mTmpPaths = New ArrayList
    '            mTmpPaths.add(ServerUserRoot)
    '        End If
    '        Return mTmpPaths
    '    End Get
    'End Property

    Private Sub ScanUsers()

        mActualUserList = New List(Of String)
        If System.IO.Directory.Exists(ServerUserRoot) Then
            For Each userpath In System.IO.Directory.GetDirectories(ServerUserRoot)
                Dim username = System.IO.Path.GetFileNameWithoutExtension(userpath)
                Dim tst = System.IO.Path.Combine(userpath, "Settings")
                tst = System.IO.Path.Combine(tst, "Tables")
                If System.IO.Directory.Exists(tst) Then
                    mActualUserList.add(username)
                End If
            Next
        End If

    End Sub

    Private mActualUserList = Nothing
    Public ReadOnly Property ActualUserList() As List(Of String)
        Get
            If mActualUserList Is Nothing Then ScanUsers
            Return mActualUserList
        End Get
    End Property

    Private Shared mServerUserRoot = Nothing
    Public Shared ReadOnly Property ServerUserRoot() As String
        Get
            If mServerUserRoot Is Nothing Then
                If LocalConfigDatabase.GlobalConfig.KeyExists("UserRoot") Then
                    mServerUserRoot = LocalConfigDatabase.GlobalConfig.GetValue("UserRoot")
                End If
            End If
            Return mServerUserRoot
        End Get
    End Property

    Private mSelectedProtocolPath = Nothing
    Public ReadOnly Property SelectedProtocolPath As String
        Get
            If mSelectedProtocolPath Is Nothing Then
                mSelectedProtocolPath = System.IO.Path.Combine(ServerUserRoot, SelectedUser)
                mSelectedProtocolPath = System.IO.Path.Combine(mSelectedProtocolPath, "Settings")
                mSelectedProtocolPath = System.IO.Path.Combine(mSelectedProtocolPath, "Tables")
            End If
            Return mSelectedProtocolPath
        End Get
    End Property

    Private mActualUserProtocolPath = Nothing
    Public ReadOnly Property ActualUserProtocolPath As String
        Get
            If mActualUserProtocolPath Is Nothing Then
                mActualUserProtocolPath = System.IO.Path.Combine(ServerUserRoot, ActualUser)
                mActualUserProtocolPath = System.IO.Path.Combine(mActualUserProtocolPath, "Settings")
                mActualUserProtocolPath = System.IO.Path.Combine(mActualUserProtocolPath, "Tables")
            End If
            Return mActualUserProtocolPath
        End Get
    End Property

    Private Sub CheckDefaultProtocol()

        mDefaultProtocolExists = False
        mDefaultProtocolSpec = System.IO.Path.Combine(ServerUserRoot, "Default")
        mDefaultProtocolSpec = System.IO.Path.Combine(mDefaultProtocolSpec, "Settings")
        mDefaultProtocolSpec = System.IO.Path.Combine(mDefaultProtocolSpec, "Tables")
        If System.IO.Directory.Exists(mDefaultProtocolSpec) Then
            If Not System.IO.Directory.GetFiles(mDefaultProtocolSpec, "*.Xml").Count = 0 Then
                mDefaultProtocolSpec = System.IO.Directory.GetFiles(mDefaultProtocolSpec, "*.Xml")(0)
                mDefaultProtocolExists = True
            End If
        End If

    End Sub

    Private mDefaultProtocolSpec = Nothing
    Public ReadOnly Property DefaultProtocolSpec As String
        Get
            If mDefaultProtocolSpec Is Nothing Then CheckDefaultProtocol()
            Return mDefaultProtocolSpec
        End Get
    End Property

    Private mDefaultProtocolExists = Nothing
    Public ReadOnly Property DefaultProtocolExists As String
        Get
            If mDefaultProtocolExists Is Nothing Then CheckDefaultProtocol()
            Return mDefaultProtocolExists
        End Get
    End Property


    Private mSampleTable = Nothing
    Public ReadOnly Property SampleTable As String
        Get
            If mSampleTable Is Nothing Then
                If DefaultProtocolExists Then
                    mSampleTable = DefaultProtocolSpec
                Else
                    For Each user In System.IO.Directory.GetDirectories(ServerUserRoot)
                        Dim tst = System.IO.Path.Combine(user, "Settings")
                        tst = System.IO.Path.Combine(tst, "Tables")
                        If System.IO.Directory.Exists(tst) Then
                            If Not System.IO.Directory.GetFiles(tst, "*.Xml").Count = 0 Then
                                mSampleTable = System.IO.Directory.GetFiles(tst, "*.Xml")(0)
                                Exit For
                            End If
                        End If
                    Next
                End If
            End If
            Return mSampleTable
        End Get
    End Property


    'Private Sub ScanLabUserProtocolServerPath()

    '    mLabUserProtocolServerPath = ""
    '    If Not TmpPaths.Count = 0 Then
    '        Dim item
    '        For Each item In TmpPaths
    '            Dim test = System.IO.Path.Combine(item, SelectedUser)
    '            If System.IO.Directory.Exists(test) Then
    '                test = System.IO.Path.Combine(test, "Settings")
    '                test = System.IO.Path.Combine(test, "Tables")
    '                If System.IO.Directory.Exists(test) Then
    '                    If Not System.IO.Directory.GetFiles(test, "*.xml").Count = 0 Then
    '                        mLabUserProtocolServerPath = test
    '                        Exit For
    '                    End If
    '                End If
    '            End If
    '        Next
    '    End If

    'End Sub


End Class
