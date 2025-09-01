Public Class DatabaseConfigView

    Private mForm As frmDatabaseConfig
    Public Property Form() As frmDatabaseConfig
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDatabaseConfig)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        'If Form.IsDisposed Then mForm = New frmDatabaseConfig(Me)
        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDatabaseConfig(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event LoadTableEvent()
    Public Sub TriggerLoadTableEvent()

        RaiseEvent LoadTableEvent()

    End Sub

    Private mTableList As List(Of String)
    Public Property TableList As List(Of String)
        Get
            Return mTableList
        End Get
        Set(value As List(Of String))
            mTableList = value
        End Set
    End Property

    Private mCurrentTable As String
    Public Property CurrentTable() As String
        Get
            Return mCurrentTable
        End Get
        Set(ByVal value As String)
            mCurrentTable = value
        End Set
    End Property

End Class
