Imports FlowLabGroupDatabase

Public Class FlowLabDepartedView

    Private mForm As frmFlowLabDeparted
    Public Property Form() As frmFlowLabDeparted
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFlowLabDeparted)
            mForm = value
        End Set
    End Property

    Private mUserList As List(Of String)
    Public Property UserList() As List(Of String)
        Get
            Return mUserList
        End Get
        Set(ByVal value As List(Of String))
            mUserList = value
        End Set
    End Property

    Private mUserInfoList As List(Of FlowLabGroupDatabase.UserInfo)
    Public Property UserInfoList() As List(Of FlowLabGroupDatabase.UserInfo)
        Get
            Return mUserInfoList
        End Get
        Set(ByVal value As List(Of FlowLabGroupDatabase.UserInfo))
            mUserInfoList = value
        End Set
    End Property
    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmFlowLabDeparted(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event UpdateEvent()
    Friend Sub TriggerUpdateEvent()

        RaiseEvent UpdateEvent()

    End Sub

    Public Event AssignPeeEyeEvent()
    Friend Sub TriggerAssignPeeEyeEvent()

        RaiseEvent AssignPeeEyeEvent()

    End Sub

    Public Event SavePeeEyeEvent()
    Friend Sub TriggerSavePeeEyeEvent()

        RaiseEvent SavePeeEyeEvent()

    End Sub

    Public Event UpdateDatabaseEvent()
    Friend Sub TriggerUpdateDatabaseEvent()

        RaiseEvent UpdateDatabaseEvent()

    End Sub

    Public Event DeleteDepartedEvent()
    Friend Sub TriggerDeleteDepartedEvent()

        RaiseEvent DeleteDepartedEvent()

    End Sub

    Private mUserIndex As Integer = 0
    Public Property UserIndex() As Integer
        Get
            Return mUserIndex
        End Get
        Set(ByVal value As Integer)
            mUserIndex = value
        End Set
    End Property

    Private mAssignedPeeEyeList As List(Of String)
    Public Property AssignedPeeEyeList() As List(Of String)
        Get
            Return mAssignedPeeEyeList
        End Get
        Set(ByVal value As List(Of String))
            mAssignedPeeEyeList = value
        End Set
    End Property

    Private mCurrentPIName As String
    Public Property CurrentPIName() As String
        Get
            Return mCurrentPIName
        End Get
        Set(ByVal value As String)
            mCurrentPIName = value
        End Set
    End Property

    Private mPrimaryInvestorsList As List(Of String)
    Public Property PrimaryInvestorsList() As List(Of String)
        Get
            Return mPrimaryInvestorsList
        End Get
        Set(ByVal value As List(Of String))
            mPrimaryInvestorsList = value
        End Set
    End Property

    Private mSavePeeEyeList As Hashtable = New Hashtable
    Public Property SavePeeEyeList() As Hashtable
        Get
            Return mSavePeeEyeList
        End Get
        Set(ByVal value As Hashtable)
            mSavePeeEyeList = value
        End Set
    End Property

    Public Property CurrentUser As Object
    Public Property Status As String
    Public Property InitializeFormFlag As Boolean
    Public Property FirstName As String
    Public Property LastName As String
    Public Property UserInfoDepartedList As List(Of UserInfo)
    Public Property NewUser As String

    Private mInitFlag As Boolean
    Public Property InitFlag() As Boolean
        Get
            Return mInitFlag
        End Get
        Set(ByVal value As Boolean)
            mInitFlag = value
        End Set
    End Property
    Public Property DirtyFlag As Boolean
End Class
