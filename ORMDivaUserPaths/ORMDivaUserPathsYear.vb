Public Class ORMDivaUserPathsYear

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year

    End Sub

End Class
