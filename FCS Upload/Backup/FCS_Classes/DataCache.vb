Imports HelperClasses

' dgp rev 10/06/09 
Public Class DataCache

    ' dgp rev 10/06/09 
    Public Enum WorkingState
        StateError = -1
        [Nothing] = 0
        Data = 1
        User = 2
        Both = 3
    End Enum

    ' dgp rev 10/06/09 
    Private Function CreateUser(ByVal user) As Boolean

        If (CashUserExists) Then
            If (user = CashUser) Then Return True
            RenameUser(user)
        Else
            Return Utility.Create_Tree(System.IO.Path.Combine(CashRoot, user))
        End If

    End Function

    ' dgp rev 10/06/09 
    Private Function RenameUser(ByVal user) As Boolean

        Try
            System.IO.Directory.Move(CashUserPath, System.IO.Path.Combine(CashRoot, user))
        Catch ex As Exception
            Return False
        End Try
        Return True

    End Function

    ' dgp rev 10/06/09 
    Private Function MoveCash() As Boolean

        Dim item
        Try
            For Each item In System.IO.Directory.GetFiles(CashRoot)
                System.IO.File.Move(item, System.IO.Path.Combine(CashUserPath, System.IO.Path.GetFileName(item)))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Private Function AssignUser(ByVal user) As Boolean

        If (CreateUser(user)) Then
            MoveCash()
        End If

    End Function

    ' dgp rev 10/06/09 
    Private mOrigPath
    Public Property OrigPath()
        Get
            Return mOrigPath
        End Get
        Set(ByVal value)
            mOrigPath = value
        End Set
    End Property

    ' dgp rev 10/06/09 
    Private Function CashOriginalData() As Boolean

        Utility.Create_Tree(CashRoot)
        Dim item
        Try
            For Each item In System.IO.Directory.GetFiles(OrigPath)
                System.IO.File.Copy(item, System.IO.Path.Combine(CashDataPath, System.IO.Path.GetFileName(item)))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Public Function ClearCash()

        Try
            System.IO.Directory.Delete(CashRoot, True)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    ' dgp rev 10/06/09 
    Private Function ReplaceUserData()

        Try
            Dim item
            For Each item In System.IO.Directory.GetFiles(System.IO.Path.Combine(CashRoot, CashUser))
                System.IO.File.Delete(item)
            Next
            For Each item In System.IO.Directory.GetFiles(OrigPath)
                System.IO.File.Copy(item, System.IO.Path.Combine(CashUserPath, System.IO.Path.GetFileName(item)))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    ' dgp rev 10/06/09 
    Public Sub ProcessNewUser(ByVal user)

        Select Case CheckState()
            Case WorkingState.Nothing
                CreateUser(user)
            Case WorkingState.User
                RenameUser(user)
            Case WorkingState.Data
                AssignUser(user)
            Case WorkingState.Both
                RenameUser(user)
        End Select

    End Sub

    ' dgp rev 10/06/09 
    Public Sub CashData()

        Select Case CheckState()
            Case WorkingState.Nothing
                CashOriginalData()
            Case WorkingState.User
                CashOriginalData()
                AssignUser(CashUser)
            Case WorkingState.Data
                ClearCash()
                CashOriginalData()
            Case WorkingState.Both
                ReplaceUserData()
        End Select

    End Sub

    ' dgp rev 10/06/09 
    Private mCashRoot
    Public ReadOnly Property CashRoot() As String
        Get
            If (mCashRoot Is Nothing) Then mCashRoot = System.IO.Path.Combine(FlowStructure.FlowRoot, "Cash")
            Return mCashRoot
        End Get

    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CashRootExists() As Boolean
        Get
            If (CashRoot Is Nothing) Then Return False
            Return System.IO.Directory.Exists(CashRoot)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CashUserExists()
        Get
            If (Not CashRootExists) Then Return False
            Return (System.IO.Directory.GetDirectories(CashRoot).Length > 0)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CashUser()
        Get
            If (Not CashUserExists) Then Return Nothing
            Return System.IO.Path.GetFileNameWithoutExtension(System.IO.Directory.GetDirectories(CashRoot)(0))
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CashUserPath()
        Get
            If (Not CashUserExists) Then Return Nothing
            Dim User = System.IO.Directory.GetDirectories(CashRoot)(0)
            Return System.IO.Path.Combine(CashRoot, User)
        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CashDataPath()
        Get
            If (Not CashRootExists) Then Return ""
            If (System.IO.Directory.GetDirectories(CashRoot).Length = 0) Then
                Return CashRoot
            Else
                Return CashUserPath
            End If

        End Get
    End Property

    ' dgp rev 10/06/09 
    Public ReadOnly Property CashDataExists() As Boolean
        Get
            If (Not CashRootExists) Then Return False
            Dim DataPath
            If (System.IO.Directory.GetDirectories(CashRoot).Length = 0) Then
                DataPath = CashRoot
            Else
                DataPath = CashUserPath
            End If
            Return (System.IO.Directory.GetFiles(DataPath).Length > 0)

        End Get
    End Property

    ' dgp rev 10/06/09 
    Public Function CheckState() As WorkingState

        If (Not CashRootExists) Then Return WorkingState.Nothing
        If (CashUserExists) Then
            If (CashDataExists) Then Return WorkingState.Both
            Return WorkingState.User
        Else
            If (CashDataExists) Then Return WorkingState.Data
            Return WorkingState.Nothing
        End If

    End Function


End Class
