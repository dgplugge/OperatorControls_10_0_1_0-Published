Imports System.IO
Imports FCS_Classes

Public Class FlowWork

    Private Shared mUsername As String = Environment.UserName
    Public Shared Property Username() As String
        Get
            Return mUsername
        End Get
        Set(ByVal value As String)
            mUsername = value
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
            If mCurWorkSession Is Nothing Then mCurWorkSession = New WorkSession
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
            If System.IO.File.Exists(path) Then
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
                                    mAnyValidWork = proj
                                End If
                            Next
                        Next
                    End If
                End If
                Return mAnyValidWork
            End Get
        End Property


        Private mCurWorkProject As String
        Public Property CurWorkProject() As String
            Get
                Return mCurWorkProject
            End Get
            Set(ByVal value As String)
                mCurWorkProject = value
            End Set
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
    Public Shared Property CurFlowWorkSession As FlowWork.WorkSession
        Get
            If mCurFlowWorkSession Is Nothing Then mCurFlowWorkSession = New FlowWork.WorkSession()
            Return mCurFlowWorkSession
        End Get
        Set(value As FlowWork.WorkSession)
            mCurFlowWorkSession = value
        End Set
    End Property

End Class
