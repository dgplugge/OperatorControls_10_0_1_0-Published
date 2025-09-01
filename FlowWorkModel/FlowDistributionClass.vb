Public Class FlowDistributionClass

    Private Shared mRootsList = Nothing
    Private Shared mRootsRescan As Boolean = False
    Public Shared Property RootsList() As ArrayList
        Get
            If mRootsList Is Nothing Or mRootsRescan Then
                mRootsList = New ArrayList
                mRootsRescan = False
                For Each item In FlowRootClass.FlowRootList
                    Dim tst = System.IO.Path.Combine(item, "Distribution")
                    If System.IO.Directory.Exists(tst) Then mRootsList.Add(tst)
                Next
            End If
            Return mRootsList
        End Get
        Set(ByVal value As ArrayList)
            mRootsList = value
        End Set
    End Property

    Private Shared mDistributionList As ArrayList
    Private Shared mDistributionListRescan As Boolean = False
    Public Shared Property DistributionList() As ArrayList
        Get
            If mDistributionList Is Nothing Or mDistributionListRescan Then
                mDistributionListRescan = False
                mDistributionList = New ArrayList
                For Each root In RootsList
                    If Not System.IO.Directory.GetDirectories(root).Count = 0 Then
                        For Each item In System.IO.Directory.GetDirectories(root)
                            If Not mDistributionList.Contains(item) Then mDistributionList.Add(item)
                        Next
                    End If
                Next
            End If
            Return mDistributionList
        End Get
        Set(ByVal value As ArrayList)
            mDistributionList = value
        End Set
    End Property

    'Private Shared mDistributionServer As String = "//DONALD-ASUS-PC/Development"
    Private Shared mDistributionServer As String = "\\nt-eib-10-6b16\Distribution\Versions"

    Public Shared Property DistributionServer() As String
        Get
            Return mDistributionServer
        End Get
        Set(ByVal value As String)
            mDistributionServer = value
        End Set
    End Property

    Public Shared ReadOnly Property ServerUp() As Boolean
        Get
            Return System.IO.Directory.Exists(DistributionServer)
        End Get
    End Property

    Function AddNewDistribution(path As String) As Boolean

        AddNewDistribution = False
        If Not System.IO.Directory.GetFiles(path, "flow_control.cpr", IO.SearchOption.AllDirectories).Count = 0 Then
            Dim TargetPath
            If FlowModel.FlowRootClass.FlowRootList.Count = 0 Then
                ' create entire FlowRoot
                If Not FlowModel.FlowRootClass.CreateFlowRoot() Then Return False
                If Not CreateFlowDistribution() Then Return False
            Else
                If FlowDistributionClass.RootsList.Count = 0 Then
                    If Not CreateFlowDistribution() Then Return False
                End If
            End If

            ' Simply Add New Distribution
            TargetPath = System.IO.Path.Combine(FlowDistributionClass.RootsList(0), System.IO.Path.GetFileName(path))
            If Not HelperClasses.Utility.Create_Tree(TargetPath) Then Return False

            Dim TargetFile
            For Each fil In System.IO.Directory.GetFiles(path)
                TargetFile = System.IO.Path.Combine(TargetPath, System.IO.Path.GetFileName(fil))
                Try
                    System.IO.File.Copy(fil, TargetFile, True)
                Catch ex As Exception

                End Try
            Next
            mDistributionsListRescan = True

        End If


        Return True

    End Function

    Private Shared mDistributionsListRescan As Boolean = False

    Private Shared mServerDistributionList = Nothing
    Public Shared ReadOnly Property ServerDistributionList() As ArrayList
        Get
            If mServerDistributionList Is Nothing Then
                mServerDistributionList = New ArrayList
                If ServerUp Then
                    For Each item In System.IO.Directory.GetDirectories(DistributionServer)
                        mServerDistributionList.Add(item)
                    Next
                End If
            End If
            Return mServerDistributionList
        End Get
    End Property



    Private Shared mDistributionsList As ArrayList
    Public Shared Property DistributionsList() As ArrayList
        Get
            If mDistributionsList Is Nothing Or mDistributionsListRescan Then
                mDistributionsListRescan = False
                mDistributionsList = New ArrayList
                For Each root In RootsList
                    If Not System.IO.Directory.GetDirectories(root).Count = 0 Then
                        For Each item In System.IO.Directory.GetDirectories(root)
                            If Not mDistributionsList.Contains(item) Then mDistributionsList.Add(item)
                        Next
                    End If
                Next
            End If
            Return mDistributionsList
        End Get
        Set(ByVal value As ArrayList)
            mDistributionsList = value
        End Set
    End Property

    Private Shared Function CreateFlowDistribution() As Boolean
        ' Create Data area under current FlowRoot
        If FlowModel.FlowRootClass.FlowRootList.Count = 0 Then
            If Not FlowModel.FlowRootClass.CreateFlowRoot() Then Return False
        End If
        Dim target = System.IO.Path.Combine(FlowModel.FlowRootClass.FlowRootList(0), "Distribution")
        mRootsRescan = True
        Return HelperClasses.Utility.Create_Tree(target)

    End Function

End Class
