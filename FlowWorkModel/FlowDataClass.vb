Public Class FlowDataClass

    Private Shared mRootsList = Nothing
    Private Shared mRootsRescan As Boolean = False
    Public Shared Property RootsList() As ArrayList
        Get
            If mRootsList Is Nothing Or mRootsRescan Then
                mRootsList = New ArrayList
                mRootsRescan = False
                For Each item In FlowRootClass.FlowRootList
                    Dim tst = System.IO.Path.Combine(item, "Data")
                    If System.IO.Directory.Exists(tst) Then mRootsList.Add(tst)
                Next
            End If
            Return mRootsList
        End Get
        Set(ByVal value As ArrayList)
            mRootsList = value
        End Set
    End Property

    '    Private Shared mDataServer As String = "//DONALD-ASUS-PC/FCS Data"
    Private Shared mDataServer As String = "\\nt-eib-10-6b16\upload\FCSRun\plugged"
    Public Shared Property DataServer() As String
        Get
            Return mDataServer
        End Get
        Set(ByVal value As String)
            mDataServer = value
        End Set
    End Property

    Public Shared ReadOnly Property ServerUp() As Boolean
        Get
            Return System.IO.Directory.Exists(DataServer)
        End Get
    End Property

    Private Shared mServerRunList = Nothing
    Public Shared ReadOnly Property ServerRunList() As ArrayList
        Get
            If mServerRunList Is Nothing Then
                mServerRunList = New ArrayList
                If ServerUp Then
                    For Each item In System.IO.Directory.GetDirectories(DataServer)
                        mServerRunList.Add(item)
                    Next
                End If
            End If
            Return mServerRunList
        End Get
    End Property

    Function AddNewRun(path As String) As Boolean

        AddNewRun = False
        Dim objFCSRun As New FCS_Classes.FCSRun(path)
        If objFCSRun.Valid_Run Then
            Dim TargetPath
            If FlowModel.FlowRootClass.FlowRootList.Count = 0 Then
                ' create entire FlowRoot
                If Not FlowModel.FlowRootClass.CreateFlowRoot() Then Return False
                If Not FlowModel.FlowDataClass.CreateFlowData() Then Return False
            Else
                If FlowDataClass.RootsList.Count = 0 Then
                    If Not FlowModel.FlowDataClass.CreateFlowData() Then Return False
                End If
            End If

            ' Simply Add New Run Data
            TargetPath = System.IO.Path.Combine(FlowDataClass.RootsList(0), objFCSRun.UnassignedName)
            If Not HelperClasses.Utility.Create_Tree(TargetPath) Then Return False

            Dim TargetFile
            For Each fil In System.IO.Directory.GetFiles(path)
                TargetFile = System.IO.Path.Combine(TargetPath, System.IO.Path.GetFileName(fil))
                Try
                    System.IO.File.Copy(fil, TargetFile, True)
                Catch ex As Exception

                End Try
            Next
            mRunsListRescan = True

        End If


        Return True

    End Function

    Private Shared mRunsListRescan As Boolean = False

    Private Shared mRunsList As ArrayList
    Public Shared Property RunsList() As ArrayList
        Get
            If mRunsList Is Nothing Or mRunsListRescan Then
                mRunsListRescan = False
                mRunsList = New ArrayList
                For Each root In RootsList
                    If Not System.IO.Directory.GetDirectories(root).Count = 0 Then
                        For Each item In System.IO.Directory.GetDirectories(root)
                            If Not mRunsList.Contains(item) Then mRunsList.Add(item)
                        Next
                    End If
                Next
            End If
            Return mRunsList
        End Get
        Set(ByVal value As ArrayList)
            mRunsList = value
        End Set
    End Property

    Private Shared Function CreateFlowData() As Boolean
        ' Create Data area under current FlowRoot
        If FlowModel.FlowRootClass.FlowRootList.Count = 0 Then
            If Not FlowModel.FlowRootClass.CreateFlowRoot() Then Return False
        End If
        Dim target = System.IO.Path.Combine(FlowModel.FlowRootClass.FlowRootList(0), "Data")
        mRootsRescan = True
        Return HelperClasses.Utility.Create_Tree(target)

    End Function


End Class
