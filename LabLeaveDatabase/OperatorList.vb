Public Class OperatorList

    Public Class OperatorInfo

        Private mUsername As String
        Public Property Username() As String
            Get
                Return mUsername
            End Get
            Set(ByVal value As String)
                mUsername = value
            End Set
        End Property

        Private mFirstName As String
        Public Property FirstName() As String
            Get
                Return mFirstName
            End Get
            Set(ByVal value As String)
                mFirstName = value
            End Set
        End Property

        Private mLastName As String
        Public Property LastName() As String
            Get
                Return mLastName
            End Get
            Set(ByVal value As String)
                mLastName = value
            End Set
        End Property

        Public Sub New(usr As String, fn As String, ln As String)

            mUsername = usr
            mLastName = ln
            mFirstName = fn

        End Sub

    End Class

    Private Shared mOperaterTableAdapter = Nothing
    Public Shared ReadOnly Property OperatorTableAdapter() As LabLeaveDataSetTableAdapters.FlowLabGroupTableAdapter
        Get
            If mOperaterTableAdapter Is Nothing Then mOperaterTableAdapter = New LabLeaveDataSetTableAdapters.FlowLabGroupTableAdapter
            Return mOperaterTableAdapter
        End Get
    End Property

    Private Shared mOperatorInfoList = Nothing
    Public Shared ReadOnly Property OperatorInfoList() As List(Of OperatorInfo)
        Get
            If mOperatorInfoList Is Nothing Then
                mOperatorInfoList = (From row In OperatorTableAdapter.GetData
                                     Where Not row.IsFirstNameNull And Not row.IsPrimaryInvestigatorNull And
                                         Not row.NihUser.ToLower.Contains("ncieibflowlab")
                                     Select New OperatorInfo(row.NihUser, row.FirstName, row.LastName)).ToList
            End If
            Return mOperatorInfoList
        End Get
    End Property



End Class
