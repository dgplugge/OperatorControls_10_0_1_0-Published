Public Class ChecksumDivaView

    Private mForm As frmChecksumDiva
    Public Property Form() As frmChecksumDiva
        Get
            Return mForm
        End Get
        Set(ByVal value As frmChecksumDiva)
            mForm = value
        End Set
    End Property

    Public Property Version As String
    Public Property DivaTablesList As List(Of String)
    Public Property CurrentTable As Object
    Public Property CurrentTableIndex As Integer
    Public Property ChecksumList As List(Of String)
    Public Property Status As String
    Public Property CurrentCompTable As Object
    Public Property CurrentCompTableIndex As Integer
    Public Property CompChecksumList As List(Of String)
    Public Property CompDivaTablesList As List(Of String)
    Public Property CurrentChecksum As Object
    Public Property PathMatches As List(Of String)

    Public Sub New()

        mForm = New frmChecksumDiva(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SelectTableEvent()
    Friend Sub TriggerSelectTableEvent()

        RaiseEvent SelectTableEvent()

    End Sub

    Public Event SelectCompTableEvent()
    Friend Sub TriggerSelectCompTableEvent()

        RaiseEvent SelectCompTableEvent()

    End Sub

    Public Event SelectChecksumEvent()
    Friend Sub TriggerSelectChecksumEvent()

        RaiseEvent SelectChecksumEvent()

    End Sub
End Class
