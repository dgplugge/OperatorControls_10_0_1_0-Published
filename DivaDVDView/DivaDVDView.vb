Public Class DivaDVDView

    Private mForm As frmDivaDVD
    Public ReadOnly Property Form() As frmDivaDVD
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDivaDVD(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mColors = Nothing
    Public ReadOnly Property Colors As ArrayList
        Get
            If mColors Is Nothing Then InitColors()
            Return mColors
        End Get
    End Property

    Private Sub InitColors()

        mColors = New ArrayList
        mColors.Add(Color.MidnightBlue)
        mColors.Add(Color.Red)
        mColors.Add(Color.Goldenrod)
        mColors.Add(Color.DarkOliveGreen)
        mColors.Add(Color.DarkOrange)
        mColors.Add(Color.BlueViolet)
        mColors.Add(Color.IndianRed)
        mColors.Add(Color.DarkSeaGreen)
        mColors.Add(Color.DarkOrchid)

    End Sub

    Private mCurPath As String
    Public Property CurPath() As String
        Get
            Return mCurPath
        End Get
        Set(ByVal value As String)
            mCurPath = value
        End Set
    End Property

End Class
