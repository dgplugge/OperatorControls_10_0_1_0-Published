Imports FcsTypeLibrary
Imports HelperClasses

Public Class LocalCache

    Private mOriginalPath
    Public ReadOnly Property OriginalPath() As String
        Get
            Return mOriginalPath
        End Get

    End Property

    Public Sub New(path As String)

        mOriginalPath = path

    End Sub

    Private Shared mCacheRoot
    Public Shared ReadOnly Property CacheRoot() As String
        Get
            If (mCacheRoot Is Nothing) Then mCacheRoot = System.IO.Path.Combine(LocalFlowRootConfig.LocalFlowRoot.FlowRoot, "Cache")
            Return mCacheRoot
        End Get

    End Property

    ' dgp rev 10/06/09 
    Public Shared ReadOnly Property CacheRootExists() As Boolean
        Get
            If (CacheRoot Is Nothing) Then Return False
            Return System.IO.Directory.Exists(CacheRoot)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Shared ReadOnly Property CacheUserExists()
        Get
            If (Not CacheRootExists) Then Return False
            If Not System.IO.Directory.Exists(CacheRoot) Then Return False
            Return (System.IO.Directory.GetDirectories(CacheRoot).Length > 0)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Shared ReadOnly Property CacheUserPath()
        Get
            If (Not CacheUserExists) Then Return Nothing
            Dim User = System.IO.Directory.GetDirectories(CacheRoot)(0)
            Return System.IO.Path.Combine(CacheRoot, User)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Shared ReadOnly Property CacheDataExists() As Boolean
        Get
            If (Not CacheRootExists) Then Return False
            Dim DataPath
            If (System.IO.Directory.GetDirectories(CacheRoot).Length = 0) Then
                DataPath = CacheRoot
            Else
                DataPath = CacheUserPath
            End If
            Return (System.IO.Directory.GetFiles(DataPath).Length > 0)

        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Shared ReadOnly Property CacheDataPath()
        Get
            If (Not CacheRootExists) Then Return ""
            If (System.IO.Directory.GetDirectories(CacheRoot).Length = 0) Then
                Return CacheRoot
            Else
                Return CacheUserPath
            End If

        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Shared Function CheckState() As FcsUploadTypes.WorkingState

        If (Not CacheRootExists) Then Return FcsUploadTypes.WorkingState.Nothing
        If (CacheUserExists) Then
            If (CacheDataExists) Then Return FcsUploadTypes.WorkingState.Both
            Return FcsUploadTypes.WorkingState.User
        Else
            If (CacheDataExists) Then Return FcsUploadTypes.WorkingState.Data
            Return FcsUploadTypes.WorkingState.Nothing
        End If

    End Function

    ' dgp rev 11/3/08 Color of Current Stage
    Public Shared ReadOnly Property StageColor() As System.Drawing.Color
        Get
            Select Case CheckState()
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.Nothing
                    Return Drawing.Color.White
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.Both
                    Return Drawing.Color.GreenYellow
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.Data
                    Return Drawing.Color.LightGoldenrodYellow
                Case FcsTypeLibrary.FcsUploadTypes.WorkingState.User
                    Return Drawing.Color.LightGoldenrodYellow
            End Select
        End Get
    End Property

    Public Sub CacheData()

        Select Case CheckState()
            Case FcsUploadTypes.WorkingState.Nothing
                CacheOriginalData()
            Case FcsUploadTypes.WorkingState.User
                CacheOriginalData()
                AssignUser(CacheUser)
            Case FcsUploadTypes.WorkingState.Data
                ClearCache()
                CacheOriginalData()
            Case FcsUploadTypes.WorkingState.Both
                ReplaceUserData()
        End Select

    End Sub

    Public Shared Sub ProcessNewUser(ByVal user)

        Select Case CheckState()
            Case FcsUploadTypes.WorkingState.Nothing
                CreateUser(user)
            Case FcsUploadTypes.WorkingState.User
                RenameUser(user)
            Case FcsUploadTypes.WorkingState.Data
                AssignUser(user)
            Case FcsUploadTypes.WorkingState.Both
                RenameUser(user)
        End Select

    End Sub

    Private Shared Function CreateUser(ByVal user) As Boolean

        If (CacheUserExists) Then
            If (user = CacheUser) Then Return True
            RenameUser(user)
        Else
            Return Utility.Create_Tree(System.IO.Path.Combine(CacheRoot, user))
        End If

    End Function

    Private Shared Function AssignUser(ByVal user) As Boolean

        AssignUser = False
        If (CreateUser(user)) Then
            MoveCache()
            AssignUser = True
        End If

    End Function

    Private Shared mCacheStatus As String
    Public Shared Property CacheStatus() As String
        Get
            Return mCacheStatus
        End Get
        Set(ByVal value As String)
            mCacheStatus = value
        End Set
    End Property

    Private Shared Function AllFCSSub(ByVal path) As Boolean

        AllFCSSub = False
        Dim item
        Dim objFCS As FCS_File
        If System.IO.Directory.Exists(path) Then
            For Each item In System.IO.Directory.GetFiles(path)
                objFCS = New FCS_File(item)
                If (Not objFCS.Valid) Then Exit Function
            Next
            AllFCSSub = True
        End If

    End Function


    Public Shared Function CacheValidate(ByVal user As String) As Boolean

        CacheValidate = False
        CacheStatus = "Directory Failure"

        If (CacheDataExists) Then
            If (AllFCSSub(CacheDataPath)) Then Return True
        End If

    End Function

    Public Shared Function CurStage() As FcsUploadTypes.Stage

        If (Not CacheRootExists) Then Return FcsUploadTypes.Stage.Nothing
        If (CacheUserExists) Then
            If (CacheDataExists) Then Return FcsUploadTypes.Stage.Ready
            Return FcsUploadTypes.Stage.UserOnly
        Else
            If (CacheDataExists) Then Return FcsUploadTypes.Stage.DataOnly
            Return FcsUploadTypes.Stage.Nothing
        End If

    End Function


    ' dgp rev 10/06/09 
    Public Shared Function ClearCache()

        Try
            Utility.DeleteTree(CacheRoot)
            mCacheRun = Nothing
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Function ReplaceUserData()

        Try
            Dim item
            For Each item In System.IO.Directory.GetFiles(System.IO.Path.Combine(CacheRoot, CacheUser))
                System.IO.File.Delete(item)
            Next
            For Each item In System.IO.Directory.GetFiles(OriginalPath)
                System.IO.File.Copy(item, System.IO.Path.Combine(CacheUserPath, System.IO.Path.GetFileName(item)))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Shared mCacheFlag As Boolean = True
    Public Shared ReadOnly Property CacheFlag As Boolean
        Get
            Return mCacheFlag
        End Get
    End Property

    Private Shared mCacheRun = Nothing
    Public Shared ReadOnly Property CacheRun As FCSRun
        Get
            If mCacheRun Is Nothing Then mCacheRun = New FCSRun(CacheDataPath)
            Return mCacheRun
        End Get
    End Property

    Public Event CacheDataFileEvent(idx As Integer, total As Integer)
    Public Event CacheDataDoneEvent(total As Integer)
    ' dgp rev 10/06/09 
    Private Function CacheOriginalData() As Boolean

        CacheOriginalData = False
        If (Utility.Create_Tree(CacheRoot)) Then
            Dim item
            Dim tot = System.IO.Directory.GetFiles(OriginalPath).Length
            Try
                Dim cnt = 0
                For Each item In System.IO.Directory.GetFiles(OriginalPath)
                    cnt += 1
                    RaiseEvent CacheDataFileEvent(cnt, tot)
                    System.IO.File.Copy(item, System.IO.Path.Combine(CacheDataPath, System.IO.Path.GetFileName(item)))
                Next
                CacheOriginalData = True
            Catch ex As Exception
            End Try
            RaiseEvent CacheDataDoneEvent(tot)
        End If
        Return CacheOriginalData

    End Function

    ' dgp rev 10/06/09 
    Private Shared Function MoveCache() As Boolean

        Dim item
        Try
            For Each item In System.IO.Directory.GetFiles(CacheRoot)
                System.IO.File.Move(item, System.IO.Path.Combine(CacheUserPath, System.IO.Path.GetFileName(item)))
            Next
            mCacheRun = Nothing
            mCacheRun = New FCSRun(CacheUserPath)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Private Shared Function RenameUser(ByVal user) As Boolean

        If user = CacheUser Then Return True
        Try
            System.IO.Directory.Move(CacheUserPath, System.IO.Path.Combine(CacheRoot, user))
            mCacheRun = Nothing
            mCacheRun = New FCSRun(CacheUserPath)
        Catch ex As Exception
            Return False
        End Try
        Return True

    End Function

    ' dgp rev 10/06/09 
    Public Shared ReadOnly Property CacheUser()
        Get
            If (Not CacheUserExists) Then Return ""
            Return System.IO.Path.GetFileNameWithoutExtension(System.IO.Directory.GetDirectories(CacheRoot)(0))
        End Get
    End Property

End Class
