Public Class NciDivaXmlView

    Private mForm As frmNciDivaXml
    Public Property Form() As frmNciDivaXml
        Get
            Return mForm
        End Get
        Set(ByVal value As frmNciDivaXml)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmNciDivaXml(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


    Public Property CurrentExperPath As Object
    Public Property DivaPathOnlyList As List(Of String)
    Public Property Status As String
    'Public Property AttKeyword As String
    'Public Property AttValue As String
    'Public Property ElementKeyword As String
    'Public Property ElementValue As String

    Private mNciXElement As XElement
    Public Property CurrentNciXElement() As XElement
        Get
            Return mNciXElement
        End Get
        Set(ByVal value As XElement)
            mNciXElement = value
        End Set
    End Property

    Private mSaveFlag As Boolean
    Public Property SaveFlag() As Boolean
        Get
            Return mSaveFlag
        End Get
        Set(ByVal value As Boolean)
            mSaveFlag = value
        End Set
    End Property

    Public Property ExperInfoDataTable As DataTable

    Private mCurrentNihUser As String
    Public Property CurrentNihUser() As String
        Get
            Return mCurrentNihUser
        End Get
        Set(ByVal value As String)
            mCurrentNihUser = value
        End Set
    End Property
    Public Property UserList As List(Of String)
    Public Property NewUserFlag As Boolean
    Public Property ModifiedNciXElement As Object

    Public Event SelectDivaEvent()
    Friend Sub TriggerSelectDivaEvent()

        RaiseEvent SelectDivaEvent()

    End Sub

    Public Event AssignUserEvent()
    Friend Sub TriggerAssignUserEvent()

        RaiseEvent AssignUserEvent()

    End Sub

    Public Event ModifyNCIEvent()
    Friend Sub TriggerModifyNCIEvent()

        RaiseEvent ModifyNCIEvent()

    End Sub

    Public Event SaveXmlEvent()
    Friend Sub TriggerSaveXmlEvent()

        RaiseEvent SaveXmlEvent()

    End Sub

    Public Event AnalyzeXmlEvent()
    Friend Sub TriggerAnalyzeXmlEvent()

        RaiseEvent AnalyzeXmlEvent()

    End Sub

    Public Event ClearEvent()

    Friend Sub TriggerClearEvent()

        RaiseEvent ClearEvent()

    End Sub

    Public Event EditEvent()
    Friend Sub TriggerEditEvent()

        RaiseEvent EditEvent()

    End Sub

    Public Event AddDepartedEvent()
    Friend Sub TriggerAddDepartedEvent()

        RaiseEvent AddDepartedEvent()

    End Sub

    Public Event SetUserEvent()
    Friend Sub TriggerSetUserEvent()

        RaiseEvent SetUserEvent()

    End Sub
End Class
