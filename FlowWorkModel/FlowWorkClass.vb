Imports System.IO
Imports FCS_Classes


Public Class FlowWorkClass

    Private FCSFileList = "FCS_File.lis"

    Private Shared Function CreateFCSFileList(datapath) As Boolean

        CreateFCSFileList = False


    End Function

    Private mUserExists As Boolean
    Public Property UserExists() As Boolean
        Get
            Return mUserExists
        End Get
        Set(ByVal value As Boolean)
            mUserExists = value
        End Set
    End Property

    Private Shared mUsername As String = Environment.UserName
    Public Shared Property Username() As String
        Get
            Return mUsername
        End Get
        Set(ByVal value As String)
            mUsername = value
        End Set
    End Property

    Enum FlowRootState
        NoFlow = 0
        UserExists = 1
        DataExists = 2
        Both = 3
    End Enum

    Private mFlowRootStatus As FlowRootState
    Public Property FlowRootStatus() As FlowRootState
        Get
            If FlowRootClass.FlowRootList.Count = 0 Then
                mFlowRootStatus = FlowRootState.NoFlow
                For Each item In FlowRootClass.FlowRootList
                    If System.IO.Path.Combine(item, "Users") Then

                    End If
                Next
            End If
            Return mFlowRootStatus
        End Get
        Set(ByVal value As FlowRootState)
            mFlowRootStatus = value
        End Set
    End Property


    Private Shared mWorkRoot = Nothing
    Public Shared Property WorkRoot As String
        Get
            If mWorkRoot Is Nothing Then
                For Each item In HelperClasses.Utility.LocalDrives
                    If System.IO.Directory.Exists(System.IO.Path.Combine(item, "FlowRoot")) Then
                        Dim flow = System.IO.Path.Combine(item, "FlowRoot")
                        Dim tst = System.IO.Path.Combine(flow, "Users")
                        tst = System.IO.Path.Combine(tst, Username)

                        If System.IO.Directory.Exists(System.IO.Path.Combine(tst, "Work")) Then
                            mWorkRoot = System.IO.Path.Combine(tst, "Work")
                        End If
                    End If
                Next
            End If
            Return mWorkRoot
        End Get
        Set(value As String)
            mWorkRoot = value
        End Set
    End Property

    Private Shared mFlowDataRoot = Nothing
    Public Shared Property FlowDataRoot() As String
        Get
            If mFlowDataRoot Is Nothing Then mFlowDataRoot = FlowStructure.Data_Root
            Return mFlowDataRoot
        End Get
        Set(ByVal value As String)
            mFlowDataRoot = value
        End Set
    End Property

    Private Shared mCurWorkSession = Nothing
    Public Shared Property CurWorkSession() As WorkSession
        Get
            If mCurWorkSession Is Nothing Then mCurWorkSession = New WorkSession()
            Return mCurWorkSession
        End Get
        Set(ByVal value As WorkSession)
            mCurWorkSession = value
        End Set
    End Property

    Public Class WorkDataClass

        Private mFilePath As String

        Private mCurFcsWorkFileList As ArrayList
        Public Property CurFcsWorkFileList() As ArrayList
            Get
                Return mCurFcsWorkFileList
            End Get
            Set(ByVal value As ArrayList)
                mCurFcsWorkFileList = value
            End Set
        End Property

        Sub New()
            ' TODO: Complete member initialization 
        End Sub

        Public Property FilePath() As String
            Get
                Return mFilePath
            End Get
            Set(ByVal value As String)
                mFilePath = value
            End Set
        End Property

        Private mFileList As ArrayList
        Public Property FileList() As ArrayList
            Get
                Return mFileList
            End Get
            Set(ByVal value As ArrayList)
                mFileList = value
            End Set
        End Property

        Private mValid As Boolean
        Public ReadOnly Property Valid() As Boolean
            Get
                Return mValid
            End Get
        End Property

        Public Sub New(path As String)

            mValid = False
            If System.IO.Directory.Exists(path) Then
                mFilePath = path
                mValid = True
            End If

        End Sub

    End Class

    Public Class PersistentData

        Shared Function WorkSessionExists() As Boolean

            Return False

        End Function

    End Class

    Public Class WorkSession

        Private mValid As Boolean
        Public Property Valid() As Boolean
            Get
                Return mValid
            End Get
            Set(ByVal value As Boolean)
                mValid = value
            End Set
        End Property

        Private mWorkSessionPath = Nothing
        Public Property WorkSessionPath() As String
            Get
                If mWorkSessionPath Is Nothing Then
                    If PersistentData.WorkSessionExists Then
                    Else
                        If AnyValidWorkExists Then
                            mWorkSessionPath = AnyValidWork()
                        Else
                            mValid = False
                        End If
                    End If
                End If
                Return mWorkSessionPath
            End Get
            Set(ByVal value As String)
                mWorkSessionPath = value
            End Set
        End Property

        Private mCurWorkData = Nothing
        Public ReadOnly Property CurWorkData() As WorkDataClass
            Get
                If mCurWorkData Is Nothing Then mCurWorkData = New WorkDataClass(WorkSessionPath)
                Return mCurWorkData
            End Get
        End Property

        Private mWorkRootExists = Nothing
        Public ReadOnly Property WorkRootExists() As Boolean
            Get
                If mWorkRootExists Is Nothing Then
                    mWorkRootExists = False
                    If Not FlowStructure.RootList.Count = 0 Then
                        For Each item In FlowStructure.RootList
                            If System.IO.Directory.Exists(System.IO.Path.Combine(item, "Work")) Then
                                mWorkRoot = item
                                mWorkRootExists = True
                                Exit For
                            End If
                        Next
                    End If
                End If
                Return mWorkRootExists = Nothing
            End Get
        End Property


        Private mProjectList = Nothing
        Public Property ProjectList() As ArrayList
            Get
                If mProjectList Is Nothing Then
                    mProjectList = New ArrayList
                    If WorkRootExists Then
                        For Each item In System.IO.Directory.GetDirectories(WorkRoot)
                            mProjectList.add(System.IO.Path.GetFileNameWithoutExtension(item))
                        Next
                    End If
                End If
                Return mProjectList
            End Get
            Set(ByVal value As ArrayList)
                mProjectList = value
            End Set
        End Property

        ' dgp rev 12/2/09 Validate the work path for valid data
        Private Shared Function ValidWork(ByVal path) As Boolean

            ValidWork = False
            ' dgp rev 9/29/2010 Use the FCS List object and not hard code
            Dim objFCSList As FCS_List = New FCS_List(path)
            Dim FileList = objFCSList.List_Spec
            If (System.IO.File.Exists(FileList)) Then

                Dim sr As New StreamReader(FileList.ToString)
                While (Not sr.EndOfStream)
                    If (System.IO.File.Exists(sr.ReadLine)) Then
                        ValidWork = True
                        Exit While
                    End If
                End While
                sr.Close()

            End If

        End Function


        Private Property mAnyValidWorkExists As Boolean
        Public ReadOnly Property AnyValidWorkExists As Boolean
            Get
                If System.IO.Directory.Exists(WorkRoot) Then
                    mAnyValidWork = ""
                    mAnyValidWorkExists = False
                    If Not System.IO.Directory.GetDirectories(WorkRoot).Count = 0 Then
                        For Each proj In System.IO.Directory.GetDirectories(WorkRoot)
                            For Each sess In System.IO.Directory.GetDirectories(proj)
                                If ValidWork(sess) Then
                                    mAnyValidWork = sess
                                    mAnyValidWorkExists = True
                                End If
                            Next
                        Next
                    End If
                End If
                Return mAnyValidWorkExists
            End Get
        End Property


        Public ReadOnly Property CurWorkProject() As String
            Get
                Return System.IO.Path.GetFileNameWithoutExtension(System.IO.Path.GetDirectoryName(WorkSessionPath))
            End Get
        End Property

        Public ReadOnly Property FileListSpec As String
            Get
                Return System.IO.Path.Combine(WorkSessionPath, "fcs_files.lis")
            End Get
        End Property

        Private mFileList = Nothing
        Public Property FileList() As ArrayList
            Get
                If mFileList Is Nothing Then
                    mFileList = New ArrayList
                    If System.IO.File.Exists(FileListSpec) Then
                        Dim sr As StreamReader = New StreamReader(FileListSpec)
                        While Not sr.EndOfStream
                            mFileList.add(sr.ReadLine())
                        End While
                    End If
                End If
                Return mFileList
            End Get
            Set(ByVal value As ArrayList)
                mFileList = value
            End Set
        End Property

        Public ReadOnly Property CurWorkSession() As String
            Get
                Return System.IO.Path.GetFileNameWithoutExtension(WorkSessionPath)
            End Get
        End Property

        Private mCurUniqueSessionName As String
        Public Property CurUniqueSessionName() As String
            Get
                Return mCurUniqueSessionName
            End Get
            Set(ByVal value As String)
                mCurUniqueSessionName = value
            End Set
        End Property

        Private Function IsValid(item As String) As Boolean

            Return True

        End Function

        Private mAnyValidWork = Nothing
        Public ReadOnly Property AnyValidWork() As String
            Get
                If mAnyValidWork Is Nothing Then

                End If
                Return mAnyValidWork
            End Get
        End Property

        Private Function CreateDataList(datapath As String) As Boolean

            CreateDataList = False


        End Function

        Private mFullSessionPath As String
        Public Property FullSessionPath() As String
            Get
                Return mFullSessionPath
            End Get
            Set(ByVal value As String)
                mFullSessionPath = value
            End Set
        End Property

        Public Sub New()

        End Sub

        Public Sub New(datapath As String)

            mValid = False
            Try
                Dim objFCSRun = New FCS_Classes.FCSRun(datapath)
                If objFCSRun.Valid_Run Then
                    Dim unique = HelperClasses.Utility.Unique_Name
                    mFullSessionPath = System.IO.Path.Combine(WorkRoot, unique)
                    mFullSessionPath = System.IO.Path.Combine(mFullSessionPath, unique)
                    If HelperClasses.Utility.Create_Tree(mFullSessionPath) Then

                    End If
                End If
            Catch ex As Exception

            End Try

        End Sub
    End Class

    Private mCurFCSWorkFileList As WorkDataClass
    Public Property CurFcsWorkFileList() As WorkDataClass
        Get
            If mCurFCSWorkFileList Is Nothing Then mCurFCSWorkFileList = New WorkDataClass(CurWorkSession.WorkSessionPath)
            Return mCurFCSWorkFileList
        End Get
        Set(ByVal value As WorkDataClass)
            mCurFCSWorkFileList = value
        End Set
    End Property

    Private Shared mCurFlowWorkSession = Nothing
    Public Shared Property CurFlowWorkSession As FlowWorkClass.WorkSession
        Get
            If mCurFlowWorkSession Is Nothing Then mCurFlowWorkSession = New FlowWorkClass.WorkSession()
            Return mCurFlowWorkSession
        End Get
        Set(value As FlowWorkClass.WorkSession)
            mCurFlowWorkSession = value
        End Set
    End Property

    Private Shared mProjectList = Nothing
    Public Shared Property ProjectList() As ArrayList
        Get
            If mProjectList Is Nothing Then
                mProjectList = New ArrayList
                For Each item In System.IO.Directory.GetDirectories(WorkRoot)
                    mProjectList.add(System.IO.Path.GetFileName(item))
                Next
            End If
            Return mProjectList
        End Get
        Set(ByVal value As ArrayList)
            mProjectList = value
        End Set
    End Property

    Private mSessionList = Nothing
    Public Property SessionList() As ArrayList
        Get
            If mSessionList Is Nothing Then
                mSessionList = New ArrayList
                Dim proj = System.IO.Path.GetDirectoryName(CurWorkSession.WorkSessionPath)
                For Each item In System.IO.Directory.GetDirectories(proj)
                    mSessionList.add(System.IO.Path.GetFileName(item))
                Next
            End If
            Return mSessionList
        End Get
        Set(ByVal value As ArrayList)
            mSessionList = value
        End Set
    End Property

End Class
