Public Class OperatorPresenter

    Private mOperatorView = Nothing
    Public Property OperatorView() As OperatorView.OperatorView
        Get
            If mOperatorView Is Nothing Then mOperatorView = New OperatorView.OperatorView
            Return mOperatorView
        End Get
        Set(value As OperatorView.OperatorView)
            mOperatorView = value
        End Set
    End Property

    Private mFlowLabOperatorsTableAdapter = Nothing
    Public ReadOnly Property FlowLabOperatorsTableAdapter() As OperatorLeaveDatabase.OperatorLeaveDataSetTableAdapters.FlowLabOperatorsTableAdapter
        Get
            If mFlowLabOperatorsTableAdapter Is Nothing Then mFlowLabOperatorsTableAdapter = New OperatorLeaveDatabase.OperatorLeaveDataSetTableAdapters.FlowLabOperatorsTableAdapter
            Return mFlowLabOperatorsTableAdapter
        End Get
    End Property

    Private mFlowLabGroupTableAdapter As OperatorLeaveDatabase.OperatorLeaveDataSetTableAdapters.FlowLabGroupTableAdapter
    Public ReadOnly Property FlowLabGroupTableAdapter() As OperatorLeaveDatabase.OperatorLeaveDataSetTableAdapters.FlowLabGroupTableAdapter
        Get
            If mFlowLabGroupTableAdapter Is Nothing Then mFlowLabGroupTableAdapter = New OperatorLeaveDatabase.OperatorLeaveDataSetTableAdapters.FlowLabGroupTableAdapter
            Return mFlowLabGroupTableAdapter
        End Get
    End Property

    Public Sub OpenPresenter()

        OperatorView.NIHUserList = (From row In FlowLabGroupTableAdapter.GetData
                                    Order By row.NihUser
                                    Select row.NihUser.Trim).ToList
        OperatorView.OperatorList = (From row In FlowLabGroupTableAdapter.GetData
                                     Order By row.NihUser
                                     Where If(row.IsPrimaryInvestigatorNull, False, row.PrimaryInvestigator.ToLower.Contains("cross"))
                                     Select row.NihUser.Trim).ToList

        AddHandler OperatorView.LoadEvent, AddressOf OperatorViewLoadEventHandler
        AddHandler OperatorView.AddEvent, AddressOf OperatorViewAddEventHandler
        AddHandler OperatorView.RemoveEvent, AddressOf OperatorViewRemoveEventHandler
        AddHandler OperatorView.LeaveEvent, AddressOf OperatorViewLeaveEventHandler
        OperatorView.OpenForm()

    End Sub

    Private Sub OperatorViewLeaveEventHandler()

        Dim info = OperatorView.CurrentOperator

    End Sub

    Private Sub OperatorViewRemoveEventHandler()

        Dim info = OperatorView.CurrentOperator

    End Sub

    Private Sub OperatorViewAddEventHandler()

        Dim info = OperatorView.CurrentUser

    End Sub

    Private Sub OperatorViewLoadEventHandler()

        OperatorView.Form.ReflectNIHUsers()
        OperatorView.Form.ReflectOperators()

    End Sub

End Class
