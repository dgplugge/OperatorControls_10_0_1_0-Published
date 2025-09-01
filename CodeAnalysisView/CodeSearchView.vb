Public Class CodeSearchView

    Private mForm As frmCodeSearch
    Public Property Form() As frmCodeSearch
        Get
            Return mForm
        End Get
        Set(ByVal value As frmCodeSearch)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmCodeSearch(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


    Public Property SourceSpecList As List(Of String)
    Public Property SearchExpression As String
    Public Property ResultFolder As String
    Public Property ResultsSearchList As List(Of String)

    Private mRegExFlag As Boolean = True
    Public Property RegExFlag() As Boolean
        Get
            Return mRegExFlag
        End Get
        Set(ByVal value As Boolean)
            mRegExFlag = value
        End Set
    End Property

    Public Property CurrentFile As Object

    Private mBuffer As Decimal = 200
    Public Property Buffer() As Decimal
        Get
            Return mBuffer
        End Get
        Set(ByVal value As Decimal)
            mBuffer = value
        End Set
    End Property

    Public Property SurroundingText As String

    Public Event SearchFileEvent()
    Public Sub TriggerSearchFileEvent()

        RaiseEvent SearchFileEvent()

    End Sub

    Public Event ClearResultsEvent()
    Public Sub TriggerClearResultsEvent()

        RaiseEvent ClearResultsEvent()

    End Sub

    Public Event FileSelectEvent()
    Friend Sub TriggerFileSelectEvent()

        RaiseEvent FileSelectEvent()

    End Sub
End Class
