Public Class FlowRootClass

    Private Shared mFlowRootList = Nothing
    Private Shared mFlowRootRescan As Boolean = False
    Public Shared ReadOnly Property FlowRootList() As ArrayList
        Get
            If mFlowRootList Is Nothing Or mFlowRootRescan Then
                mFlowRootRescan = False
                mFlowRootList = New ArrayList
                For Each item In HelperClasses.Utility.LocalDrives
                    Dim tst = System.IO.Path.Combine(item, "FlowRoot")
                    If System.IO.Directory.Exists(tst) Then mFlowRootList.Add(tst)
                Next
            End If
            Return mFlowRootList
        End Get
    End Property

    Shared Function CreateFlowRoot() As Boolean

        Dim target = System.IO.Path.Combine(HelperClasses.Utility.LargestDrive, "FlowRoot")
        mFlowRootRescan = True
        Return HelperClasses.Utility.Create_Tree(target)

    End Function

End Class
