Public Class TransferView

    Private mForm As frmTransfer
    Public Property Form() As frmTransfer
        Get
            Return mForm
        End Get
        Set(ByVal value As frmTransfer)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmTransfer(Me)

    End Sub

    Sub OpenForm()

        Form.Show()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mReserveList = New List(Of String)
    Public Property ReserveList() As List(Of String)
        Get
            Return mReserveList
        End Get
        Set(ByVal value As List(Of String))
            mReserveList = value
        End Set
    End Property

    Private mAssignedRun As String
    Public Property AssignedRun() As String
        Get
            Return mAssignedRun
        End Get
        Set(ByVal value As String)
            mAssignedRun = value
        End Set
    End Property

    Public Event FormClearEvent()
    Public Sub TriggerFormClearEvent()

        RaiseEvent FormClearEvent()

    End Sub

    Public Event TransferEvent()
    Public Sub TriggerTransferEvent()

        RaiseEvent TransferEvent()

    End Sub

    Private mAssignedUser As String
    Public Property AssignedUser() As String
        Get
            Return mAssignedUser
        End Get
        Set(ByVal value As String)
            mAssignedUser = value
        End Set
    End Property

    Private mBusyFlag As Boolean
    Public Property BusyFlag() As Boolean
        Get
            Return mBusyFlag
        End Get
        Set(ByVal value As Boolean)
            mBusyFlag = value
        End Set
    End Property

    Public Event StartUploadEvent()
    Public Sub TriggerStartUploadEvent()

        RaiseEvent StartUploadEvent()

    End Sub

    Private mCurrentIndex As Integer
    Public Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIndex = value
        End Set
    End Property

    Private mCurrentTotal As Integer
    Public Property CurrentTotal() As Integer
        Get
            Return mCurrentTotal
        End Get
        Set(ByVal value As Integer)
            mCurrentTotal = value
        End Set
    End Property

    Private mUploadTargetPath As String
    Public Property UploadTargetPath() As String
        Get
            Return mUploadTargetPath
        End Get
        Set(ByVal value As String)
            mUploadTargetPath = value
        End Set
    End Property

    Private mUploadFlag As Boolean
    Public Property UploadFlag() As Boolean
        Get
            Return mUploadFlag
        End Get
        Set(ByVal value As Boolean)
            mUploadFlag = value
        End Set
    End Property

    Private mStoreFlag As Boolean
    Public Property StoreFlag() As Boolean
        Get
            Return mStoreFlag
        End Get
        Set(ByVal value As Boolean)
            mStoreFlag = value
        End Set
    End Property

    Public Property LoopCount As Integer
    Public Property LoopIndex As Integer
    Public Property TransferCount As Integer
End Class
