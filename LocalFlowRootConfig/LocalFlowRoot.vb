Public Class LocalFlowRoot

    Private Shared Sub ScanFlowRoots()

        mFlowRoot = "C:\FlowRoot"
        For Each item In HelperClasses.Utility.LocalDrives
            Dim tst = System.IO.Path.Combine(item, "FlowRoot")
            If System.IO.Directory.Exists(tst) Then mFlowRoot = tst
        Next
        HelperClasses.Utility.Create_Tree(mFlowRoot)

    End Sub

    Private Shared mFlowRoot = Nothing
    Public Shared ReadOnly Property FlowRoot() As String
        Get
            If mFlowRoot Is Nothing Then ScanFlowRoots()
            Return mFlowRoot
        End Get
    End Property

    Private Shared Sub ScanDataRoot()

        mData_Root = System.IO.Path.Combine(FlowRoot, "Data")
        HelperClasses.Utility.Create_Tree(mData_Root)

    End Sub

    Private Shared mData_Root = Nothing
    Public Shared ReadOnly Property Data_Root() As String
        Get
            If mData_Root Is Nothing Then ScanDataRoot()
            Return mData_Root
        End Get
    End Property

End Class
