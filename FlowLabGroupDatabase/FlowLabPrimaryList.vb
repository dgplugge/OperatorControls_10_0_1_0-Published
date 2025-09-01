Public Class FlowLabPrimaryList

    Private Shared mFlowLabPrimaryInvestorsTableAdapter = Nothing
    Public Shared ReadOnly Property FlowLabPrimaryInvestorsTableAdapter() As FlowLabGroupDataSetTableAdapters.FlowLabPrimaryInvestorsTableAdapter
        Get
            If mFlowLabPrimaryInvestorsTableAdapter Is Nothing Then mFlowLabPrimaryInvestorsTableAdapter = New FlowLabGroupDataSetTableAdapters.FlowLabPrimaryInvestorsTableAdapter
            Return mFlowLabPrimaryInvestorsTableAdapter
        End Get
    End Property

    Private Shared mPrimaryInvestorsList As List(Of String)
    Public Shared ReadOnly Property PrimaryInvestorsList() As List(Of String)
        Get
            If mPrimaryInvestorsList Is Nothing Then
                mPrimaryInvestorsList = (
                    From row In FlowLabPrimaryInvestorsTableAdapter.GetData()
                    Select row.NihUser.Trim).ToList
                mPrimaryInvestorsList.Sort()
                mPrimaryInvestorsList.Insert(0, "")
            End If
            Return mPrimaryInvestorsList
        End Get
    End Property

End Class
